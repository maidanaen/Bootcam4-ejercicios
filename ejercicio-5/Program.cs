//Crear una matriz de 5 x 5. Almacenar una ‘I’ en lugares impares y una ‘P’ en lugares pares.Imprimir la matriz por pantalla.
using System;
using System.Collections.Generic;
class Program
{
    static void Main(string[] args)
    {
        const int tamanio = 5;
        char[,] matriz = new char[tamanio, tamanio];
        
        for (int i = 0; i < tamanio; i++)
        {
            for (int j = 0; j < tamanio; j++)
            {
                if ((i + j) % 2 == 0)
                {
                    matriz[i, j] = 'P'; // Posición par
                }
                else
                {
                    matriz[i, j] = 'I'; // Posición impar
                }
            }
        }
        //mostrar la matriz por pantalla
        Console.WriteLine("Matriz 5x5 con 'P' en posiciones pares e 'I' en posiciones impares:");
        for (int i = 0; i < tamanio; i++)
        {
            for (int j = 0; j < tamanio; j++)
            {
                Console.Write(matriz[i, j] + " ");
            }
            Console.WriteLine();
        }
    }
}