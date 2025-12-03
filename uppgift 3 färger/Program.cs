using System;

namespace Uppgift_3_färger
{
    class Program
    {
        static void Main()
        {
            string[] färger = { "Röd", "Blå", "Grön", "Gul", "Orange",
                            "Lila", "Svart", "Vit", "Grå", "Rosa" };

            Random slump = new Random();

            Console.Write("Hur många färger vill du slumpa? ");
            int antal = int.Parse(Console.ReadLine());

            for (int i = 0; i < antal; i++)
            {
                int index = slump.Next(färger.Length);
                Console.WriteLine(färger[index]);
            }
        }
    }
}