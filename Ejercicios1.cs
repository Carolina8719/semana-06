using System;
using System.Collections.Generic;

namespace Ejercicio1
{
    // EJERCICIO 1: Escribir un programa que almacene las asignaturas de un curso 
    // en una lista y la muestre por pantalla
    class Asignatura
    {
        public string Nombre { get; set; }

        public Asignatura(string nombre)
        {
            Nombre = nombre;
        }
    }

    class Curso
    {
        private List<Asignatura> asignaturas;

        public Curso()
        {
            asignaturas = new List<Asignatura>();
        }

        public void AgregarAsignatura(string nombre)
        {
            asignaturas.Add(new Asignatura(nombre));
        }

        public void MostrarAsignaturas()
        {
            Console.WriteLine("Asignaturas del curso:");
            foreach (var asignatura in asignaturas)
            {
                Console.WriteLine($"- {asignatura.Nombre}");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Curso curso = new Curso();
            
            curso.AgregarAsignatura("Matemáticas");
            curso.AgregarAsignatura("Física");
            curso.AgregarAsignatura("Química");
            curso.AgregarAsignatura("Historia");
            curso.AgregarAsignatura("Lengua");

            curso.MostrarAsignaturas();
        }
    }
}