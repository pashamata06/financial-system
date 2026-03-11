namespace FinancialSystem.Models;

public class Log
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Action { get; set; }
    public DateTime Timestamp { get; set; }

    public Log(int id, int userId, string action, DateTime timestamp)
    {
        Id = id;
        UserId = userId;
        Action = action;
        Timestamp = timestamp;
    }
}
