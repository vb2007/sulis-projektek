namespace VedettAllatok_VB_Console;

abstract class Program
{
    static void Main(string[] args)
    {
        ApiHandler apiHandler = new ApiHandler("http://localhost:5135/api");
        
        List<ApiHandler.AnimalResponse>? highestValuedAnimals = await apiHandler.HighestValuedAnimals();
    }
}