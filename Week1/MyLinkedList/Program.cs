using MyLinkedList;

var numbers = new MyLinkedList<int>();
numbers.AddLast(10);
numbers.AddLast(20);
numbers.AddFirst(5);

Console.WriteLine("Numbers:");
foreach (int n in numbers)
{
    Console.WriteLine(n);
}

Console.WriteLine($"Count: {numbers.Count}");
Console.WriteLine($"Contains 20: {numbers.Contains(20)}");

numbers.Remove(10);
Console.WriteLine($"Count after Remove(10): {numbers.Count}");

var names = new MyLinkedList<string>();
names.AddLast("Ana");
names.AddLast("Marko");
Console.WriteLine($"Removed first: {names.RemoveFirst()}");