using System;

class Program
{
    static void Main()
    {
        int aprobados = 0;
        int reprobados = 0;
        double sumaNotas = 0;

        for (int i = 1; i <= 10; i++)
        {
            Console.Write("Ingrese la nota del estudiante " + i + ": ");
            double nota = Convert.ToDouble(Console.ReadLine());

            sumaNotas += nota;

            if (nota >= 61)
            {
                Console.WriteLine("El estudiante APRUEBA");
                aprobados++;
            }
            else
            {
                Console.WriteLine("El estudiante REPRUEBA");
                reprobados++;
            }
        }

        double promedio = sumaNotas / 10;

        Console.WriteLine("\nResultados finales:");
        Console.WriteLine("Promedio de la clase: " + promedio);
        Console.WriteLine("Cantidad de aprobados: " + aprobados);
        Console.WriteLine("Cantidad de reprobados: " + reprobados);
    }
}