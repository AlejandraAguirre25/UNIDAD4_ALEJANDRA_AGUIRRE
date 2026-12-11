using System;
using System.Collections.Generic;

namespace ExamenGrafoAlternativo
{
    class GrafoOrdenado
    {
        private readonly Dictionary<int, SortedSet<int>> _listaAdyacencia = new Dictionary<int, SortedSet<int>>();

        public void AgregarVertice(int v)
        {
            if (!_listaAdyacencia.ContainsKey(v))
            {
                _listaAdyacencia[v] = new SortedSet<int>();
            }
        }

        public void AgregarArista(int u, int v)
        {
            AgregarVertice(u);
            AgregarVertice(v);

            if (u == v) return;

            _listaAdyacencia[u].Add(v);
            _listaAdyacencia[v].Add(u);
        }

        public void MostrarVecinos(int v)
        {
            if (!_listaAdyacencia.TryGetValue(v, out SortedSet<int>? vecinos))
            {
                Console.WriteLine($"El vértice {v} no existe.");
                return;
            }

            Console.WriteLine($"Vecinos de {v}: [{string.Join(", ", vecinos)}]");
        }

        public void RecorridoDFS(int inicio)
        {
            if (!_listaAdyacencia.ContainsKey(inicio))
            {
                Console.WriteLine($"El vértice {inicio} no existe.");
                return;
            }

            var visitados = new HashSet<int>();
            var pila = new Stack<int>();
            pila.Push(inicio);

            Console.Write($"DFS (iterativo) desde {inicio}: ");
            while (pila.Count > 0)
            {
                int actual = pila.Pop();
                if (visitados.Add(actual))
                {
                    Console.Write($"{actual} ");

                    foreach (int vecino in _listaAdyacencia[actual])
                    {
                        if (!visitados.Contains(vecino))
                        {
                            pila.Push(vecino);
                        }
                    }
                }
            }
            Console.WriteLine();
        }

        public void RecorridoBFS(int inicio)
        {
            if (!_listaAdyacencia.ContainsKey(inicio))
            {
                Console.WriteLine($"El vértice {inicio} no existe.");
                return;
            }

            var visitados = new HashSet<int> { inicio };
            var cola = new Queue<int>();
            cola.Enqueue(inicio);

            Console.Write($"BFS desde {inicio}: ");
            while (cola.Count > 0)
            {
                int actual = cola.Dequeue();
                Console.Write($"{actual} ");

                foreach (int vecino in _listaAdyacencia[actual])
                {
                    if (visitados.Add(vecino))
                    {
                        cola.Enqueue(vecino);
                    }
                }
            }
            Console.WriteLine();
        }
    }

    class Program
    {
        static void Main()
        {
            var g = new GrafoOrdenado();

            g.AgregarArista(1, 2);
            g.AgregarArista(1, 3);
            g.AgregarArista(2, 4);
            g.AgregarArista(3, 5);
            g.AgregarArista(4, 5);
            g.AgregarVertice(6);

            g.MostrarVecinos(1);
            g.MostrarVecinos(6);
            g.RecorridoDFS(1);
            g.RecorridoBFS(1);
        }
    }
}
