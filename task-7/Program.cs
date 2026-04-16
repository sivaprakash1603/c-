static async Task<string> FetchDataAsync(string source, int delayMilliseconds, bool shouldFail = false)
{
    await Task.Delay(delayMilliseconds);
    if (shouldFail)
    {
        throw new InvalidOperationException($"{source} failed.");
    }

    return $"{source} completed after {delayMilliseconds}ms";
}

try
{
    var tasks = new[]
    {
        FetchDataAsync("Source A", 1000),
        FetchDataAsync("Source B", 1500),
        FetchDataAsync("Source C", 500)
    };

    var results = await Task.WhenAll(tasks);
    Console.WriteLine("Results:");
    foreach (var result in results)
    {
        Console.WriteLine(result);
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Async error: {ex.Message}");
}
