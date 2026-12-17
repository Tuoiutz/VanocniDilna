namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");

        List<string> presents = new List<string>();

        while (true)
        {
            string input = Console.ReadLine() ?? "";
            
            if (input == "") break;
            
            presents.Add(input);
        }

        foreach (string p in presents)
        {
            Console.WriteLine(p);
        }

        Console.WriteLine($"Present count: {presents.Count}");
    }
}