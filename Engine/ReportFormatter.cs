using System.Globalization;
using System.Text;
using Tarea62.Models;

namespace Tarea62.Engine
{
    /// <summary>
    /// Formatea los resultados de uno o varios experimentos en Markdown y CSV
    /// para su inclusión en reportes de práctica o exportación.
    /// </summary>
    public static class ReportFormatter
    {
        public static string ToMarkdown(IReadOnlyList<ExperimentReport> reports)
        {
            if (reports.Count == 0)
            {
                return "No hay resultados disponibles.";
            }

            var sb = new StringBuilder();
            sb.AppendLine("# Reporte Empírico de Algoritmos de Búsqueda (Tarea 6.2)");
            sb.AppendLine();
            sb.AppendLine($"- **Semilla:** `{reports[0].Seed}`");
            sb.AppendLine($"- **Consultas por escenario:** `{reports[0].QueriesPerScenario}`");
            sb.AppendLine();

            sb.AppendLine("## 1. Resultados por Algoritmo y Escenario");
            sb.AppendLine("| N | Algoritmo | Escenario | Consultas | Aciertos | Comp. Prom | Comp. Mín | Comp. Máx | Comp. Total | Iter. Prom | Iter. Mín | Iter. Máx | Tiempo (ms) |");
            sb.AppendLine("|---:|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|");

            foreach (var report in reports)
            {
                foreach (var s in report.ScenarioResults)
                {
                    sb.AppendLine(string.Format(
                        CultureInfo.InvariantCulture,
                        "| {0:N0} | {1} | {2} | {3} | {4} | {5:F2} | {6} | {7} | {8:N0} | {9:F2} | {10} | {11} | {12:F4} |",
                        s.DatasetSize,
                        s.AlgorithmName,
                        s.ScenarioName,
                        s.QueryCount,
                        s.Hits,
                        s.Comparisons.Average,
                        s.Comparisons.Min,
                        s.Comparisons.Max,
                        s.Comparisons.Total,
                        s.Iterations.Average,
                        s.Iterations.Min,
                        s.Iterations.Max,
                        s.TotalTimeMs));
                }
            }

            sb.AppendLine();
            sb.AppendLine("## 2. Costo de Preparación");
            sb.AppendLine("| N | Algoritmo | Operación | Tiempo (ms) | Comparaciones | Iteraciones |");
            sb.AppendLine("|---:|---|---|---:|---:|---:|");

            foreach (var report in reports)
            {
                foreach (var p in report.PreparationResults)
                {
                    sb.AppendLine(string.Format(
                        CultureInfo.InvariantCulture,
                        "| {0:N0} | {1} | {2} | {3:F4} | {4:N0} | {5:N0} |",
                        p.DatasetSize,
                        p.AlgorithmName,
                        p.OperationDescription,
                        p.ElapsedMs,
                        p.Comparisons,
                        p.Iterations));
                }
            }

            sb.AppendLine();
            sb.AppendLine("## 3. Estadísticas de la Tabla Hash");
            sb.AppendLine("| N | Capacidad (M) | Factor de Carga (α) | Colisiones | Cadena Máx | Cubetas Ocupadas | Prom. Cadena Ocupada | Función Hash |");
            sb.AppendLine("|---:|---:|---:|---:|---:|---:|---:|---|");

            foreach (var report in reports)
            {
                var h = report.HashStats;
                sb.AppendLine(string.Format(
                    CultureInfo.InvariantCulture,
                    "| {0:N0} | {1:N0} | {2:F4} | {3:N0} | {4} | {5:N0} | {6:F2} | `{7}` |",
                    h.ItemCount,
                    h.Capacity,
                    h.LoadFactor,
                    h.TotalCollisions,
                    h.MaxChainLength,
                    h.OccupiedBuckets,
                    h.AverageOccupiedChainLength,
                    h.HashFunctionDescription));
            }

            return sb.ToString();
        }

        public static string ToCsv(IReadOnlyList<ExperimentReport> reports)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Seccion,N,Semilla,Algoritmo,Escenario_o_Operacion,Consultas,Aciertos,Comp_Prom,Comp_Min,Comp_Max,Comp_Total,Iter_Prom,Iter_Min,Iter_Max,Iter_Total,Tiempo_ms,Hash_Capacidad,Hash_FactorCarga,Hash_Colisiones,Hash_CadenaMax");

            foreach (var report in reports)
            {
                foreach (var s in report.ScenarioResults)
                {
                    sb.AppendLine(string.Format(
                        CultureInfo.InvariantCulture,
                        "Busqueda,{0},{1},\"{2}\",{3},{4},{5},{6:F4},{7},{8},{9},{10:F4},{11},{12},{13},{14:F4},,,,",
                        s.DatasetSize,
                        report.Seed,
                        s.AlgorithmName,
                        s.ScenarioName,
                        s.QueryCount,
                        s.Hits,
                        s.Comparisons.Average,
                        s.Comparisons.Min,
                        s.Comparisons.Max,
                        s.Comparisons.Total,
                        s.Iterations.Average,
                        s.Iterations.Min,
                        s.Iterations.Max,
                        s.Iterations.Total,
                        s.TotalTimeMs));
                }

                foreach (var p in report.PreparationResults)
                {
                    sb.AppendLine(string.Format(
                        CultureInfo.InvariantCulture,
                        "Preparacion,{0},{1},\"{2}\",\"{3}\",,,,{4},,,,{5},,,{6:F4},,,,",
                        p.DatasetSize,
                        report.Seed,
                        p.AlgorithmName,
                        p.OperationDescription,
                        p.Comparisons,
                        p.Iterations,
                        p.ElapsedMs));
                }

                var h = report.HashStats;
                sb.AppendLine(string.Format(
                    CultureInfo.InvariantCulture,
                    "TablaHash,{0},{1},\"Tabla Hash\",Estadisticas,,,,,,,,,,,,{2},{3:F4},{4},{5}",
                    h.ItemCount,
                    report.Seed,
                    h.Capacity,
                    h.LoadFactor,
                    h.TotalCollisions,
                    h.MaxChainLength));
            }

            return sb.ToString();
        }
    }
}
