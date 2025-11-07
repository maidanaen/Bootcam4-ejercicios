using System;
using System.Collections.Generic; // Necesario para usar Dictionary

class Program
{
    // 1. Declaramos el diccionario
    // Lo hacemos 'static' para que sea accesible desde Main y los otros métodos.
    static Dictionary<string, double> calificaciones = new Dictionary<string, double>();

    static void Main(string[] args)
    {
        Console.WriteLine("--- Gestor de Calificaciones ---");

        bool salir = false;
        while (!salir)
        {
            // Mostramos el menú de opciones
            Console.WriteLine("\nMenú Principal:");
            Console.WriteLine("1. Agregar alumno y nota");
            Console.WriteLine("2. Mostrar promedio general");
            Console.WriteLine("3. Mostrar mejor y peor nota");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción (1-4): ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    AgregarAlumno();
                    break;
                case "2":
                    MostrarPromedio();
                    break;
                case "3":
                    MostrarExtremos();
                    break;
                case "4":
                    salir = true;
                    Console.WriteLine("¡Adiós!");
                    break;
                default:
                    Console.WriteLine("Error: Opción no válida. Intente de nuevo.");
                    break;
            }
        }
    }

    // --- a. Agregar alumnos y sus notas ---
    static void AgregarAlumno()
    {
        Console.Write("Ingrese el nombre del alumno: ");
        string nombre = Console.ReadLine();

        // Verificamos que el nombre no esté vacío
        if (string.IsNullOrWhiteSpace(nombre))
        {
            Console.WriteLine("El nombre no puede estar vacío.");
            return;
        }

        double nota;
        while (true) // Bucle hasta que ingrese una nota válida
        {
            Console.Write($"Ingrese la nota de {nombre} (ej: 7.5): ");

            // Usamos TryParse para evitar errores si el usuario escribe "hola"
            if (double.TryParse(Console.ReadLine(), out nota))
            {
                break; // Número válido, salimos del bucle
            }
            else
            {
                Console.WriteLine("Error: Debe ingresar un número válido.");
            }
        }

        // Esta sintaxis es genial:
        // Si el 'nombre' (clave) no existe, lo agrega.
        // Si el 'nombre' ya existe, actualiza su 'nota' (valor).
        calificaciones[nombre] = nota;

        Console.WriteLine($"¡Guardado! {nombre} tiene un {nota}.");
    }

    // --- b. Mostrar el promedio general del curso ---
    static void MostrarPromedio()
    {
        // Primero, chequear si hay alumnos. No podemos dividir por cero.
        if (calificaciones.Count == 0)
        {
            Console.WriteLine("No hay alumnos cargados para calcular un promedio.");
            return;
        }

        double sumaTotal = 0.0;

        // Usamos 'foreach' como dice el HINT
        // 'alumno' será un KeyValuePair<string, double>
        foreach (KeyValuePair<string, double> alumno in calificaciones)
        {
            // Acumulamos solo el Valor (la nota)
            sumaTotal += alumno.Value;
        }

        double promedio = sumaTotal / calificaciones.Count;

        // :F2 formatea el número para mostrar solo 2 decimales
        Console.WriteLine($"El promedio general del curso es: {promedio:F2}");
    }

    // --- c. Indicar el alumno con mejor y peor nota ---
    static void MostrarExtremos()
    {
        // Chequeo de diccionario vacío
        if (calificaciones.Count == 0)
        {
            Console.WriteLine("No hay alumnos cargados para comparar.");
            return;
        }

        // Inicializamos los 'trackers'
        // Empezamos con los valores más extremos posibles
        double notaMaxima = double.MinValue; // El número más pequeño posible
        double notaMinima = double.MaxValue; // El número más grande posible

        string alumnoMax = "";
        string alumnoMin = "";

        // Recorremos con 'foreach'
        foreach (KeyValuePair<string, double> alumno in calificaciones)
        {
            // 1. Chequear si encontramos una NUEVA nota MÁXIMA
            if (alumno.Value > notaMaxima)
            {
                notaMaxima = alumno.Value; // Actualizamos la nota
                alumnoMax = alumno.Key;   // Guardamos el nombre (la clave)
            }

            // 2. Chequear si encontramos una NUEVA nota MÍNIMA
            if (alumno.Value < notaMinima)
            {
                notaMinima = alumno.Value; // Actualizamos la nota
                alumnoMin = alumno.Key;   // Guardamos el nombre
            }
        }

        // Imprimimos los resultados
        Console.WriteLine($"Mejor nota: {alumnoMax} (Nota: {notaMaxima})");
        Console.WriteLine($"Peor nota: {alumnoMin} (Nota: {notaMinima})");
    }
}