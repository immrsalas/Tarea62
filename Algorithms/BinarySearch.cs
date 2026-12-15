using Tarea62.Models;

namespace Tarea62.Algorithms
{
    /// <summary>
    /// Implementación desde cero de Búsqueda Binaria y de su fase de preparación
    /// mediante ordenamiento MergeSort (sin delegar a Array.Sort ni Array.BinarySearch).
    /// Complejidad de preparación: O(N log N). Complejidad de búsqueda: O(log N).
    /// </summary>
    public static class BinarySearch
    {
        public const string DisplayName = "Búsqueda Binaria";

        /// <summary>
        /// Crea una copia del arreglo original y la ordena ascendentemente usando MergeSort
        /// implementado desde cero, registrando comparaciones e iteraciones de mezcla.
        /// </summary>
        public static int[] PrepareSortedCopy(int[] source, out long comparisons, out long iterations)
        {
            int n = source.Length;
            int[] copy = new int[n];
            for (int i = 0; i < n; i++)
            {
                copy[i] = source[i];
            }

            comparisons = 0;
            iterations = 0;

            if (n > 1)
            {
                int[] buffer = new int[n];
                MergeSortRecursive(copy, buffer, 0, n - 1, ref comparisons, ref iterations);
            }

            return copy;
        }

        private static void MergeSortRecursive(
            int[] array,
            int[] buffer,
            int left,
            int right,
            ref long comparisons,
            ref long iterations)
        {
            if (left >= right)
            {
                return;
            }

            int mid = left + ((right - left) >> 1);
            MergeSortRecursive(array, buffer, left, mid, ref comparisons, ref iterations);
            MergeSortRecursive(array, buffer, mid + 1, right, ref comparisons, ref iterations);
            Merge(array, buffer, left, mid, right, ref comparisons, ref iterations);
        }

        private static void Merge(
            int[] array,
            int[] buffer,
            int left,
            int mid,
            int right,
            ref long comparisons,
            ref long iterations)
        {
            int i = left;
            int j = mid + 1;
            int k = left;

            while (i <= mid && j <= right)
            {
                iterations++;
                comparisons++;

                if (array[i] <= array[j])
                {
                    buffer[k++] = array[i++];
                }
                else
                {
                    buffer[k++] = array[j++];
                }
            }

            while (i <= mid)
            {
                iterations++;
                buffer[k++] = array[i++];
            }

            while (j <= right)
            {
                iterations++;
                buffer[k++] = array[j++];
            }

            for (int idx = left; idx <= right; idx++)
            {
                array[idx] = buffer[idx];
            }
        }

        /// <summary>
        /// Ejecuta Búsqueda Binaria iterativa sobre un arreglo previamente ordenado.
        /// Contabiliza cada iteración del ciclo y cada comparación de clave.
        /// </summary>
        public static SearchResult Search(int[] sortedData, int target)
        {
            long comparisons = 0;
            long iterations = 0;

            int left = 0;
            int right = sortedData.Length - 1;

            while (left <= right)
            {
                iterations++;
                int mid = left + ((right - left) >> 1);
                int midValue = sortedData[mid];

                comparisons++;
                if (midValue == target)
                {
                    return new SearchResult(found: true, position: mid, comparisons: comparisons, iterations: iterations);
                }

                comparisons++;
                if (midValue < target)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }

            return new SearchResult(found: false, position: -1, comparisons: comparisons, iterations: iterations);
        }
    }
}
