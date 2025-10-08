using System;

internal class Program
{
    private static void Main(string[] args)
    {
        int[,] calificaciones = new int[3, 4] 
        { 
            { 85, 90, 78, 92 },
            { 88, 76, 95, 89 }, 
            { 91, 82, 87, 94 } 
        };

        for(int i = 0; i < calificaciones.GetLength(0); i++)
        {
            int suma = 0; 
            for (int j = 0; j < calificaciones.GetLength(1); j++)
            {
                suma += calificaciones[i, j];
            }

            double promedio = (double)suma / calificaciones.GetLength(1);


            Console.WriteLine($"El promedio del estudiante {i + 1} es: {promedio:F2}");

        }

        Console.WriteLine(" ");

        for (int i = 0; i < calificaciones.GetLength(1); i++)
        {
            int sumaM = 0;
            for (int j = 0; j < calificaciones.GetLength(0); j++)
            {
                sumaM += calificaciones[j, i];
            }
            double promedioM = (double)sumaM / calificaciones.GetLength(0);
            Console.WriteLine($"El promedio de la asignatura {i + 1} es: {promedioM:F2}");
        }

    }
}