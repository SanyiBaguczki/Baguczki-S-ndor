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
            int[] homesekletek = { 12, 8, -1, 5, 14, 7, 2 };
            int minim = 0;
            int maxim = 0;
            int atlag = 0;
            Console.WriteLine($"Heti höméséklet: {string.Join(" ",homesekletek)}");
            for (int i = 0; i < homesekletek.Length; i++)
            {
                maxim = Math.Max(maxim, homesekletek[i]);
                minim = Math.Min(minim, homesekletek[i]);
                atlag = Math.(minim/
                    maxim, homesekletek[i]);
            }
            Console.WriteLine($"A legalacsonyab höméséklet: {minim}");
            Console.WriteLine($"A legmagasabb höméséklet: {maxim}");
            Console.WriteLine($"Az átlag höméséklet: {atlag}");




         Console.ReadKey();
        }
    }
}
