using System;

class Program
{
    static void Main(string[] args)
    {
        const int semanas = 5;
        const int dias = 7;
        int[,] temperaturas = new int[semanas, dias];
        Random rand = new Random();

        // primera parte: llenar la matriz con temperaturas aleatorias
        for (int i = 0; i < semanas; i++)
        {
            for (int j = 0; j < dias; j++)
            {
                // usamos aleatoriamente temperaturas entre 7 y 38 grados Celsius
                temperaturas[i, j] = rand.Next(7, 39);
            }
        }

        // de esta manera busco simular que el mes tiene 31 días
        // El día 31 es [4, 2] (Semana 5, Miércoles).
        // Usamos '0' como valor para indicar "día inexistente"
        temperaturas[4, 3] = 0; // Jueves de la semana 5 no existe
        temperaturas[4, 4] = 0; // Viernes de la semana 5 no existe
        temperaturas[4, 5] = 0; // Sábado de la semana 5 no existe
        temperaturas[4, 6] = 0; // Domingo de la semana 5 no existe

        Console.WriteLine("--- Reporte Semanal ---");

        // ---calculamos el maximo y minimo por semana y promedio por semana ---
        for (int i = 0; i < semanas; i++)
        {
            int tempMaxSemana = int.MinValue;
            int tempMinSemana = int.MaxValue;
            int diaMax = -1;
            int diaMin = -1;
            int sumaTemperaturas = 0;
            int diasValidosEnSemana = 0; // usamos para el promedio

            for (int j = 0; j < dias; j++)
            {
                int tempActual = temperaturas[i, j];

                if (tempActual != 0)
                {
                    diasValidosEnSemana++;
                    sumaTemperaturas += tempActual;

                    // verificamos máximos
                    if (tempActual > tempMaxSemana)
                    {
                        tempMaxSemana = tempActual;
                        diaMax = j;
                    }
                    // verificamos mínimos
                    if (tempActual < tempMinSemana)
                    {
                        tempMinSemana = tempActual;
                        diaMin = j;
                    }
                }
            }

            Console.WriteLine($"Semana {i + 1}:");
            Console.WriteLine($"  Temp. Alta: {tempMaxSemana}°C el día {DiaDeLaSemana(diaMax)}");
            Console.WriteLine($"  Temp. Baja: {tempMinSemana}°C el día {DiaDeLaSemana(diaMin)}");

            Console.WriteLine("------------------------------------------------------------------");
            double promedio = (double)sumaTemperaturas / diasValidosEnSemana;
            Console.WriteLine($"  Promedio Semanal: {promedio:F2}°C (calculado sobre {diasValidosEnSemana} días)");
            Console.WriteLine("------------------------------------------------------------------");
        }

        //calculamos el maximo del mes
        Console.WriteLine("--- Reporte Mensual ---");

        int tempMaxMes = int.MinValue;
        int semanaMax = -1;
        int diaMaxMes = -1;

        for (int i = 0; i < semanas; i++)
        {
            for (int j = 0; j < dias; j++)
            {
                int tempActual = temperaturas[i, j];

                // de esta manera evitamos considerar días inexistentes
                if (tempActual != 0 && tempActual > tempMaxMes)
                {
                    tempMaxMes = tempActual;
                    semanaMax = i;
                    diaMaxMes = j;
                }
            }
        }

        Console.WriteLine($"Temp. más alta del MES: {tempMaxMes}°C");
        Console.WriteLine($"  Ocurrió en la Semana {semanaMax + 1}, el día {DiaDeLaSemana(diaMaxMes)}");
    }

    
    static string DiaDeLaSemana(int dia)
    {
        return dia switch
        {
            0 => "Lunes",
            1 => "Martes",
            2 => "Miércoles",
            3 => "Jueves",
            4 => "Viernes",
            5 => "Sábado",
            6 => "Domingo",
            _ => "Día inválido"
        };
    }
}