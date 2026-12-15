using System.Diagnostics;
using Tarea62.Algorithms;
using Tarea62.Models;

namespace Tarea62.Engine
{
    /// <summary>
    /// Motor de evaluación empírica encargado de generar conjuntos de datos reproducibles,
    /// ejecutar la preparación de estructuras y medir comparaciones, iteraciones y tiempos
    /// para búsquedas exitosas y fallidas.
    /// </summary>
    public sealed class ExperimentRunner
    {
        public ExperimentReport RunExperiment(
            int datasetSize,
            int seed,
            int queriesPerScenario,
            double targetLoadFactor = 0.75)
        {
            if (datasetSize < 1)
                throw new ArgumentOutOfRangeException(nameof(datasetSize), "N debe ser mayor o igual a 1.");
            if (queriesPerScenario < 1)
                throw new ArgumentOutOfRangeException(nameof(queriesPerScenario), "La cantidad de consultas debe ser mayor o igual a 1.");

            var rng = new Random(seed);

            // 1. Generar N claves únicas pares en [2, 20 * N]
            //    Al usar enteros pares para el conjunto y enteros impares para las consultas fallidas,
            //    garantizamos claves ausentes distribuidas dentro del mismo rango de valores.
            int[] data = GenerateUniqueEvenDataset(datasetSize, rng);
            int[] existingQueries = GenerateExistingQueries(data, queriesPerScenario, rng);
            int[] missingQueries = GenerateMissingOddQueries(datasetSize, queriesPerScenario, rng);

            // 2. Fase de preparación
            var preparations = new List<PreparationMetrics>
            {
                new PreparationMetrics
                {
                    AlgorithmName = SequentialSearch.DisplayName,
                    DatasetSize = datasetSize,
                    OperationDescription = "Ninguna (usa el arreglo original sin ordenar)",
                    ElapsedMs = 0.0,
                    Comparisons = 0,
                    Iterations = 0
                }
            };

            var sw = Stopwatch.StartNew();
            int[] sortedData = BinarySearch.PrepareSortedCopy(data, out long sortComparisons, out long sortIterations);
            sw.Stop();
            preparations.Add(new PreparationMetrics
            {
                AlgorithmName = BinarySearch.DisplayName,
                DatasetSize = datasetSize,
                OperationDescription = "Copia + Ordenamiento MergeSort desde cero",
                ElapsedMs = sw.Elapsed.TotalMilliseconds,
                Comparisons = sortComparisons,
                Iterations = sortIterations
            });

            var hashTable = new CustomHashTable(datasetSize, targetLoadFactor);
            sw.Restart();
            hashTable.BuildFromArray(data, out long hashBuildComparisons, out long hashBuildIterations);
            sw.Stop();
            preparations.Add(new PreparationMetrics
            {
                AlgorithmName = CustomHashTable.DisplayName,
                DatasetSize = datasetSize,
                OperationDescription = "Construcción e inserción en cubetas (encadenamiento)",
                ElapsedMs = sw.Elapsed.TotalMilliseconds,
                Comparisons = hashBuildComparisons,
                Iterations = hashBuildIterations
            });

            HashTableStats hashStats = hashTable.GetStats();

            // 3. Fase de evaluación empírica (Exitosas vs Fallidas)
            var scenarios = new List<ScenarioMetrics>
            {
                EvaluateScenario(SequentialSearch.DisplayName, datasetSize, "Exitosa", existingQueries, q => SequentialSearch.Search(data, q)),
                EvaluateScenario(SequentialSearch.DisplayName, datasetSize, "Fallida", missingQueries, q => SequentialSearch.Search(data, q)),

                EvaluateScenario(BinarySearch.DisplayName, datasetSize, "Exitosa", existingQueries, q => BinarySearch.Search(sortedData, q)),
                EvaluateScenario(BinarySearch.DisplayName, datasetSize, "Fallida", missingQueries, q => BinarySearch.Search(sortedData, q)),

                EvaluateScenario(CustomHashTable.DisplayName, datasetSize, "Exitosa", existingQueries, q => hashTable.Search(q)),
                EvaluateScenario(CustomHashTable.DisplayName, datasetSize, "Fallida", missingQueries, q => hashTable.Search(q))
            };

            return new ExperimentReport
            {
                DatasetSize = datasetSize,
                Seed = seed,
                QueriesPerScenario = queriesPerScenario,
                ScenarioResults = scenarios,
                PreparationResults = preparations,
                HashStats = hashStats
            };
        }

        private static ScenarioMetrics EvaluateScenario(
            string algorithmName,
            int datasetSize,
            string scenarioName,
            int[] queries,
            Func<int, SearchResult> searchFunc)
        {
            int count = queries.Length;
            long[] comparisons = new long[count];
            long[] iterations = new long[count];
            int hits = 0;

            var sw = Stopwatch.StartNew();
            for (int i = 0; i < count; i++)
            {
                SearchResult result = searchFunc(queries[i]);
                comparisons[i] = result.Comparisons;
                iterations[i] = result.Iterations;
                if (result.Found)
                {
                    hits++;
                }
            }
            sw.Stop();

            return new ScenarioMetrics
            {
                AlgorithmName = algorithmName,
                DatasetSize = datasetSize,
                ScenarioName = scenarioName,
                QueryCount = count,
                Hits = hits,
                Comparisons = MetricStats.FromValues(comparisons),
                Iterations = MetricStats.FromValues(iterations),
                TotalTimeMs = sw.Elapsed.TotalMilliseconds
            };
        }

        private static int[] GenerateUniqueEvenDataset(int n, Random rng)
        {
            int[] data = new int[n];
            var used = new HashSet<int>(n);
            int maxHalf = Math.Max(n * 10, 100);

            int i = 0;
            while (i < n)
            {
                int candidate = rng.Next(1, maxHalf + 1) * 2;
                if (used.Add(candidate))
                {
                    data[i++] = candidate;
                }
            }

            return data;
        }

        private static int[] GenerateExistingQueries(int[] data, int count, Random rng)
        {
            int[] queries = new int[count];
            for (int i = 0; i < count; i++)
            {
                queries[i] = data[rng.Next(data.Length)];
            }
            return queries;
        }

        private static int[] GenerateMissingOddQueries(int datasetSize, int count, Random rng)
        {
            int[] queries = new int[count];
            int maxHalf = Math.Max(datasetSize * 10, 100);

            for (int i = 0; i < count; i++)
            {
                queries[i] = rng.Next(1, maxHalf + 1) * 2 + 1;
            }

            return queries;
        }
    }
}
