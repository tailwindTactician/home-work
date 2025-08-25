List<int> ints = new List<int>();
while (true)
{
    int a = Convert.ToInt32(Console.ReadLine());
    if (a == 5)
    {
        System.Console.WriteLine("Added!");
        break;
    }
    ints.Add(a);
}
    int b = 0;
    int c = 0;
for (int i = 0; i < ints.Count; i++)
{
    for (int j = 0; j < ints.Count; j++)
    {
        if (ints[i] == ints[j])
        {
            c++;
        }
        if (c == 2)
        {
            b = ints[i];
            break;
        }
        
    }
}
int d = ints.LastIndexOf(b);
System.Console.WriteLine($"The number that was entered twice is: {c}, and the last entered duplicate number is located at index: {d}");
