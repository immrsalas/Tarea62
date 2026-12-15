using Tarea62.Models;

namespace Tarea62.Algorithms
{
    /// <summary>
    /// Implementación desde cero de una Tabla Hash con encadenamiento separado (listas enlazadas propias)
    /// y función de dispersión multiplicativa de Knuth con módulo primo.
    /// No utiliza Dictionary, HashSet ni LinkedList de .NET.
    /// </summary>
    public sealed class CustomHashTable
    {
        public const string DisplayName = "Tabla Hash (Encadenamiento)";
        public const string HashFormula = "h(k) = ((uint)k * 2654435761) mod M";

        private sealed class HashNode
        {
            public int Key { get; }
            public HashNode? Next { get; set; }

            public HashNode(int key, HashNode? next)
            {
                Key = key;
                Next = next;
            }
        }

        private readonly HashNode?[] _buckets;
        private readonly int _capacity;
        private int _itemCount;
        private long _totalCollisions;

        public CustomHashTable(int expectedItems, double targetLoadFactor = 0.75)
        {
            if (targetLoadFactor <= 0.1 || targetLoadFactor > 2.0)
            {
                targetLoadFactor = 0.75;
            }

            int minCapacity = Math.Max(11, (int)Math.Ceiling(expectedItems / targetLoadFactor));
            _capacity = NextPrime(minCapacity);
            _buckets = new HashNode?[_capacity];
            _itemCount = 0;
            _totalCollisions = 0;
        }

        /// <summary>
        /// Función de dispersión explícita: mezcla multiplicativa de Knuth (32 bits)
        /// seguida de reducción modular sobre una capacidad prima M.
        /// </summary>
        public int ComputeHash(int key)
        {
            uint unsignedKey = unchecked((uint)key);
            ulong mixed = (ulong)unsignedKey * 2654435761UL;
            return (int)(mixed % (uint)_capacity);
        }

        /// <summary>
        /// Inserta todos los elementos del arreglo en la tabla hash, contabilizando
        /// colisiones, comparaciones e iteraciones de inserción.
        /// </summary>
        public void BuildFromArray(int[] data, out long comparisons, out long iterations)
        {
            comparisons = 0;
            iterations = 0;

            for (int i = 0; i < data.Length; i++)
            {
                int key = data[i];
                int bucketIndex = ComputeHash(key);
                iterations++; // Cálculo de hash y acceso a la cubeta

                HashNode? current = _buckets[bucketIndex];
                if (current != null)
                {
                    // La cubeta ya tenía al menos un elemento: ocurre una colisión
                    _totalCollisions++;
                }

                bool alreadyExists = false;
                while (current != null)
                {
                    iterations++;
                    comparisons++;
                    if (current.Key == key)
                    {
                        alreadyExists = true;
                        break;
                    }
                    current = current.Next;
                }

                if (!alreadyExists)
                {
                    // Inserción al inicio de la lista enlazada de la cubeta O(1)
                    _buckets[bucketIndex] = new HashNode(key, _buckets[bucketIndex]);
                    _itemCount++;
                }
            }
        }

        /// <summary>
        /// Busca una clave en la tabla hash.
        /// Registra 1 iteración inicial por el acceso a la cubeta + 1 por cada nodo recorrido,
        /// y 1 comparación por cada clave evaluada en la cadena.
        /// </summary>
        public SearchResult Search(int target)
        {
            long comparisons = 0;
            long iterations = 1; // Cálculo de h(k) y acceso inicial a _buckets[bucketIndex]

            int bucketIndex = ComputeHash(target);
            HashNode? current = _buckets[bucketIndex];

            while (current != null)
            {
                iterations++;
                comparisons++;

                if (current.Key == target)
                {
                    return new SearchResult(found: true, position: bucketIndex, comparisons: comparisons, iterations: iterations);
                }

                current = current.Next;
            }

            return new SearchResult(found: false, position: -1, comparisons: comparisons, iterations: iterations);
        }

        /// <summary>
        /// Calcula y devuelve las estadísticas estructurales actuales de la tabla hash.
        /// </summary>
        public HashTableStats GetStats()
        {
            int maxChain = 0;
            int occupied = 0;

            for (int i = 0; i < _capacity; i++)
            {
                HashNode? current = _buckets[i];
                if (current != null)
                {
                    occupied++;
                    int chainLen = 0;
                    while (current != null)
                    {
                        chainLen++;
                        current = current.Next;
                    }

                    if (chainLen > maxChain)
                    {
                        maxChain = chainLen;
                    }
                }
            }

            return new HashTableStats
            {
                Capacity = _capacity,
                ItemCount = _itemCount,
                TotalCollisions = _totalCollisions,
                MaxChainLength = maxChain,
                OccupiedBuckets = occupied,
                HashFunctionDescription = HashFormula
            };
        }

        private static int NextPrime(int n)
        {
            if (n <= 2) return 2;
            int candidate = (n % 2 == 0) ? n + 1 : n;

            while (!IsPrime(candidate))
            {
                candidate += 2;
            }

            return candidate;
        }

        private static bool IsPrime(int number)
        {
            if (number < 2) return false;
            if (number == 2 || number == 3) return true;
            if (number % 2 == 0 || number % 3 == 0) return false;

            int limit = (int)Math.Sqrt(number);
            for (int i = 5; i <= limit; i += 6)
            {
                if (number % i == 0 || number % (i + 2) == 0)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
