while (true)
{
    Console.Write("Enter a positive integer: ");
    var input = Console.ReadLine();

    if (int.TryParse(input, out var number) && number > 0)
    {
        long factorial = 1;
        for (var i = 2; i <= number; i++)
        {
            factorial *= i;
        }

        Console.WriteLine($"{number}! = {factorial}");
        break;
    }

    Console.WriteLine("Invalid input. Please enter a positive integer.");
}
