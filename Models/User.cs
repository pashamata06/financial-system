namespace FinancialSystem.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Password { get; set; }
    public Role Role { get; set; }
    public bool IsApproved { get; set; }

    public User(int id, string name, string password, Role role, bool isApproved = false)
    {
        Id = id;
        Name = name;
        Password = password;
        Role = role;
        IsApproved = isApproved;
    }
}
