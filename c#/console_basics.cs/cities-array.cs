// TR: Kullanicidan alinan 3 sehir adini bir dizide tutan ve ekrana listeleyen konsol uygulamasi.
// EN: Console app that stores 3 city names entered by the user in an array and lists them.

using System;

namespace CitiesArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] cities = new string[3];

            for (int i = 0; i < 3; i++)
            {
                Console.Write("Enter city: ");
                cities[i] = Console.ReadLine() ?? "";
            }

            Console.WriteLine("****** Cities ******");

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine(cities[i]);
            }
        }
    }
}
