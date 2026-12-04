// TR: Kullanicidan alinan iki tam sayi ile toplama, cikarma, carpma ve bolme yapan temel konsol uygulamasi.
// EN: Basic console app performing addition, subtraction, multiplication, and division on two integers.

Console.WriteLine("**** Basic Arithmetic Operations ****");
Console.WriteLine();

Console.Write("Enter 1st number: ");
int number1 = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter 2nd number: ");
int number2 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine();

int sum = number1 + number2;
int difference = number1 - number2;
int product = number1 * number2;
int quotient = number1 / number2;

Console.WriteLine("Sum: " + sum);
Console.WriteLine("Difference: " + difference);
Console.WriteLine("Product: " + product);
Console.WriteLine("Quotient: " + quotient);
