namespace VedettAllatok_VB_API.Model;

public class Animal
{
    public Animal(int id, string name, string value, int year, string category)
    {
        Id = id;
        Name = name;
        Value = value;
        Year = year;
        Category = category;
    }
    
    public int Id { get; set; }
    public string Name { get; set; }
    public string Value { get; set; }
    public int Year { get; set; }
    public string Category { get; set; }
}