var items = new List<string>();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1. Add item");
    Console.WriteLine("2. Remove item");
    Console.WriteLine("3. Display items");
    Console.WriteLine("4. Exit");
    Console.Write("Choose an option: ");

    var choice = Console.ReadLine()?.Trim();

    switch (choice)
    {
        case "1":
            Console.Write("Enter item: ");
            var item = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(item))
            {
                items.Add(item.ToUpperInvariant());
                Console.WriteLine("Item added.");
            }
            else
            {
                Console.WriteLine("Item cannot be empty.");
            }
            break;
        case "2":
            Console.Write("Enter item to remove: ");
            var toRemove = Console.ReadLine()?.Trim().ToUpperInvariant();
            if (!string.IsNullOrWhiteSpace(toRemove) && items.Remove(toRemove))
            {
                Console.WriteLine("Item removed.");
            }
            else
            {
                Console.WriteLine("Item not found.");
            }
            break;
        case "3":
            Console.WriteLine("Current items:");
            if (items.Count == 0)
            {
                Console.WriteLine("(none)");
            }
            else
            {
                foreach (var value in items)
                {
                    Console.WriteLine($"- {value}");
                }
            }
            break;
        case "4":
            return;
        default:
            Console.WriteLine("Invalid option.");
            break;
    }
}
