using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kerület és Terület számitása");
            Console.Write("r= ");
            double r = double.Parse(Console.ReadLine());

            Console.WriteLine($"Kerület={2* r * Math.PI:F2}");
            Console.WriteLine($"Terület={r * r * Math.PI:F2}");
            







            Console.ReadKey();
        }
    }
}
