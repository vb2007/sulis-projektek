using System.Globalization;

namespace VedettAllatok_VB_Console;

abstract class Program
{
    static async Task Main(string[] args)
    {
        ApiHandler apiHandler = new ApiHandler("http://localhost:5135/api");
        
        List<ApiHandler.AnimalResponse>? highestValuedAnimals = await apiHandler.HighestValuedAnimals();

        Console.WriteLine("1. feladat: ");
        if (highestValuedAnimals == null)
        {
            Console.Write("A keresett állatok nincsenek eltárolva.\n");
        }
        else
        {
            Console.WriteLine($"\tA legnagyobb eszmei érték: {highestValuedAnimals.Select(x => x.value)}");
            Console.WriteLine("\tÁllat(ok) ezzel az értékkel:\n");
            foreach (ApiHandler.AnimalResponse animal in highestValuedAnimals)
            {
                Console.WriteLine($"{animal.id} - {animal.name} - {animal.year} - {animal.category}");            
            }
        }
    }
}