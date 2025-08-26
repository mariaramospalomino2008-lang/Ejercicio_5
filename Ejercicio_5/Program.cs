using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_5
{
    class Program
    {
        static void Main(string[] args)
        {
            int brecta, altura, area;
            Console.WriteLine("Ingrese la base del rectángulo= ");
            brecta = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese la altura del rectángulo= ");
            altura = int.Parse(Console.ReadLine());

            area = brecta * altura;
            Console.WriteLine("El área del rectángulo es: " + area);
        }
    }
}
