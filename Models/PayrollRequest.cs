namespace FinancialSystem.Models;

public class PayrollRequest
{
    public int Id { get; set; }
    public int EnterpriseId { get; set; }
    public int UserId { get; set; }
    public string Status { get; set; } // Ожидание, Одобрено, Выплачено
    public DateTime CreatedAt { get; set; }

    public PayrollRequest(int id, int enterpriseId, int userId, string status)
    {
        Id = id;
        EnterpriseId = enterpriseId;
        UserId = userId;
        Status = status;
        CreatedAt = DateTime.Now;
    }
}
