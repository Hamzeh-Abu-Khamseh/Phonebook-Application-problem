using System;


public class Program
{
    public static void Main()
    {
        Dictionary<string,string>Phonebook = new Dictionary<string, string>()
        {
            { "Alice", "123-456-7890" },
            { "Bob", "987-654-3210" },
            { "Charlie", "555-555-5555" }
        };

        Console.WriteLine($"Alice's phone number is: {Phonebook["Alice"]}");


        Console.ReadKey();
    }
}