using System;

namespace övning
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Skriv in ett meddelande: ");
            string a = Console.ReadLine();

            Console.Write("Hur många steg åt höger ska meddelandet flyttas? ");
            int b = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(); 

            for (int i = 0; i < a.Length; i++)
            {
                for (int j = 0; j < b; j++)
                {
                    Console.Write(" ");
                }

                Console.WriteLine(a[i]);
            }

            Console.WriteLine("\nKlart!");
        }
    }
}

