var num = new List<int>();

while (true)
{
    int a = Convert.ToInt32(Console.ReadLine());
    if (a == 0) 
    {
        Console.WriteLine("Stopped adding numbers.");
        break;
    }
    num.Add(a);
}

if (num.Count == 0)
{
    Console.WriteLine("The list is empty.");
}
else
{
    Console.WriteLine("The list has numbers.");
}
