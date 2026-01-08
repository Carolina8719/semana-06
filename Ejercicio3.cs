using System;
using System.Collections.Generic;

namespace Ejercicio3
{
    // EJERCICIO 3: Escribir un programa que almacene las asignaturas 
    // y muestre solo las aprobadas (nota >= 5.0)
    class Asignatura
    {
        public string Nombre { get; set; }
        public double Nota { get; set; }

        public Asignatura(string nombre, double nota)
        {
            Nombre = nombre;
            Nota = nota;
        }

        public bool EstaAprobada()
        {
            return Nota >= 5.0;
        }

        public void MostrarInfo()
        {
            Console.WriteLine($"{Nombre}: {Nota:F2}");
        }
    }

    class Curso
    {
        private List<Asignatura> asignaturas;

        public Curso()
        {
            asignaturas = new List<Asignatura>();
        }

        public void AgregarAsignatura(string nombre, double nota)
        {
            asignaturas.Add(new Asignatura(nombre, nota));
        }

        public void MostrarTodasLasNotas()
        {
            Console.WriteLine("Todas las notas:");
            foreach (var asignatura in asignaturas)
            {
                asignatura.MostrarInfo();
            }
        }

        public void MostrarAsignaturasAprobadas()
        {
            Console.WriteLine("\nAsignaturas aprobadas (nota >= 5.0):");
            foreach (var asignatura in asignaturas)
            {
                if (asignatura.EstaAprobada())
                {
                    Console.WriteLine($"- {asignatura.Nombre}");
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Curso curso = new Curso();
            
            curso.AgregarAsignatura("Matemáticas", 8.5);
            curso.AgregarAsignatura("Física", 4.2);
            curso.AgregarAsignatura("Química", 7.8);
            curso.AgregarAsignatura("Historia", 5.5);
            curso.AgregarAsignatura("Lengua", 3.9);

            curso.MostrarTodasLasNotas();
            curso.MostrarAsignaturasAprobadas();
        }
    }
}