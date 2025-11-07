//Dada las edades de 20 personas guardadas en una lista, imprimir por pantalla cuántos son mayores de edad y cuántos no.
using System;
using System.Collections.Generic;
class Program
{
    static void Main(string[] args)
    {
        Random random = new Random();
        // Lista para almacenar las edades de las personas
        List<int> edadesPersonas = new List<int>();
        Console.WriteLine("Procesando las edades de 20 personas...");
        for (int i = 0; i < 20; i++)
        {
            // Genero aleatoriamente edades entre 1 y 100 para guardar en la lista
            int edadAleatoria = random.Next(1, 101);
            edadesPersonas.Add(edadAleatoria);
        }
        // Contadores para mayores y menores de edad
        int mayoresDeEdad = 0;
        int menoresDeEdad = 0;
        // Contar mayores y menores de edad
        foreach (int edad in edadesPersonas)
        {
            if (edad >= 18)
            {
                mayoresDeEdad++;
            }
            else
            {
                menoresDeEdad++;
            }
        }
        // Mostrar los resultados por pantalla
        Console.WriteLine($"\nCantidad de personas mayores de edad: {mayoresDeEdad}");
        Console.WriteLine($"Cantidad de personas menores de edad: {menoresDeEdad}");
    }
}
