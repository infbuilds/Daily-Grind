// TR: Kitapci alisveris tutarina gore indirim ve odenecek tutari double degiskenlerle hesaplayan konsol uygulamasi.
// EN: Console app calculating discount and payable amount using double variables based on bookstore purchase total.

using System;

namespace BookstoreDiscount
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Bookstore");
            Console.Write("Enter purchase amount: ");
            double amount = Convert.ToDouble(Console.ReadLine());

            double discount = 0;
            double payableAmount = 0;

            if (amount < 100)
            {
                discount = amount * 0.10;
            }
            else if (amount < 150)
            {
                discount = amount * 0.15;
            }
            else
            {
                discount = amount * 0.20;
            }

            payableAmount = amount - discount;

            Console.WriteLine("Discount = " + discount);
            Console.WriteLine("Payable Amount = " + payableAmount);
        }
    }
}
