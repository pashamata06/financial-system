namespace FinancialSystem.Models;

public class Transaction
{
    public int Id { get; set; }
    public int FromAccountId { get; set; }
    public int ToAccountId { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string Description { get; set; }

    public Transaction(int id, int fromAccountId, int toAccountId, decimal amount, string description = "")
    {
        Id = id;
        FromAccountId = fromAccountId;
        ToAccountId = toAccountId;
        Amount = amount;
        Date = DateTime.Now;
        Description = description;
    }
}
