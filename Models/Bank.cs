namespace FinancialSystem.Models;

public class Bank
{
    public int Id { get; set; }
    public string Name { get; set; }

    public Bank(int id, string name)
    {
        Id = id;
        Name = name;
    }
}
