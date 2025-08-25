List<int> numbers = new List<int>();

int input;
do
{
    input = Convert.ToInt32(Console.ReadLine());

    if (input != 0)
    {
        numbers.Add(input);
    }
} while (input != 0);

Console.WriteLine("Input stopped.");

for (int i = numbers.Count - 1; i >= 0; i--)
{
    Console.Write(numbers[i] + " ");
}

Console.WriteLine("- List in reverse order.");
