using WeekOne;

using (var handler = new FileHandler("test.txt"))
{
    handler.WriteLine("First line");
    handler.WriteLine("Second line");
}

var h2 = new FileHandler("test2.txt");
h2.Dispose();
h2.Dispose();

try
{
    h2.WriteLine("This should fail");
}
catch (ObjectDisposedException ex)
{
    Console.WriteLine($"Expected exception: {ex.Message}");
}