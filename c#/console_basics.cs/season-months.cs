// TR: Girilen mevsime gore o mevsime ait aylari listeleyen basit konsol uygulamasi.
// EN: Simple console app that lists the months belonging to the entered season.

Console.Write("Enter a season (winter, spring, summer, autumn): ");
string season = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

if (season == "winter")
{
    Console.WriteLine("Winter Months: December, January, February");
}
else if (season == "spring")
{
    Console.WriteLine("Spring Months: March, April, May");
}
else if (season == "summer")
{
    Console.WriteLine("Summer Months: June, July, August");
}
else if (season == "autumn" || season == "fall")
{
    Console.WriteLine("Autumn Months: September, October, November");
}
else
{
    Console.WriteLine("Invalid season entered.");
}
