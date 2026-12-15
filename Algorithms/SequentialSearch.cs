using Tarea62.Models;

namespace Tarea62.Algorithms
{
    /// <summary>
    /// Implementación desde cero de Búsqueda Secuencial (Lineal).
    /// No requiere que el arreglo esté ordenado. Complejidad temporal: O(N).
    /// </summary>
    public static class SequentialSearch
    {
        public const string DisplayName = "Búsqueda Secuencial";

        /// <summary>
        /// Recorre el arreglo elemento por elemento desde el índice 0 hasta encontrar la clave
        /// o alcanzar el final del arreglo.
        /// </summary>
        public static SearchResult Search(int[] data, int target)
        {
            long comparisons = 0;
            long iterations = 0;

            for (int i = 0; i < data.Length; i++)
            {
                iterations++;
                comparisons++;

                if (data[i] == target)
                {
                    return new SearchResult(found: true, position: i, comparisons: comparisons, iterations: iterations);
                }
            }

            return new SearchResult(found: false, position: -1, comparisons: comparisons, iterations: iterations);
        }
    }
}
