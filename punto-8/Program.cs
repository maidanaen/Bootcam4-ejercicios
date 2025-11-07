using System;

class Program
{
    static void Main(string[] args)
    {
       
        const int TAMAÑO = 10;
        const int CANTIDAD_X = 15; // Número de 'X' a esconder (menos de 50)
        const int VIDAS_INICIALES = 3;

        // Matriz 'solucion' (guarda las 'X' y '*')
        char[,] solucion = new char[TAMAÑO, TAMAÑO];

        // Matriz 'visitado' registra los tiros del jugador
        bool[,] visitado = new bool[TAMAÑO, TAMAÑO];

        Random rand = new Random();

        int vidas = VIDAS_INICIALES;
        int aciertos = 0;

        // Preparamos el tablero llenándolo de '*' y luego escondiendo las 'X'
        InicializarTablero(solucion, TAMAÑO, '*');
        EsconderX(solucion, TAMAÑO, CANTIDAD_X, rand);

        Console.WriteLine("--- ¡Bienvenido al Buscador de 'X'! ---");
        Console.WriteLine($"Hay {CANTIDAD_X} 'X' escondidas en un tablero de {TAMAÑO}x{TAMAÑO}.");
        Console.WriteLine($"Tienes {vidas} vidas para encontrarlas. ¡Suerte!");
        Console.WriteLine("--------------------------------------------");

        // --- 2. Bucle Principal del Juego ---
        // El juego continúa mientras el jugador tenga vidas Y no haya encontrado todas las X
        while (vidas > 0 && aciertos < CANTIDAD_X)
        {
            Console.WriteLine($"\nAciertos: {aciertos} de {CANTIDAD_X} | Vidas restantes: {vidas}");

            // Pedimos coordenadas (fila y columna)
            int fila = PedirCoordenada("fila", TAMAÑO);
            int col = PedirCoordenada("columna", TAMAÑO);

            // --- 3. Lógica de Acierto/Fallo ---

            // Verificar si ya disparó en este lugar
            if (visitado[fila, col])
            {
                Console.WriteLine("¡Ya disparaste en esa coordenada! Intenta de nuevo.");
                continue; // Vuelve al inicio del 'while' sin gastar vida
            }

            // Marcar la coordenada como visitada
            visitado[fila, col] = true;

            // Verificar si hay una 'X' en la matriz 'solucion'
            if (solucion[fila, col] == 'X')
            {
                aciertos++;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"¡ACERTASTE! Diste en [{fila}, {col}]. ¡Faltan {CANTIDAD_X - aciertos}!");
                Console.ResetColor();
            }
            else // Si no hay una 'X', hay un '*'
            {
                vidas--;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"¡FALLASTE! En [{fila}, {col}] no había nada. Te quedan {vidas} vidas.");
                Console.ResetColor();
            }
        }

        // --- 4. Fin del Juego ---
        Console.WriteLine("\n--- JUEGO TERMINADO ---");

        if (aciertos == CANTIDAD_X)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("¡FELICIDADES! ¡GANASTE! Encontraste todas las 'X'.");
            Console.ResetColor();
        }
        else // Si sale del bucle y no fue por aciertos, fue por vidas
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("¡PERDISTE! Te quedaste sin vidas.");
            Console.ResetColor();
        }

        // Imprimir la solución final
        Console.WriteLine("\nEl tablero final era:");
        ImprimirTableroSolucion(solucion, TAMAÑO);
    }

    // --- Métodos de Ayuda (Helper Functions) ---

    // Llena toda la matriz con un carácter inicial (en este caso, '*')
    static void InicializarTablero(char[,] tablero, int tamaño, char caracter)
    {
        for (int i = 0; i < tamaño; i++)
        {
            for (int j = 0; j < tamaño; j++)
            {
                tablero[i, j] = caracter;
            }
        }
    }

    // Coloca las 'X' en posiciones aleatorias
    static void EsconderX(char[,] tablero, int tamaño, int cantidad, Random rand)
    {
        for (int i = 0; i < cantidad; i++)
        {
            int rFila, rCol;
            // Usamos un 'do-while' para asegurar que no ponemos una 'X'
            // encima de otra 'X' que ya existía (en caso de aleatorio repetido)
            do
            {
                rFila = rand.Next(0, tamaño); // rand.Next(min, max) -> max no se incluye
                rCol = rand.Next(0, tamaño);
            }
            while (tablero[rFila, rCol] == 'X');

            // Encontramos un lugar vacío ('*'), ponemos la 'X'
            tablero[rFila, rCol] = 'X';
        }
    }

    // Pide al usuario una coordenada (fila o col) y la valida
    static int PedirCoordenada(string tipo, int max)
    {
        int coordenada;
        while (true)
        {
            Console.Write($"Ingresa {tipo} (0 a {max - 1}): ");
            // int.TryParse es más seguro que int.Parse, no crashea si pones "hola"
            if (int.TryParse(Console.ReadLine(), out coordenada))
            {
                // Si es un número, verificamos que esté en el rango
                if (coordenada >= 0 && coordenada < max)
                {
                    return coordenada; // Valor válido, salimos
                }
                else
                {
                    Console.WriteLine($"Error: El número debe estar entre 0 y {max - 1}.");
                }
            }
            else
            {
                Console.WriteLine("Error: Debes ingresar un número válido.");
            }
        }
    }

    // Imprime la matriz solución al final, con formato
    static void ImprimirTableroSolucion(char[,] tablero, int tamaño)
    {
        Console.WriteLine();
        // Encabezado de Columnas (0 1 2 3...)
        Console.Write("    "); // Espacio para los números de fila
        for (int k = 0; k < tamaño; k++)
        {
            Console.Write(k + " ");
        }
        Console.WriteLine("\n  +---------------------"); // Separador

        // Filas
        for (int i = 0; i < tamaño; i++)
        {
            Console.Write(i + " | "); // Encabezado de Fila (0 | ...)
            for (int j = 0; j < tamaño; j++)
            {
                if (tablero[i, j] == 'X')
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(tablero[i, j] + " ");
                    Console.ResetColor();
                }
                else
                {
                    Console.Write(tablero[i, j] + " ");
                }
            }
            Console.WriteLine(); // Salto de línea al final de la fila
        }
    }
}