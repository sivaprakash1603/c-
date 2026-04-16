try
{
    const string inputFile = "input.txt";
    const string outputFile = "output.txt";

    var text = File.ReadAllText(inputFile);
    var lines = File.ReadAllLines(inputFile);
    var wordCount = text.Split(new[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;

    var result = $"Lines: {lines.Length}{Environment.NewLine}Words: {wordCount}";
    File.WriteAllText(outputFile, result);

    Console.WriteLine("Processing complete.");
    Console.WriteLine(result);
}
catch (FileNotFoundException ex)
{
    Console.WriteLine($"File not found: {ex.FileName}");
}
catch (IOException ex)
{
    Console.WriteLine($"I/O error: {ex.Message}");
}
