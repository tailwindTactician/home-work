var num = new List<int>();
while (true)
{
    int a = Convert.ToInt32(Console.ReadLine());
    if (a == 0)
    {
        System.Console.WriteLine("You are exit is the mpde of added");
        break;
    }
    num.Add(a);
}
System.Console.Write("Before: ");
foreach (var item in num)
{
    System.Console.Write(item + " ");
}
System.Console.WriteLine();
for (int i = 0; i < num.Count - 1; i++)
{

    if (i % 2 == 0)
    {
        num.Remove(i);
    }
}
System.Console.WriteLine();
System.Console.Write("After: ");
foreach (var item in num)
{
    System.Console.Write(item + " ");
}