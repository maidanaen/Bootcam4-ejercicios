using System;

class Program
{
    static void Main(string[] args)
    {
        // Definimos el tamaño de la matriz
        const int tamaño = 10;
        int[,] tablas = new int[tamaño, tamaño];

        // Paso 2: Llenar la fila 0 y la columna 0 con números del 0 al 9
        for (int i = 0; i < tamaño; i++)
        {
            tablas[0, i] = i; // esto seria para el encabezado horizontal
            tablas[i, 0] = i; // este otro seria para el encabezado vertical
        }

        // ahora debemos calcular el interior de la matriz (empezando desde 1)
        for (int i = 1; i < tamaño; i++) // i = Filas (del 1 al 9)
        {
            for (int j = 1; j < tamaño; j++) // j = Columnas (del 1 al 9)
            {
                //calculamos el producto de la fila y columna correspondiente
                tablas[i, j] = tablas[i, 0] * tablas[0, j];
            }
        }

        Console.WriteLine("\n--- Tabla de Multiplicar Completa del 1 al 9 ---");

        for (int i = 0; i < tamaño; i++)
        {
            for (int j = 0; j < tamaño; j++)
            {
                // Usamos "{variable, 4}" logramos alinear los números en columnas de 4 espacios
                Console.Write($"{tablas[i, j],4}");
            }
            // hacemos un salto de línea al final de cada fila
            Console.WriteLine();
        }
    }
}