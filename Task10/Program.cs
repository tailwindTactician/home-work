using System.Collections.Generic;
using System;

System.Console.WriteLine("Randomayzer is working...");
var num = new List<int>();
Random rnd = new Random();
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
for (int i = 0; i < num.Count; i++)
{
    int j = rnd.Next(num.Count);
    int temp = num[i];
    num[i] = num[j];
    num[j] = temp;
}
System.Console.Write("Random is finished: ");
foreach (var item in num)
{
    System.Console.Write(item + " ");
}