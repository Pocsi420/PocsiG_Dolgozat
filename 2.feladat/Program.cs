using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Első szám: ");
            double szam = double.Parse(Console.ReadLine());

            Console.Write("Masodik szam: ");
            double szam2 = double.Parse(Console.ReadLine());

            Console.WriteLine($"Végeredmény: {szam / szam2:F1} ");



            Console.ReadKey();
        }
    }
}
