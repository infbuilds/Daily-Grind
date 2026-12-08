// TR: Kullanicidan alinan 5 tam sayi arasindaki en buyuk ve en kucuk sayiyi bulan konsol uygulamasi.
// EN: Console app that finds the largest and smallest numbers among 5 integers entered by the user.

using System;

namespace MinMaxNumber
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = new int[5];

            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write("Enter number " + (i + 1) + ": ");
                numbers[i] = Convert.ToInt32(Console.ReadLine());
            }

            int maxNumber = numbers[0];
            int minNumber = numbers[0];

            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] > maxNumber)
                {
                    maxNumber = numbers[i];
                }

                if (numbers[i] < minNumber)
                {
                    minNumber = numbers[i];
                }
            }

            Console.WriteLine("Largest number entered: " + maxNumber + " | Smallest number entered: " + minNumber);
        }
    }
}
