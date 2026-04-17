var repository = new InMemoryRepository<Product>();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1. Add product");
    Console.WriteLine("2. View product by id");
    Console.WriteLine("3. Update product");
    Console.WriteLine("4. Delete product");
    Console.WriteLine("5. List all products");
    Console.WriteLine("6. Exit");
    Console.Write("Choose an option: ");

    switch (Console.ReadLine()?.Trim())
    {
        case "1":
            repository.Add(new Product
            {
                Id = ReadInt("Id: "),
                Name = ReadText("Name: "),
                Price = ReadDecimal("Price: ")
            });
            break;
        case "2":
            DisplayProduct(repository.Get(ReadInt("Id: ")));
            break;
        case "3":
            repository.Update(new Product
            {
                Id = ReadInt("Id: "),
                Name = ReadText("Name: "),
                Price = ReadDecimal("Price: ")
            });
            break;
        case "4":
            repository.Delete(ReadInt("Id: "));
            break;
        case "5":
            foreach (var product in repository.GetAll())
            {
                DisplayProduct(product);
            }
            break;
        case "6":
            return;
        default:
            Console.WriteLine("Invalid option.");
            break;
    }
}

static int ReadInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out var value))
        {
            return value;
        }

        Console.WriteLine("Please enter a valid number.");
    }
}

static decimal ReadDecimal(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (decimal.TryParse(Console.ReadLine(), out var value))
        {
            return value;
        }

        Console.WriteLine("Please enter a valid decimal value.");
    }
}

static string ReadText(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var value = Console.ReadLine()?.Trim();
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        Console.WriteLine("Value cannot be empty.");
    }
}

static void DisplayProduct(Product? product)
{
    if (product is null)
    {
        Console.WriteLine("Product not found.");
        return;
    }

    Console.WriteLine($"{product.Id}: {product.Name} - {product.Price:C}");
}

public interface IEntity
{
    int Id { get; set; }
}

public interface IRepository<T> where T : class, IEntity
{
    void Add(T item);
    T? Get(int id);
    IEnumerable<T> GetAll();
    void Update(T item);
    void Delete(int id);
}

public sealed class InMemoryRepository<T> : IRepository<T> where T : class, IEntity
{
    private readonly List<T> _items = new();

    public void Add(T item) => _items.Add(item);
    public T? Get(int id) => _items.FirstOrDefault(item => item.Id == id);
    public IEnumerable<T> GetAll() => _items;

    public void Update(T item)
    {
        var existing = Get(item.Id);
        if (existing is not null)
        {
            var index = _items.IndexOf(existing);
            _items[index] = item;
        }
    }

    public void Delete(int id) => _items.RemoveAll(item => item.Id == id);
}

public sealed class Product : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

