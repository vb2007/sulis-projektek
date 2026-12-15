namespace Gyogyfurdok_VB_Console;

internal class Program
{
    static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        ApiHandler apiHandler = new ApiHandler("http://localhost:5221/api/");

        int gyogyfurdoCountBudapest = await apiHandler.GyogyfurdokSzama("Budapest");
        Console.WriteLine($"1. feladat: Gyógyfürdők száma Budapesten: {gyogyfurdoCountBudapest}");

        Console.Write("2. feladat: Add meg egy gyógyfürdő azonosítóját: ");
        int gyogyfurdoIdInput = int.Parse(Console.ReadLine()!);
        ApiHandler.GyogyfurdoResponse? gyogyfurdoById = await apiHandler.GyogyfurdoByid(gyogyfurdoIdInput);
        if (gyogyfurdoById == null)
        {
            Console.WriteLine("\tNincs ilyen azonosítójú gyógyfürdő.");
        }
        else
        {
            Console.WriteLine($"\tNeve: {gyogyfurdoById.nev}");
            Console.WriteLine($"\tTelepülése: {gyogyfurdoById.telepules}");
            Console.WriteLine($"\tIrányítószáma: {gyogyfurdoById.irsz}");
            Console.WriteLine($"\tMegyéje: {gyogyfurdoById.megye}");
        }

        Console.WriteLine("3. feladat:");
        Dictionary<string, int>? telepulesek = await apiHandler.TelepulesenkentiSzam();
        if (telepulesek == null)
        {
            Console.WriteLine("\tHiba az adatok lekérése közben.");
        }
        else
        {
            foreach (var telepules in telepulesek)
            {
                Console.WriteLine($"\tTelepülés: {telepules.Key}: {telepules.Value} fürdő");
            }
        }
    }
}
