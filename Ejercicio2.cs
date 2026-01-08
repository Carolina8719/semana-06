using System;
using System.Collections.Generic;

namespace Ejercicio2
{
    // EJERCICIO 2: Escribir un programa que almacene las asignaturas de un curso 
    // y las muestre por pantalla junto con las notas
    class Asignatura
    {
        public string Nombre { get; set; }
        public double Nota { get; set; }

        public Asignatura(string nombre, double nota)
        {
            Nombre = nombre;
            Nota = nota;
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

        public void MostrarAsignaturasConNotas()
        {
            Console.WriteLine("Notas por asignatura:");
            foreach (var asignatura in asignaturas)
            {
                asignatura.MostrarInfo();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Curso curso = new Curso();
            
            curso.AgregarAsignatura("Matemáticas", 8.5);
            curso.AgregarAsignatura("Física", 7.2);
            curso.AgregarAsignatura("Química", 9.0);
            curso.AgregarAsignatura("Historia", 6.5);
            curso.AgregarAsignatura("Lengua", 8.8);

            curso.MostrarAsignaturasConNotas();
        }
    }
}