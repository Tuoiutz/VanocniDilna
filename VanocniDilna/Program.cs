namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");

        List<Present> presents = new List<Present>();

        while (true)
        {
            string presentName = Console.ReadLine() ?? "";
            
            if (presentName== "") break;

            string presentCostInput = Console.ReadLine() ?? "";
            double.TryParse(presentCostInput, out double presentCost);
            
            presents.Add(new Present(presentName, presentCost));
        }

        foreach (Present p in presents)
        {
            Console.WriteLine($"{p.Name}: {p.Cost}$");
        }

        Console.WriteLine($"Present count: {presents.Count}");
    }
}