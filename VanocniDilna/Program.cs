namespace VanocniDilna;

class Program
{
    List<string> seznam = new List<string>();
    string darek;
    public void NacteniDarku()
    {
        Console.WriteLine("Zadej, co Ježíšek nadělí (ukončíš prázdným řádkem):");
        do
        {
            darek = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(darek))
            {
                seznam.Add(darek);
            }
        } while (!string.IsNullOrWhiteSpace(darek));
    }
    public void VypisDarku()
    {
            Console.WriteLine("\nSeznam dárků:");
            for (int i = 0; i < seznam.Count; i++)
            {
                Console.WriteLine((i + 1) + " - " + seznam[i]);
            }
    }

    public void PocetDarku()
    {
        Console.WriteLine("\nSeznam dárků:");
        int pocet = 0;
        foreach (var d in seznam)
        {
            pocet++;
        }
        Console.WriteLine($"\nCelkový počet dárků: {seznam.Count}");
        Console.WriteLine("Stisknutím Enter ukončíte program...");
        Console.ReadLine();
    }

        

static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");
        Program program = new Program();
        program.NacteniDarku();
        program.VypisDarku();
        program.PocetDarku();
    }
}