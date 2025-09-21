using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio2S5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese un nota: ");
            int nota= int.Parse(Console.ReadLine());

            if (nota < 0 || nota > 20)
            {
                Console.Write("Error:La nota debe estar entre 0 y 20");
                return;
            }
            switch (nota)
            {
                case int n when (n >= 0 && n <= 10):
                    Console.WriteLine("Desaprobado");
                    break;
                case int n when (n >= 11 && n <= 13):
                    Console.WriteLine("Regular");
                    break;
                case int n when (n >= 14 && n <= 17):
                    Console.WriteLine("Bueno");
                    break;
                case int n when (n >= 18 && n <= 20):
                    Console.WriteLine("Excelente");
                    break;

            }
            if (nota >= 14 && nota % 2 == 0)
            {
                Console.WriteLine("Buen desempeño con nota par");

            }
            if (nota % 2 != 0 || nota <11)
            {
                Console.WriteLine("Necesita reforzar");
            }
            double raiz = Math.Sqrt(nota);
            double cubo = Math.Pow(nota,3 );

            Console.WriteLine("La raiz de la nota es: " + raiz);
            Console.WriteLine("La potencia al cubo de la nota es: " + cubo);
            Console.ReadKey();
        }
    }
}
