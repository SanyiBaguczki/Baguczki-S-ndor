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
            int[] szamok = new int[10];
            Random random = new Random();
            for (int i = 0; i < szamok.Length; i++)
            {
                szamok[i] = random.Next(1,101);
            }
            Console.WriteLine($"A töbmnek az elemi: {string.Join(" ",szamok)}");
            int Paratlan = 0;
            int Paros = 0;
            for (int i = 0; i < szamok.Length; i++)
            {
                if (szamok[i]%2==0)
                {
                    Paros++;
                }
                else if (szamok[i]%2==1)
                {
                    Paratlan++;
                }
            }
            
            Console.WriteLine($"A páros számok: {Paros}");
            Console.WriteLine($"A páratlan számok {Paratlan}");


            Console.ReadKey();
        }
    }
}
