// TR: Kullanıcının bakiye görüntüleme, para çekme ve yatırma işlemlerini yapabildiği temel konsol ATM uygulaması.
// EN: Basic console ATM application allowing the user to view balance, withdraw, and deposit money.

int balance = 1000;

Console.WriteLine("Welcome to the ATM.");
Console.WriteLine("1 - View Balance | 2 - Withdraw | 3 - Deposit | q - Exit");
Console.Write("Select an operation: ");

string? choice = Console.ReadLine();

if (choice == "1")
{
    Console.WriteLine("Your balance: " + balance);
}
else if (choice == "2")
{
    Console.Write("Enter the amount to withdraw: ");
    int withdrawAmount = Convert.ToInt32(Console.ReadLine());
    balance -= withdrawAmount;
    Console.WriteLine("Remaining balance: " + balance);
}
else if (choice == "3")
{
    Console.Write("Enter the amount to deposit: ");
    int depositAmount = Convert.ToInt32(Console.ReadLine());
    balance += depositAmount;
    Console.WriteLine("Updated balance: " + balance);
}
else if (choice == "q")
{
    Console.WriteLine("Exiting...");
}
else
{
    Console.WriteLine("Please select a valid operation.");
}
