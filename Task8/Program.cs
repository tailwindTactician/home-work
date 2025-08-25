var num = new List<int>();

while (true)
{
    int a = Convert.ToInt32(Console.ReadLine());
    if (a == 0) 
    {
        Console.WriteLine("Stopped adding numbers."); // текст на английском
        break;
    }
    num.Add(a);
}
Console.Write("Before clearing: ");
foreach (var item in num)
{
    Console.Write(item + " ");
}

num.Clear();
Console.WriteLine();
Console.Write("After clearing: ");
foreach (var item in num)
{
    Console.Write(item + " ");
}
