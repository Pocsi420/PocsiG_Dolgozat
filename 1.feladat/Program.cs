using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Egy kg alma ara: ");
             int szam = int.Parse(Console.ReadLine());

            Console.Write("Hany kg almát veszel: ");
            int szam2 = int.Parse(Console.ReadLine());

            Console.WriteLine($"Ennyi az alma ara {szam * szam2} korona");


            Console.ReadKey();

        }
    }
}
