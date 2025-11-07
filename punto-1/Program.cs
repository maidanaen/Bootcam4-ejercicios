// See https://aka.ms/new-console-template for more information
//1. Dado que se tiene almacenado en una lista, los resultados de los últimos 10 exámenes de un alumno, calcular su promedio y mostrar por pantalla las 10 notas de los exámenes y el promedio resultante.
using System;
using System.Collections.Generic;
class Program
{
    static void Main(string[] args)
    {
        Random random = new Random();

        // Lista para almacenar las notas de los exámenes
        List<double> notasExamenes = new List<double>();
         Console.WriteLine("Procesando las 10 ultimas notas de examenes...");
        for (int i = 0; i < 10; i++)
        {
            // Genero notas entre 1.0 y 10.0 de manera aleatoria
            double notaAleatoria = random.Next(10, 101) / 10.0;
            notasExamenes.Add(notaAleatoria);
        }
        // Calcular el promedio de las notas
        double sumaNotas = 0;
        foreach (double nota in notasExamenes)
        {
            sumaNotas += nota;
        }
        double promedio = sumaNotas / notasExamenes.Count;
        // Mostrar las notas y el promedio por pantalla
        Console.WriteLine("\nNotas de los exámenes:");
        foreach (double nota in notasExamenes)
        {
            Console.WriteLine(nota);
        }
        Console.WriteLine($"\nPromedio de las notas: {promedio}");
    }
}