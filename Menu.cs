using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Menu
    {
        public void Execute()
        {
            float b;
            float h;
            float r;
            string figure;
            Console.WriteLine("Introduce de que forma geometrica quieres encontrar el area");
            figure = Console.ReadLine();
            if (figure == "Triangulo")
            {
                Console.WriteLine("Introduce la base");
                b = float.Parse(Console.ReadLine());
                Console.WriteLine("Introduce el area");
                h = float.Parse(Console.ReadLine());

                Triangulo t = new Triangulo(b, h);
                Console.WriteLine($"El area es{t.CalculateArea()}");
            }
            else if (figure == "Rectangulo")
            {
                Console.WriteLine("Introduce la base");
                b = float.Parse(Console.ReadLine());
                Console.WriteLine("Introduce el area");
                h = float.Parse(Console.ReadLine());

                Rectangulo t = new Rectangulo(b, h);
                Console.WriteLine($"El area es{t.CalculateArea()}");
            }
            else if (figure == "Circulo")
            {
                Console.WriteLine("Introduce el radio");
                r = float.Parse(Console.ReadLine());

                Circulo t = new Circulo(r);
                Console.WriteLine($"El area es{t.CalculateArea()}");
            }
        }
        

    }
}
