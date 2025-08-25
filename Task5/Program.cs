var list = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
var sublist = new List<int>();
var add = list.GetRange(1, 3);
sublist.AddRange(add);
foreach (var item in list)
{
    Console.Write(item + " ");
}
Console.WriteLine("- Full list");
foreach (var item in sublist)
{
    Console.Write(item + " ");
}
Console.WriteLine("- Sublist");
