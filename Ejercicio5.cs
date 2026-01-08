using System;
using System.Collections.Generic;
using System.Linq;

namespace Ejercicio5
{
    // EJERCICIO 5: Escribir un programa que almacene productos de la compra
    // y los muestre ordenados alfabéticamente
    class Producto
    {
        public string Nombre { get; set; }

        public Producto(string nombre)
        {
            Nombre = nombre;
        }
    }

    class ListaCompra
    {
        private List<Producto> productos;

        public ListaCompra()
        {
            productos = new List<Producto>();
        }

        public void AgregarProducto(string nombre)
        {
            productos.Add(new Producto(nombre));
        }

        public void MostrarProductos()
        {
            Console.WriteLine("\nProductos ingresados:");
            foreach (var producto in productos)
            {
                Console.WriteLine($"- {producto.Nombre}");
            }
        }

        public void MostrarProductosOrdenados()
        {
            var productosOrdenados = productos.OrderBy(p => p.Nombre).ToList();
            
            Console.WriteLine("\nLista de la compra (ordenada alfabéticamente):");
            foreach (var producto in productosOrdenados)
            {
                Console.WriteLine($"- {producto.Nombre}");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ListaCompra lista = new ListaCompra();
            string producto;

            Console.WriteLine("Ingrese productos (deje en blanco para terminar):");

            do
            {
                Console.Write("Producto: ");
                producto = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(producto))
                {
                    lista.AgregarProducto(producto);
                }

            } while (!string.IsNullOrWhiteSpace(producto));

            lista.MostrarProductos();
            lista.MostrarProductosOrdenados();
        }
    }
}