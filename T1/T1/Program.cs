using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int cantidadEstudiantes;
            int nuevos = 0;
            int renovacion = 0;
            int vencidos = 0;

            Console.Write("Ingrese la cantidad de estudiantes: ");
            cantidadEstudiantes = int.Parse(Console.ReadLine());

            for (int i = 1; i <= cantidadEstudiantes; i++)
            {
                Console.Write($"Ingrese el año de ingreso del estudiante {i}: ");
                int anio = int.Parse(Console.ReadLine());

                // Estructura condicional múltiple
                if (anio == 2025)
                {
                    Console.WriteLine("Carnet nuevo");
                    nuevos++;
                }
                else if (anio >= 2023 && anio <= 2024)
                {
                    Console.WriteLine("Carnet en renovación");
                    renovacion++;
                }
                else if (anio < 2023)
                {
                    Console.WriteLine("Carnet vencido, requiere trámite especial");
                    vencidos++;
                }
                else
                {
                    Console.WriteLine("Año inválido");
                }
            }

            // Resumen final
            Console.WriteLine("\nRESUMEN");
            Console.WriteLine("\n-------------------------");
            Console.WriteLine($"Carnets nuevos: {nuevos}");
            Console.WriteLine($"Carnets en renovación: {renovacion}");
            Console.WriteLine($"Carnets vencidos: {vencidos}");
        }
    }
}
