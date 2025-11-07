using System;
using System.Collections.Generic; // ¡Necesario para usar Queue!

class Program
{
    // Declaramos la cola (fila) de clientes.
    // La hacemos 'static' para que sea accesible desde Main y los otros métodos.
    static Queue<string> filaClientes = new Queue<string>();

    static void Main(string[] args)
    {
        Console.WriteLine("--- Simulador de Atención en Ventanilla ---");

        bool salir = false;
        while (!salir)
        {
            // Mostramos el estado actual y el menú
            Console.WriteLine("\n-------------------------------------");
            Console.WriteLine($"Clientes en espera: {filaClientes.Count}"); // Hint: Count
            Console.WriteLine("1. Agregar cliente a la fila");
            Console.WriteLine("2. Atender siguiente cliente");
            Console.WriteLine("3. Ver quién es el próximo (sin atender)");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine();
            Console.WriteLine(); // Espacio extra

            switch (opcion)
            {
                case "1":
                    AgregarCliente();
                    break;
                case "2":
                    AtenderSiguiente();
                    break;
                case "3":
                    VerProximo();
                    break;
                case "4":
                    salir = true;
                    Console.WriteLine("Cerrando la ventanilla. ¡Adiós!");
                    break;
                default:
                    Console.WriteLine("Error: Opción no válida.");
                    break;
            }
        }
    }

    // --- a. Encolar nombres de clientes ---
    static void AgregarCliente()
    {
        Console.Write("Ingrese el nombre del cliente que llega: ");
        string nombre = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(nombre))
        {
            Console.WriteLine("El nombre no puede estar vacío.");
            return;
        }

        // HINT: Enqueue() -> Agrega un elemento al FINAL de la cola.
        filaClientes.Enqueue(nombre);

        Console.WriteLine($"-> {nombre} se formó en la fila.");
        Console.WriteLine($"Total en fila ahora: {filaClientes.Count}");
    }

    // --- b. Atender (desencolar) ---
    // --- c. Mostrar quién es atendido y cuántos quedan ---
    static void AtenderSiguiente()
    {
        // Primero, revisamos si hay alguien en la fila.
        if (filaClientes.Count == 0)
        {
            Console.WriteLine("¡Excelente! No hay clientes en espera.");
            return;
        }

        // HINT: Dequeue() -> Quita y devuelve el elemento al INICIO de la cola.
        string clienteAtendido = filaClientes.Dequeue();

        Console.WriteLine($"*** ATENDIENDO A: {clienteAtendido} ***");

        // HINT: Count (usado de nuevo para mostrar los restantes)
        Console.WriteLine($"Quedan {filaClientes.Count} clientes en espera.");
    }

    // Método extra para espiar quién sigue
    static void VerProximo()
    {
        if (filaClientes.Count == 0)
        {
            Console.WriteLine("La fila está vacía.");
            return;
        }

        // Peek() -> "Espía" el primer elemento sin sacarlo de la cola.
        string proximoCliente = filaClientes.Peek();
        Console.WriteLine($"El próximo cliente en ser atendido será: {proximoCliente}");
    }
}