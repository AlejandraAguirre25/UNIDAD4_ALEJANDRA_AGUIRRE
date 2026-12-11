using System;
using System.Collections.Generic;

namespace ExamenBSTAlternativo
{
    class NodoBST
    {
        public int Dato { get; set; }
        public NodoBST? HijoIzq { get; set; }
        public NodoBST? HijoDer { get; set; }

        public NodoBST(int dato)
        {
            Dato = dato;
        }
    }

    class BSTIterativo
    {
        private NodoBST? _raiz;

        public void Insertar(int numero)
        {
            if (_raiz == null)
            {
                _raiz = new NodoBST(numero);
                Console.WriteLine($"Raíz {numero} insertada.");
                return;
            }

            NodoBST? actual = _raiz;
            while (actual != null)
            {
                if (numero == actual.Dato)
                {
                    Console.WriteLine($"El número {numero} ya existe; no se inserta duplicado.");
                    return;
                }

                if (numero < actual.Dato)
                {
                    if (actual.HijoIzq == null)
                    {
                        actual.HijoIzq = new NodoBST(numero);
                        Console.WriteLine($"Insertado {numero} a la izquierda de {actual.Dato}.");
                        return;
                    }
                    actual = actual.HijoIzq;
                }
                else
                {
                    if (actual.HijoDer == null)
                    {
                        actual.HijoDer = new NodoBST(numero);
                        Console.WriteLine($"Insertado {numero} a la derecha de {actual.Dato}.");
                        return;
                    }
                    actual = actual.HijoDer;
                }
            }
        }

        public bool Existe(int objetivo)
        {
            NodoBST? cursor = _raiz;
            while (cursor != null)
            {
                if (objetivo == cursor.Dato) return true;
                cursor = objetivo < cursor.Dato ? cursor.HijoIzq : cursor.HijoDer;
            }
            return false;
        }

        public (List<int> pre, List<int> ino, List<int> pos) ObtenerRecorridos()
        {
            var pre = new List<int>();
            var ino = new List<int>();
            var pos = new List<int>();

            Recorrer(_raiz, pre, ino, pos);
            return (pre, ino, pos);
        }

        private void Recorrer(NodoBST? nodo, List<int> pre, List<int> ino, List<int> pos)
        {
            if (nodo == null) return;

            pre.Add(nodo.Dato);
            Recorrer(nodo.HijoIzq, pre, ino, pos);
            ino.Add(nodo.Dato);
            Recorrer(nodo.HijoDer, pre, ino, pos);
            pos.Add(nodo.Dato);
        }

        public int TotalNodos()
        {
            return Contar(_raiz);
        }

        private int Contar(NodoBST? nodo)
        {
            if (nodo == null) return 0;
            return 1 + Contar(nodo.HijoIzq) + Contar(nodo.HijoDer);
        }
    }

    class Program
    {
        static void Main()
        {
            var bst = new BSTIterativo();
            int[] entrada = { 45, 25, 65, 15, 35, 55, 75, 25 };

            foreach (int n in entrada)
            {
                bst.Insertar(n);
            }

            int consulta = 55;
            Console.WriteLine($"¿Existe {consulta}? {(bst.Existe(consulta) ? "Sí" : "No")}");

            var (pre, ino, pos) = bst.ObtenerRecorridos();
            Console.WriteLine("Preorden : " + string.Join(" -> ", pre));
            Console.WriteLine("Inorden  : " + string.Join(" -> ", ino));
            Console.WriteLine("Postorden: " + string.Join(" -> ", pos));
            Console.WriteLine("Total de nodos: " + bst.TotalNodos());
        }
    }
}
