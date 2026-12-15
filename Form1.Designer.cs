namespace Tarea62
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private Panel pnlTop = null!;
        private FlowLayoutPanel flpControls = null!;
        private Label lblDatasetSize = null!;
        private ComboBox cmbDatasetSize = null!;
        private Label lblSeed = null!;
        private NumericUpDown nudSeed = null!;
        private Label lblQueries = null!;
        private NumericUpDown nudQueries = null!;
        private Label lblLoadFactor = null!;
        private NumericUpDown nudLoadFactor = null!;
        private Button btnRunSingle = null!;
        private Button btnRunSeries = null!;
        private Button btnCopyMarkdown = null!;
        private Button btnExportCsv = null!;
        private Label lblStatus = null!;

        private TabControl tabMain = null!;
        private TabPage tabResults = null!;
        private TabPage tabChart = null!;
        private TabPage tabCode = null!;

        private SplitContainer splitVertical = null!;
        private SplitContainer splitBottom = null!;
        private GroupBox grpScenarios = null!;
        private DataGridView dgvScenarios = null!;
        private GroupBox grpPreparation = null!;
        private DataGridView dgvPreparation = null!;
        private GroupBox grpHashStats = null!;
        private DataGridView dgvHashStats = null!;

        private Panel pnlChartHeader = null!;
        private Label lblChartInfo = null!;
        private Panel pnlChartCanvas = null!;

        private Panel pnlCodeHeader = null!;
        private Label lblCodeSelect = null!;
        private ComboBox cmbCodeSelect = null!;
        private Button btnCopyCode = null!;
        private RichTextBox rtbCode = null!;

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            SuspendLayout();

            // Form1
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1240, 780);
            MinimumSize = new Size(1020, 660);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            Text = "Tarea 6.2 — Implementación y Evaluación Empírica de Búsquedas";
            BackColor = Color.FromArgb(245, 247, 250);

            // Top Panel
            pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 98,
                BackColor = Color.White,
                Padding = new Padding(12, 8, 12, 6)
            };

            flpControls = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 52,
                WrapContents = true,
                AutoSize = false,
                Margin = new Padding(0)
            };

            lblDatasetSize = new Label
            {
                Text = "Tamaño N:",
                AutoSize = true,
                Margin = new Padding(0, 8, 4, 0),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            cmbDatasetSize = new ComboBox
            {
                Width = 98,
                Margin = new Padding(0, 4, 14, 0),
                DropDownStyle = ComboBoxStyle.DropDown
            };
            cmbDatasetSize.Items.AddRange(new object[] { "100", "1000", "10000", "100000" });
            cmbDatasetSize.Text = "10000";

            lblSeed = new Label
            {
                Text = "Semilla:",
                AutoSize = true,
                Margin = new Padding(0, 8, 4, 0),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            nudSeed = new NumericUpDown
            {
                Width = 82,
                Minimum = 1,
                Maximum = 9999999,
                Value = 42,
                Margin = new Padding(0, 4, 14, 0)
            };

            lblQueries = new Label
            {
                Text = "Consultas/escenario:",
                AutoSize = true,
                Margin = new Padding(0, 8, 4, 0),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            nudQueries = new NumericUpDown
            {
                Width = 78,
                Minimum = 10,
                Maximum = 50000,
                Increment = 100,
                Value = 500,
                Margin = new Padding(0, 4, 14, 0)
            };

            lblLoadFactor = new Label
            {
                Text = "Factor carga (α):",
                AutoSize = true,
                Margin = new Padding(0, 8, 4, 0),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            nudLoadFactor = new NumericUpDown
            {
                Width = 66,
                Minimum = 0.25M,
                Maximum = 1.50M,
                Increment = 0.05M,
                DecimalPlaces = 2,
                Value = 0.75M,
                Margin = new Padding(0, 4, 16, 0)
            };

            btnRunSingle = new Button
            {
                Text = "▶ Ejecutar N actual",
                AutoSize = true,
                Height = 32,
                Padding = new Padding(10, 0, 10, 0),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 2, 8, 0)
            };
            btnRunSingle.FlatAppearance.BorderSize = 0;

            btnRunSeries = new Button
            {
                Text = "📊 Serie (100 - 100,000)",
                AutoSize = true,
                Height = 32,
                Padding = new Padding(10, 0, 10, 0),
                BackColor = Color.FromArgb(13, 148, 136),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 2, 8, 0)
            };
            btnRunSeries.FlatAppearance.BorderSize = 0;

            btnCopyMarkdown = new Button
            {
                Text = "📋 Copiar Markdown",
                AutoSize = true,
                Height = 32,
                Padding = new Padding(8, 0, 8, 0),
                BackColor = Color.FromArgb(241, 245, 249),
                ForeColor = Color.FromArgb(30, 41, 59),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 2, 8, 0)
            };
            btnCopyMarkdown.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);

            btnExportCsv = new Button
            {
                Text = "💾 Exportar CSV",
                AutoSize = true,
                Height = 32,
                Padding = new Padding(8, 0, 8, 0),
                BackColor = Color.FromArgb(241, 245, 249),
                ForeColor = Color.FromArgb(30, 41, 59),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 2, 0, 0)
            };
            btnExportCsv.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);

            flpControls.Controls.AddRange(new Control[]
            {
                lblDatasetSize, cmbDatasetSize,
                lblSeed, nudSeed,
                lblQueries, nudQueries,
                lblLoadFactor, nudLoadFactor,
                btnRunSingle, btnRunSeries, btnCopyMarkdown, btnExportCsv
            });

            lblStatus = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 26,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(71, 85, 105),
                Text = "Listo. Configura N y la semilla, y presiona 'Ejecutar N actual' o 'Serie (100 - 100,000)'."
            };

            pnlTop.Controls.Add(flpControls);
            pnlTop.Controls.Add(lblStatus);

            // Main TabControl
            tabMain = new TabControl
            {
                Dock = DockStyle.Fill,
                Padding = new Point(14, 6)
            };

            tabResults = new TabPage("Resultados Empíricos") { BackColor = Color.FromArgb(245, 247, 250), Padding = new Padding(8) };
            tabChart = new TabPage("Gráfica Comparativa") { BackColor = Color.White, Padding = new Padding(10) };
            tabCode = new TabPage("Inspección de Código") { BackColor = Color.FromArgb(245, 247, 250), Padding = new Padding(8) };

            // Tab 1: Results
            splitVertical = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 360,
                SplitterWidth = 6
            };

            grpScenarios = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Comparación Empírica por Algoritmo y Escenario (Búsqueda Exitosa vs. Fallida)",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Padding = new Padding(8)
            };

            dgvScenarios = CreateStyledGrid();
            grpScenarios.Controls.Add(dgvScenarios);
            splitVertical.Panel1.Controls.Add(grpScenarios);

            splitBottom = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 540,
                SplitterWidth = 6
            };

            grpPreparation = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Costo de Preparación (Ordenamiento y Construcción Hash)",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Padding = new Padding(8)
            };

            dgvPreparation = CreateStyledGrid();
            grpPreparation.Controls.Add(dgvPreparation);
            splitBottom.Panel1.Controls.Add(grpPreparation);

            grpHashStats = new GroupBox
            {
                Dock = DockStyle.Fill,
                Text = "Estadísticas de la Tabla Hash (Encadenamiento Separado)",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Padding = new Padding(8)
            };

            dgvHashStats = CreateStyledGrid();
            grpHashStats.Controls.Add(dgvHashStats);
            splitBottom.Panel2.Controls.Add(grpHashStats);

            splitVertical.Panel2.Controls.Add(splitBottom);
            tabResults.Controls.Add(splitVertical);

            // Tab 2: Chart
            pnlChartHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36
            };

            lblChartInfo = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Text = "Ejecuta un experimento para visualizar la comparación de comparaciones promedio (escala logarítmica)."
            };
            pnlChartHeader.Controls.Add(lblChartInfo);

            pnlChartCanvas = new DoubleBufferedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            tabChart.Controls.Add(pnlChartCanvas);
            tabChart.Controls.Add(pnlChartHeader);

            // Tab 3: Code Inspector
            pnlCodeHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 44,
                Padding = new Padding(4, 6, 4, 6)
            };

            lblCodeSelect = new Label
            {
                Text = "Archivo / Algoritmo:",
                AutoSize = true,
                Location = new Point(4, 12),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            cmbCodeSelect = new ComboBox
            {
                Location = new Point(145, 8),
                Width = 360,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            btnCopyCode = new Button
            {
                Text = "📋 Copiar Código",
                Location = new Point(518, 7),
                Width = 135,
                Height = 30,
                BackColor = Color.FromArgb(241, 245, 249),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCopyCode.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);

            pnlCodeHeader.Controls.AddRange(new Control[] { lblCodeSelect, cmbCodeSelect, btnCopyCode });

            rtbCode = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                WordWrap = false,
                Font = new Font("Consolas", 10F, FontStyle.Regular),
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.FromArgb(220, 220, 220),
                BorderStyle = BorderStyle.FixedSingle,
                ScrollBars = RichTextBoxScrollBars.Both
            };

            tabCode.Controls.Add(rtbCode);
            tabCode.Controls.Add(pnlCodeHeader);

            tabMain.TabPages.AddRange(new TabPage[] { tabResults, tabChart, tabCode });

            Controls.Add(tabMain);
            Controls.Add(pnlTop);

            ResumeLayout(false);
        }

        private static DataGridView CreateStyledGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                EnableHeadersVisualStyles = false
            };

            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.ColumnHeadersHeight = 32;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);

            return grid;
        }

        private sealed class DoubleBufferedPanel : Panel
        {
            public DoubleBufferedPanel()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
            }
        }
    }
}
