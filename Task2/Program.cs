List<int> num1 = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8 };
List<int> num2 = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8 };
// List<int> num2 = new List<int>() { 0, 4, 8, 2, 6, 3, 9, 7 };

bool areEqual = true;

if (num1.Count == num2.Count)
{
    for (int i = 0; i < num1.Count; i++)
    {
        if (num1[i] != num2[i])
        {
            areEqual = false;
            break;
        }
    }
}
else
{
    areEqual = false;
}

System.Console.WriteLine(areEqual);
