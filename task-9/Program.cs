using System.Reflection;

var runnableMethods = typeof(Program)
    .Assembly
    .GetTypes()
    .SelectMany(type => type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly))
    .Where(method => method.GetCustomAttribute<RunnableAttribute>() is not null);

foreach (var method in runnableMethods)
{
    var instance = Activator.CreateInstance(method.DeclaringType!);
    method.Invoke(instance, null);
}

[AttributeUsage(AttributeTargets.Method)]
public sealed class RunnableAttribute : Attribute
{
}

public sealed class GreetingActions
{
    [Runnable]
    public void SayHello()
    {
        Console.WriteLine("Hello from GreetingActions.");
    }

    [Runnable]
    public void SayGoodbye()
    {
        Console.WriteLine("Goodbye from GreetingActions.");
    }
}

public sealed class MathActions
{
    [Runnable]
    public void ShowSum()
    {
        Console.WriteLine($"2 + 3 = {2 + 3}");
    }
}
