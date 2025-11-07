//Crear una variable para guardar los nombres de elementos para una “lista dec supermercado”. Solicitar al usuario que ingrese el nombre de un elemento que va a
//comprar en el super y verificar que el elemento esté en la lista. Si no está, agregarlo e indicar que no estaba. Si está, quitarlo de la lista, y avisar que sí estaba. Al
//finalizar mostrar por pantalla los elementos que no compró y los que compró, pero
//no estaban en la lista. Si se quiere, mostrar también todos los elementos que el
//usuario compró. Para salir el usuario debe ingresar “fin”.
using System;
using System.Collections.Generic;
class Program
{
    static void Main(string[] args)
    {
        // Lista inicial de elementos del supermercado
        List<string> listaSupermercadoOriginal = new List<string>
        {
            "leche",
            "pan",
            "huevos",
            "queso",
            "carne",
            "arroz",
            
        };
        List<string> elementosNoComprados = new List<string>(listaSupermercadoOriginal);
        List<string> elementosCompradosNoEnLista = new List<string>();
        List<string> todosLosElementosComprados = new List<string>();
        Console.WriteLine("Ingrese los elementos que va a comprar (ingrese 'fin' para terminar):");
        while (true)
        {
            string elemento = Console.ReadLine().Trim().ToLower();
            if (elemento == "fin")
            {
                break;
            }

            todosLosElementosComprados.Add(elemento); 

            if (listaSupermercadoOriginal.Contains(elemento))
            {
                
                if (elementosNoComprados.Contains(elemento))
                {
                    elementosNoComprados.Remove(elemento); 
                    Console.WriteLine($"El elemento '{elemento}' estaba en la lista y ha sido comprado.");
                }
                else
                {
                    Console.WriteLine($"El elemento '{elemento}' ESTABA en la lista, pero ya lo habias comprado.");
                }
            }
            else
            {
                elementosCompradosNoEnLista.Add(elemento);
                Console.WriteLine($"El elemento '{elemento}' NO estaba en la lista y ha sido agregado (extra).");
            }
        }
        Console.WriteLine("\nElementos que no compro (quedaron pendientes de la lista original):");
        foreach (string item in elementosNoComprados)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine("\nElementos que compro pero no estaban en la lista (extras):");
        foreach (string item in elementosCompradosNoEnLista)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine("\nTodos los elementos que el usuario compro:");
        foreach (string item in todosLosElementosComprados)
        {
            Console.WriteLine(item);
        }
    }
}