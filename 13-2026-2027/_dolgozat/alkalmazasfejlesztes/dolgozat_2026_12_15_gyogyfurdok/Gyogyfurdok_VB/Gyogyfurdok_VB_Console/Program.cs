namespace Gyogyfurdok_VB_Console;

internal class Program
{
    static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        ApiHandler apiHandler = new ApiHandler("http://localhost:5135/api/");

        int gyogyfurdoCountBudapest = await apiHandler.GyogyfurdokSzama("Budapest");
        Console.WriteLine($"1. feladat: Gyógyfürdők száma Budapesten: {gyogyfurdoCountBudapest}");
    }
}
