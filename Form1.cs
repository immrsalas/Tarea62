using System.Globalization;
using System.Text;
using Tarea62.Engine;
using Tarea62.Models;

namespace Tarea62
{
    public partial class Form1 : Form
    {
        private static readonly int[] RepresentativeSizes = { 100, 1_000, 10_000, 100_000 };

        private readonly ExperimentRunner _runner = new();
        private readonly List<ExperimentReport> _currentReports = new();
        private readonly List<(string Label, string RelativePath)> _codeFiles = new()
        {
            ("1. Búsqueda Secuencial (SequentialSearch.cs)", Path.Combine("Algorithms", "SequentialSearch.cs")),
            ("2. Búsqueda Binaria + MergeSort (BinarySearch.cs)", Path.Combine("Algorithms", "BinarySearch.cs")),
            ("3. Tabla Hash con Encadenamiento (CustomHashTable.cs)", Path.Combine("Algorithms", "CustomHashTable.cs")),
            ("4. Motor del Experimento (ExperimentRunner.cs)", Path.Combine("Engine", "ExperimentRunner.cs"))
        };

        public Form1()
        {
            InitializeComponent();
            InitializeGrids();
            InitializeCodeInspector();
            WireEvents();
        }

        private void WireEvents()
        {
            btnRunSingle.Click += async (_, _) => await RunSingleAsync();
            btnRunSeries.Click += async (_, _) => await RunSeriesAsync();
            btnCopyMarkdown.Click += (_, _) => CopyMarkdownToClipboard();
            btnExportCsv.Click += (_, _) => ExportCsvToFile();
            btnCopyCode.Click += (_, _) => CopyCodeToClipboard();
            cmbCodeSelect.SelectedIndexChanged += (_, _) => LoadSelectedCodeFile();
            pnlChartCanvas.Paint += PnlChartCanvas_Paint;
            Shown += async (_, _) => await RunSingleAsync();
        }

        private void InitializeGrids()
        {
            // Grid principal: Escenarios
            dgvScenarios.Columns.AddRange(
                CreateTextCol("colN", "N", DataGridViewContentAlignment.MiddleRight),
                CreateTextCol("colAlgo", "Algoritmo", DataGridViewContentAlignment.MiddleLeft),
                CreateTextCol("colScenario", "Escenario", DataGridViewContentAlignment.MiddleCenter),
                CreateTextCol("colQueries", "Consultas", DataGridViewContentAlignment.MiddleRight),
                CreateTextCol("colHits", "Aciertos", DataGridViewContentAlignment.MiddleRight),
                CreateTextCol("colCompAvg", "Comp. Prom", DataGridViewContentAlignment.MiddleRight),
                CreateTextCol("colCompMin", "Comp. Mín", DataGridViewContentAlignment.MiddleRight),
                CreateTextCol("colCompMax", "Comp. Máx", DataGridViewContentAlignment.MiddleRight),
                CreateTextCol("colCompTot", "Comp. Total", DataGridViewContentAlignment.MiddleRight),
                CreateTextCol("colIterAvg", "Iter. Prom", DataGridViewContentAlignment.MiddleRight),
                CreateTextCol("colIterMin", "Iter. Mín", DataGridViewContentAlignment.MiddleRight),
                CreateTextCol("colIterMax", "Iter. Máx", DataGridViewContentAlignment.MiddleRight),
                CreateTextCol("colIterTot", "Iter. Total", DataGridViewContentAlignment.MiddleRight),
                CreateTextCol("colTimeMs", "Tiempo (ms)", DataGridViewContentAlignment.MiddleRight),
                CreateTextCol("colTimeUs", "Prom (µs)", DataGridViewContentAlignment.MiddleRight)
            );

            // Grid de preparación
            dgvPreparation.Columns.AddRange(
                CreateTextCol("colPrepN", "N", DataGridViewContentAlignment.MiddleRight),
                CreateTextCol("colPrepAlgo", "Algoritmo", DataGridViewContentAlignment.MiddleLeft),
                CreateTextCol("colPrepOp", "Operación de Preparación", DataGridViewContentAlignment.MiddleLeft),
                CreateTextCol("colPrepMs", "Tiempo (ms)", DataGridViewContentAlignment.MiddleRight),
                CreateTextCol("colPrepComp", "Comparaciones", DataGridViewContentAlignment.MiddleRight),
                CreateTextCol("colPrepIter", "Iteraciones", DataGridViewContentAlignment.MiddleRight)
            );

            // Grid de Tabla Hash
            dgvHashStats.Columns.AddRange(
                CreateTextCol("colHashN", "N", DataGridViewContentAlignment.MiddleRight),
                CreateTextCol("colHashCap", "Capacidad (M)", DataGridViewContentAlignment.MiddleRight),
                CreateTextCol("colHashAlpha", "Factor Carga (α)", DataGridViewContentAlignment.MiddleRight),
                CreateTextCol("colHashColl", "Colisiones", DataGridViewContentAlignment.MiddleRight),
                CreateTextCol("colHashMaxChain", "Cadena Máx", DataGridViewContentAlignment.MiddleRight),
                CreateTextCol("colHashOccupied", "Cubetas Ocup.", DataGridViewContentAlignment.MiddleRight),
                CreateTextCol("colHashAvgChain", "Prom. Cadena", DataGridViewContentAlignment.MiddleRight),
                CreateTextCol("colHashFunc", "Función Hash", DataGridViewContentAlignment.MiddleLeft)
            );
        }

