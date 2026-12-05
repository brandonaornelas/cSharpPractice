Console.Write("What is your name? ");

string? name = Console.ReadLine();


Console.Write("How many years in support? ");
int years = int.Parse(Console.ReadLine() ?? "0");

Console.WriteLine($"Hi {name}! {years} years of debugging experience is about to pay off.");