using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace t1_S63384
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese la cantidad de alumnos: ");
            int n = int.Parse(Console.ReadLine());

            int menor12 = 0;
            int mayor, menor;

            Console.Write("Ingrese la nota del alumno 1: ");
            int nota = int.Parse(Console.ReadLine());

            // Inicializamos mayor y menor con la primera nota
            mayor = nota;
            menor = nota;

            if (nota < 12)
                menor12++;

            for (int i = 2; i <= n; i++)
            {
                Console.Write($"Ingrese la nota del alumno {i}: ");
                nota = int.Parse(Console.ReadLine());

                if (nota < 12)
                    menor12++;

                if (nota > mayor)
                    mayor = nota;

                if (nota < menor)
                    menor = nota;
            }

            Console.WriteLine($"Alumnos con nota menor a 12: {menor12}");
            Console.WriteLine($"La mayor nota es: {mayor}");
            Console.WriteLine($"La menor nota es: {menor}");

            Console.ReadKey(); 
        }
    }
}
