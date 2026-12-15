using System.Globalization;

namespace VedettAllatok_VB_Console;

abstract class Program
{
    static async Task Main(string[] args)
    {
        ApiHandler apiHandler = new ApiHandler("http://localhost:5135/api/");
        
        List<ApiHandler.AnimalResponse>? highestValuedAnimals = await apiHandler.HighestValuedAnimals();

        Console.WriteLine("1. feladat: ");
        if (highestValuedAnimals == null)
        {
            Console.Write("A keresett állatok nincsenek eltárolva.\n");
        }
        else
        {
            Console.WriteLine($"\tA legnagyobb eszmei érték: {highestValuedAnimals[0].value}\n");
            Console.WriteLine("\tÁllat(ok) ezzel az értékkel:");
            foreach (ApiHandler.AnimalResponse animal in highestValuedAnimals)
            {
                Console.WriteLine($"\t{animal.id} - {animal.name} - {animal.year} - {animal.category}");            
            }
        }

        Console.WriteLine("\n2. feladat:");
        Console.Write("\tAdd meg egy állat azonosítóját: ");
        int inputId = int.Parse(Console.ReadLine()!);

        ApiHandler.AnimalResponse? animalById = await apiHandler.AnimalById(inputId);

        Console.WriteLine(animalById == null
            ? "\tNincs állat ilyen azonosítóval."
            : $"\t{animalById.id} - {animalById.name} - {animalById.year} - {animalById.category}");

        Console.WriteLine("\n3. feladat:");
        Console.Write("\tAdd meg egy állat védetté nyílvánításának évét: ");
        int inputYearId = int.Parse(Console.ReadLine()!);
        
        List<ApiHandler.AnimalResponse>? animalsByYear = await apiHandler.AnimalsProtectedInYear(inputYearId);

        if (animalsByYear == null)
        {
            Console.WriteLine("\tEgy állat sem lett védetté nyílvánítva ebben az évben.");
        }
        else
        {
            foreach (ApiHandler.AnimalResponse animal in animalsByYear)
            {
                Console.WriteLine($"\t{animal.id} - {animal.name} - {animal.category}");
            }
        }

        Console.WriteLine("\n4. feladat:");
        IEnumerable<string>? categories = await apiHandler.GetCategories();
        Console.WriteLine(categories == null
            ? "\tNem sikerült lekérni a kategóriákat"
            : $"\tAz összes kategória: {string.Join(';', categories)}");

        Console.WriteLine("\n5. feladat:");
        if (categories == null)
        {
            Console.WriteLine("\tNem sikerült lekérni a kategóriákat");
        }
        else
        {
            foreach (string category in categories)
            {
                List<ApiHandler.AnimalResponse>? animalsByCategory = await apiHandler.AnimalsByCategory(category);
                Console.WriteLine($"\t{category}: {animalsByCategory?.Count ?? 0}");
            }
        }
    }
}