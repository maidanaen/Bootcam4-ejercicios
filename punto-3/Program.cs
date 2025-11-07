//Dado una lista de nombres de estudiantes, imprimir el que tenga más letras, y el que tenga menos letras de todos.
using System;
using System.Collections.Generic;
class Program
{
    static void Main(string[] args)
    {
        // Lista de nombres de estudiantes
        List<string> nombresEstudiantes = new List<string>
        {
            "Ana",
            "Bernardo",
            "Cecilia",
            "Diego",
            "Elena",
            "Fernando",
            "Gabriela",
            "Sebastian",
            "Isabel",
            "Enzo"
        };

        string nombreMasLargo = nombresEstudiantes[0];
        string nombreMasCorto = nombresEstudiantes[0];
        // Recorrer la lista para encontrar los nombres más largo y más corto
        foreach (string nombre in nombresEstudiantes)
        {
            if (nombre.Length > nombreMasLargo.Length)
            {
                nombreMasLargo = nombre;
            }
            if (nombre.Length < nombreMasCorto.Length)
            {
                nombreMasCorto = nombre;
            }
        }
        Console.WriteLine($"Nombre más largo: {nombreMasLargo} ({nombreMasLargo.Length} letras)");
        Console.WriteLine($"Nombre más corto: {nombreMasCorto} ({nombreMasCorto.Length} letras)");
    }
}