using FinancialSystem.Models;

namespace FinancialSystem.Services;

public interface IAuthService
{
    User? Login(string username, string password);
    void Register(string name, string password);
}
