namespace Tarea62.Models
{
    /// <summary>
    /// Resultado individual de una operación de búsqueda.
    /// </summary>
    public readonly struct SearchResult
    {
        public bool Found { get; }
        public int Position { get; }
        public long Comparisons { get; }
        public long Iterations { get; }

        public SearchResult(bool found, int position, long comparisons, long iterations)
        {
            Found = found;
            Position = position;
            Comparisons = comparisons;
            Iterations = iterations;
        }
    }

    /// <summary>
    /// Estadísticas agregadas (promedio, mínimo, máximo y total) para una métrica discreta.
    /// </summary>
    public sealed class MetricStats
    {
        public double Average { get; init; }
        public long Min { get; init; }
        public long Max { get; init; }
        public long Total { get; init; }

        public static MetricStats FromValues(IReadOnlyList<long> values)
        {
            if (values.Count == 0)
            {
                return new MetricStats { Average = 0, Min = 0, Max = 0, Total = 0 };
            }

            long sum = 0;
            long min = long.MaxValue;
            long max = long.MinValue;

            for (int i = 0; i < values.Count; i++)
            {
                long v = values[i];
                sum += v;
                if (v < min) min = v;
                if (v > max) max = v;
            }

            return new MetricStats
            {
                Average = (double)sum / values.Count,
                Min = min,
                Max = max,
                Total = sum
            };
        }
    }

    /// <summary>
    /// Métricas empíricas de un algoritmo en un escenario específico (búsquedas exitosas o fallidas).
    /// </summary>
    public sealed class ScenarioMetrics
    {
        public string AlgorithmName { get; init; } = string.Empty;
        public int DatasetSize { get; init; }
        public string ScenarioName { get; init; } = string.Empty;
        public int QueryCount { get; init; }
        public int Hits { get; init; }
        public MetricStats Comparisons { get; init; } = new();
        public MetricStats Iterations { get; init; } = new();
        public double TotalTimeMs { get; init; }
        public double AverageTimeUs => QueryCount > 0 ? (TotalTimeMs * 1000.0) / QueryCount : 0.0;
    }

    /// <summary>
    /// Costo de preparación previo a las búsquedas (ordenamiento o construcción de tabla hash).
    /// </summary>
    public sealed class PreparationMetrics
    {
        public string AlgorithmName { get; init; } = string.Empty;
        public int DatasetSize { get; init; }
        public string OperationDescription { get; init; } = string.Empty;
        public double ElapsedMs { get; init; }
        public long Comparisons { get; init; }
        public long Iterations { get; init; }
    }

    /// <summary>
    /// Estadísticas estructurales de la Tabla Hash después de insertar los N elementos.
    /// </summary>
    public sealed class HashTableStats
    {
        public int Capacity { get; init; }
        public int ItemCount { get; init; }
        public double LoadFactor => Capacity > 0 ? (double)ItemCount / Capacity : 0.0;
        public long TotalCollisions { get; init; }
        public int MaxChainLength { get; init; }
        public int OccupiedBuckets { get; init; }
        public int EmptyBuckets => Capacity - OccupiedBuckets;
        public double AverageOccupiedChainLength => OccupiedBuckets > 0 ? (double)ItemCount / OccupiedBuckets : 0.0;
        public string HashFunctionDescription { get; init; } = string.Empty;
    }

    /// <summary>
    /// Reporte completo de un experimento empírico para un tamaño N y una semilla dada.
    /// </summary>
    public sealed class ExperimentReport
    {
        public int DatasetSize { get; init; }
        public int Seed { get; init; }
        public int QueriesPerScenario { get; init; }
        public IReadOnlyList<ScenarioMetrics> ScenarioResults { get; init; } = Array.Empty<ScenarioMetrics>();
        public IReadOnlyList<PreparationMetrics> PreparationResults { get; init; } = Array.Empty<PreparationMetrics>();
        public HashTableStats HashStats { get; init; } = new();
    }
}
