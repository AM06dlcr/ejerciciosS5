using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioS5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double precio, precio_final, descuento;
            int codigo;

            Console.Write("Ingrese el precio del producto: S/ ");
            precio = Convert.ToDouble(Console.ReadLine());
            Console.Write("Ingrese el codigo de descuento: ");
            codigo = Convert.ToInt32(Console.ReadLine());

            descuento = 0;

            switch (codigo)
            {
                case 1:
                    descuento = 0.10;
                    break;
                case 2:
                    descuento = 0.15;
                    break;
                case 3:
                    descuento = 0.20;
                    break;
                default:
                    descuento = 0;
                    break;
            }

            if (precio > 500)
            descuento = 0.05;
            precio_final = precio - (precio * descuento);
            Console.WriteLine("El precio final es: S/ " + precio_final);
            Console.ReadKey();

        }
    }
}

