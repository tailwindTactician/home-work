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

num.Sort();
Console.WriteLine("Your array is sorted ↓");

foreach (var item in num)
{
    Console.Write(item + " ");
}
