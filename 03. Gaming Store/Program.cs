double balance = double.Parse(Console.ReadLine());
string gameName = Console.ReadLine();
double allMoney = balance;

while (gameName != "Game Time")
{
    if (gameName == "OutFall 4")
    {
        balance -= 39.99;
        if (balance >= 0)
        {
            Console.WriteLine("Bought OutFall 4");
        }
        if (balance < 0)
        {
            Console.WriteLine("Too Expensive");
            balance += 39.99;
        }
    }
    if (gameName == "CS: OG")
    {
        balance -= 15.99;
        if (balance >= 0)
        {
            Console.WriteLine("Bought CS: OG");
        }
        if (balance < 0)
        {
            Console.WriteLine("Too Expensive");
            balance += 15.99;
        }
    }
    if (gameName == "Zplinter Zell")
    {
        balance -= 19.99;
        if (balance >= 0)
        {
            Console.WriteLine("Bought Zplinter Zell");
        }
        if (balance < 0)
        {
            Console.WriteLine("Too Expensive");
            balance += 19.99;
        }
    }
    if (gameName == "Honored 2")
    {
        balance -= 59.99;
        if (balance >= 0)
        {
            Console.WriteLine("Bought Honored 2");
        }
        if (balance < 0)
        {
            Console.WriteLine("Too Expensive");
            balance += 59.99;
        }
    }
    if (gameName == "RoverWatch")
    {
        balance -= 29.99;
        if (balance >= 0)
        {
            Console.WriteLine("Bought RoverWatch");
        }
        if (balance < 0)
        {
            Console.WriteLine("Too Expensive");
            balance += 29.99;
        }
    }
    if (gameName == "RoverWatch Origins Edition")
    {
        balance -= 39.99;
        if (balance >= 0)
        {
            Console.WriteLine("Bought RoverWatch Origins Edition");
        }
        if (balance < 0)
        {
            Console.WriteLine("Too Expensive");
            balance += 39.99;
        }
    }
    else if (gameName != "RoverWatch Origins Edition" && gameName != "RoverWatch" && gameName != "Honored 2" && gameName != "Zplinter Zell" && gameName != "CS: OG" && gameName != "OutFall 4"
        )
    {
        Console.WriteLine("Not Found");
    }
    if (balance <= 0)
    {
        Console.WriteLine("Out of money!");
        return;
    }
    gameName = Console.ReadLine();
}
Console.WriteLine($"Total spent: ${allMoney - balance:f2}. Remaining: ${balance:f2}");
