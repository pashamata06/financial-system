namespace FinancialSystem.Models;

public class Enterprise
{
    public int Id { get; set; }
    public string Name { get; set; }

    public Enterprise(int id, string name)
    {
        Id = id;
        Name = name;
    }
}
