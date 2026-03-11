namespace FinancialSystem.Models;

public class Account
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int BankId { get; set; }
    public decimal Balance { get; set; }
    public bool IsBlocked { get; set; }
    public DateTime CreatedAt { get; set; }

    public Account(int id, int userId, int bankId)
    {
        Id = id;
        UserId = userId;
        BankId = bankId;
        Balance = 0;
        IsBlocked = false;
        CreatedAt = DateTime.Now;
    }
}
