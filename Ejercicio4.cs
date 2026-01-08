using System;
using System.Collections.Generic;

namespace Ejercicio4
{
    // EJERCICIO 4: Escribir un programa que pida números hasta que se introduzca 0
    // y muestre la lista de números en orden inverso
    class ListaNumeros
    {
        private List<int> numeros;

        public ListaNumeros()
        {
            numeros = new List<int>();
        }

        public void AgregarNumero(int numero)
        {
            numeros.Add(numero);
        }

        public void MostrarNumeros()
        {
            Console.WriteLine("\nNúmeros ingresados:");
            foreach (int num in numeros)
            {
                Console.Write($"{num} ");
            }
            Console.WriteLine();
        }

        public void MostrarNumerosInverso()
        {
            Console.WriteLine("\nNúmeros en orden inverso:");
            numeros.Reverse();
            foreach (int num in numeros)
            {
                Console.Write($"{num} ");
            }
            Console.WriteLine();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ListaNumeros lista = new ListaNumeros();
            int numero;

            Console.WriteLine("Ingrese números (0 para terminar):");

            do
            {
                Console.Write("Número: ");
                numero = int.Parse(Console.ReadLine());

                if (numero != 0)
                {
                    lista.AgregarNumero(numero);
                }

            } while (numero != 0);

            lista.MostrarNumeros();
            lista.MostrarNumerosInverso();
        }
    }
}