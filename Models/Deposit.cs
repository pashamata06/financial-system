namespace FinancialSystem.Models;

public class Deposit
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int BankId { get; set; }
    public decimal Balance { get; set; }
    public decimal InterestRate { get; set; }
    public bool IsBlocked { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime LastInterestDate { get; set; }

    public Deposit(int id, int userId, int bankId, decimal interestRate = 5.0m)
    {
        Id = id;
        UserId = userId;
        BankId = bankId;
        Balance = 0;
        InterestRate = interestRate;
        IsBlocked = false;
        CreatedAt = DateTime.Now;
        LastInterestDate = DateTime.Now;
    }
}