        private static DataGridViewTextBoxColumn CreateTextCol(
            string name,
            string header,
            DataGridViewContentAlignment alignment)
        {
            return new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = alignment }
            };
        }

        private void InitializeCodeInspector()
        {
            foreach (var item in _codeFiles)
            {
                cmbCodeSelect.Items.Add(item.Label);
            }

            if (cmbCodeSelect.Items.Count > 0)
            {
                cmbCodeSelect.SelectedIndex = 0;
            }
        }

        private void LoadSelectedCodeFile()
        {
            int idx = cmbCodeSelect.SelectedIndex;
            if (idx < 0 || idx >= _codeFiles.Count) return;

            string relPath = _codeFiles[idx].RelativePath;
            string? resolvedPath = ResolveSourcePath(relPath);

            if (resolvedPath != null && File.Exists(resolvedPath))
            {
                rtbCode.Text = File.ReadAllText(resolvedPath, Encoding.UTF8);
            }
            else
            {
                rtbCode.Text = $"// No se encontró el archivo fuente en: {relPath}";
            }
        }

        private static string? ResolveSourcePath(string relativePath)
        {
            string inOutput = Path.Combine(AppContext.BaseDirectory, relativePath);
            if (File.Exists(inOutput)) return inOutput;

            DirectoryInfo? dir = new DirectoryInfo(AppContext.BaseDirectory);
            for (int i = 0; i < 6 && dir != null; i++)
            {
                string candidate = Path.Combine(dir.FullName, relativePath);
                if (File.Exists(candidate)) return candidate;
                dir = dir.Parent;
            }

            return null;
        }

        private bool TryReadParameters(out int datasetSize, out int seed, out int queries, out double loadFactor)
        {
            datasetSize = 0;
            seed = (int)nudSeed.Value;
            queries = (int)nudQueries.Value;
            loadFactor = (double)nudLoadFactor.Value;

            string rawN = cmbDatasetSize.Text.Replace(",", "").Replace(".", "").Trim();
            if (!int.TryParse(rawN, out datasetSize) || datasetSize < 1 || datasetSize > 2_000_000)
            {
                MessageBox.Show(
                    "Ingresa un tamaño N válido entre 1 y 2,000,000.",
                    "Parámetro inválido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void SetBusy(bool busy, string statusMessage)
        {
            btnRunSingle.Enabled = !busy;
            btnRunSeries.Enabled = !busy;
            btnCopyMarkdown.Enabled = !busy;
            btnExportCsv.Enabled = !busy;
            cmbDatasetSize.Enabled = !busy;
            nudSeed.Enabled = !busy;
            nudQueries.Enabled = !busy;
            nudLoadFactor.Enabled = !busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
            lblStatus.Text = statusMessage;
        }

        private async Task RunSingleAsync()
        {
            if (!TryReadParameters(out int n, out int seed, out int queries, out double loadFactor))
            {
                return;
            }

            SetBusy(true, $"Ejecutando experimento para N = {n:N0} (semilla {seed}, {queries:N0} consultas/escenario)...");

            try
            {
                ExperimentReport report = await Task.Run(() => _runner.RunExperiment(n, seed, queries, loadFactor));
                _currentReports.Clear();
                _currentReports.Add(report);
                BindReportsToUi();
                SetBusy(false, $"Experimento completado: N = {n:N0} | Semilla = {seed} | Consultas/escenario = {queries:N0}.");
            }
            catch (Exception ex)
            {
                SetBusy(false, "Error al ejecutar el experimento.");
                MessageBox.Show($"Ocurrió un error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task RunSeriesAsync()
        {
            if (!TryReadParameters(out _, out int seed, out int queries, out double loadFactor))
            {
                return;
            }

            SetBusy(true, "Ejecutando serie completa (N = 100, 1,000, 10,000 y 100,000)...");

            try
            {
                List<ExperimentReport> reports = await Task.Run(() =>
                {
                    var list = new List<ExperimentReport>(RepresentativeSizes.Length);
                    foreach (int size in RepresentativeSizes)
                    {
                        list.Add(_runner.RunExperiment(size, seed, queries, loadFactor));
                    }
                    return list;
                });

                _currentReports.Clear();
                _currentReports.AddRange(reports);
                BindReportsToUi();
                SetBusy(false, $"Serie completa finalizada (100 a 100,000) | Semilla = {seed} | Consultas/escenario = {queries:N0}.");
            }
            catch (Exception ex)
            {
                SetBusy(false, "Error al ejecutar la serie.");
                MessageBox.Show($"Ocurrió un error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindReportsToUi()
        {
            dgvScenarios.Rows.Clear();
            dgvPreparation.Rows.Clear();
            dgvHashStats.Rows.Clear();

            foreach (var report in _currentReports)
            {
                foreach (var s in report.ScenarioResults)
                {
                    int rowIdx = dgvScenarios.Rows.Add(
                        s.DatasetSize.ToString("N0"),
                        s.AlgorithmName,
                        s.ScenarioName,
                        s.QueryCount.ToString("N0"),
                        s.Hits.ToString("N0"),
                        s.Comparisons.Average.ToString("F2", CultureInfo.InvariantCulture),
                        s.Comparisons.Min.ToString("N0"),
                        s.Comparisons.Max.ToString("N0"),
                        s.Comparisons.Total.ToString("N0"),
                        s.Iterations.Average.ToString("F2", CultureInfo.InvariantCulture),
                        s.Iterations.Min.ToString("N0"),
                        s.Iterations.Max.ToString("N0"),
                        s.Iterations.Total.ToString("N0"),
                        s.TotalTimeMs.ToString("F4", CultureInfo.InvariantCulture),
                        s.AverageTimeUs.ToString("F3", CultureInfo.InvariantCulture)
                    );

                    var cell = dgvScenarios.Rows[rowIdx].Cells["colScenario"];
                    cell.Style.ForeColor = s.ScenarioName == "Exitosa"
                        ? Color.FromArgb(21, 128, 61)
                        : Color.FromArgb(185, 28, 28);
                    cell.Style.Font = new Font(dgvScenarios.Font, FontStyle.Bold);
                }

                foreach (var p in report.PreparationResults)
                {
                    dgvPreparation.Rows.Add(
                        p.DatasetSize.ToString("N0"),
                        p.AlgorithmName,
                        p.OperationDescription,
                        p.ElapsedMs.ToString("F4", CultureInfo.InvariantCulture),
                        p.Comparisons.ToString("N0"),
                        p.Iterations.ToString("N0")
                    );
                }

                var h = report.HashStats;
                dgvHashStats.Rows.Add(
                    h.ItemCount.ToString("N0"),
                    h.Capacity.ToString("N0"),
                    h.LoadFactor.ToString("F4", CultureInfo.InvariantCulture),
                    h.TotalCollisions.ToString("N0"),
                    h.MaxChainLength.ToString("N0"),
                    h.OccupiedBuckets.ToString("N0"),
                    h.AverageOccupiedChainLength.ToString("F2", CultureInfo.InvariantCulture),
                    h.HashFunctionDescription
                );
            }

            if (_currentReports.Count > 0)
            {
                var latest = _currentReports[^1];
                lblChartInfo.Text = $"Comparaciones promedio (escala log₁₀) para N = {latest.DatasetSize:N0} | Semilla = {latest.Seed} | Consultas = {latest.QueriesPerScenario:N0}";
            }

            pnlChartCanvas.Invalidate();
        }

        private void PnlChartCanvas_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            if (_currentReports.Count == 0)
            {
                using var emptyFont = new Font("Segoe UI", 11F);
                using var brush = new SolidBrush(Color.Gray);
                g.DrawString("Sin datos para graficar. Ejecuta un experimento primero.", emptyFont, brush, 24, 24);
                return;
            }

            ExperimentReport report = _currentReports[^1];
            var algorithms = new[]
            {
                Algorithms.SequentialSearch.DisplayName,
                Algorithms.BinarySearch.DisplayName,
                Algorithms.CustomHashTable.DisplayName
            };

            Rectangle plotArea = new Rectangle(85, 45, Math.Max(200, pnlChartCanvas.Width - 130), Math.Max(150, pnlChartCanvas.Height - 125));
            if (plotArea.Width <= 0 || plotArea.Height <= 0) return;

            double maxVal = 10.0;
            foreach (var s in report.ScenarioResults)
            {
                if (s.Comparisons.Average > maxVal) maxVal = s.Comparisons.Average;
            }

            double maxLog = Math.Max(1.0, Math.Ceiling(Math.Log10(maxVal + 1.0)));

            using var axisPen = new Pen(Color.FromArgb(148, 163, 184), 1.5f);
            using var gridPen = new Pen(Color.FromArgb(226, 232, 240), 1f);
            using var labelBrush = new SolidBrush(Color.FromArgb(51, 65, 85));
            using var labelFont = new Font("Segoe UI", 9F);
            using var valueFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using var titleFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            // Grid lines (potencias de 10)
            int steps = (int)maxLog;
            for (int i = 0; i <= steps; i++)
            {
                float y = plotArea.Bottom - (float)(i / maxLog * plotArea.Height);
                g.DrawLine(gridPen, plotArea.Left, y, plotArea.Right, y);
                double tickVal = Math.Pow(10, i);
                string tickLabel = tickVal >= 1000 ? $"{tickVal:N0}" : $"{tickVal:0}";
                SizeF sz = g.MeasureString(tickLabel, labelFont);
                g.DrawString(tickLabel, labelFont, labelBrush, plotArea.Left - sz.Width - 8, y - sz.Height / 2);
            }

            g.DrawLine(axisPen, plotArea.Left, plotArea.Top, plotArea.Left, plotArea.Bottom);
            g.DrawLine(axisPen, plotArea.Left, plotArea.Bottom, plotArea.Right, plotArea.Bottom);

            // Leyenda
            using var hitBrush = new SolidBrush(Color.FromArgb(37, 99, 235));
            using var missBrush = new SolidBrush(Color.FromArgb(234, 88, 12));
            g.FillRectangle(hitBrush, plotArea.Right - 220, 12, 14, 14);
            g.DrawString("Búsqueda Exitosa", labelFont, labelBrush, plotArea.Right - 200, 10);
            g.FillRectangle(missBrush, plotArea.Right - 220, 30, 14, 14);
            g.DrawString("Búsqueda Fallida", labelFont, labelBrush, plotArea.Right - 200, 28);

            // Barras por algoritmo
            int groupWidth = plotArea.Width / algorithms.Length;
            int barWidth = Math.Min(68, Math.Max(26, groupWidth / 4));
            int gap = 10;

            for (int i = 0; i < algorithms.Length; i++)
            {
                string algo = algorithms[i];
                var hit = report.ScenarioResults.FirstOrDefault(s => s.AlgorithmName == algo && s.ScenarioName == "Exitosa");
                var miss = report.ScenarioResults.FirstOrDefault(s => s.AlgorithmName == algo && s.ScenarioName == "Fallida");

                int groupCenter = plotArea.Left + i * groupWidth + groupWidth / 2;

                DrawBar(g, plotArea, maxLog, groupCenter - barWidth - gap / 2, barWidth, hit?.Comparisons.Average ?? 0, hitBrush, valueFont, labelBrush);
                DrawBar(g, plotArea, maxLog, groupCenter + gap / 2, barWidth, miss?.Comparisons.Average ?? 0, missBrush, valueFont, labelBrush);

                SizeF nameSz = g.MeasureString(algo, titleFont);
                g.DrawString(algo, titleFont, labelBrush, groupCenter - nameSz.Width / 2, plotArea.Bottom + 10);
            }
        }

        private static void DrawBar(
            Graphics g,
            Rectangle plotArea,
            double maxLog,
            int x,
            int width,
            double value,
            Brush barBrush,
            Font valueFont,
            Brush textBrush)
        {
            double logVal = Math.Log10(Math.Max(1.0, value + 1.0));
            float height = (float)(logVal / maxLog * plotArea.Height);
            height = Math.Max(4f, Math.Min(plotArea.Height, height));

            float y = plotArea.Bottom - height;
            g.FillRectangle(barBrush, x, y, width, height);

            string valText = value >= 100 ? $"{value:N1}" : $"{value:F2}";
            SizeF sz = g.MeasureString(valText, valueFont);
            g.DrawString(valText, valueFont, textBrush, x + (width - sz.Width) / 2f, y - sz.Height - 2);
        }

        private void CopyMarkdownToClipboard()
        {
            if (_currentReports.Count == 0)
            {
                MessageBox.Show("Primero ejecuta un experimento para generar el reporte.", "Sin datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Clipboard.SetText(ReportFormatter.ToMarkdown(_currentReports));
            lblStatus.Text = "Reporte Markdown copiado al portapapeles.";
        }

        private void ExportCsvToFile()
        {
            if (_currentReports.Count == 0)
            {
                MessageBox.Show("Primero ejecuta un experimento para exportar.", "Sin datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "Archivo CSV (*.csv)|*.csv",
                FileName = $"Tarea62_Resultados_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(sfd.FileName, ReportFormatter.ToCsv(_currentReports), Encoding.UTF8);
                lblStatus.Text = $"Resultados exportados a: {sfd.FileName}";
            }
        }

        private void CopyCodeToClipboard()
        {
            if (!string.IsNullOrEmpty(rtbCode.Text))
            {
                Clipboard.SetText(rtbCode.Text);
                lblStatus.Text = "Código fuente copiado al portapapeles.";
            }
        }
    }
}
