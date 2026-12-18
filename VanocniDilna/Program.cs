namespace VanocniDilna;

class Program
{
    public void NacteniDarku()
    {
        List<string> seznam = new List<string>();
        string darek;
        Console.WriteLine("Zadej, co Ježíšek nadělí (ukončíš prázdným řádkem):");
        do
        {
            darek = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(darek))
            {
                seznam.Add(darek);
            }
        } 
        while (!string.IsNullOrWhiteSpace(darek));
    }
    
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");
    }
}