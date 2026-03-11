using FinancialSystem.Models;
using FinancialSystem.Repositories;

namespace FinancialSystem.Services;

public class AuthService : IAuthService
{
    private readonly UserRepository _userRepository;
    private int _nextId = 5; // Продолжаем с 5, т.к. у нас уже есть 4 пользователя

    public AuthService(UserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public User? Login(string username, string password)
    {
        var users = _userRepository.GetAll();
        var user = users.FirstOrDefault(u => 
            u.Name.Equals(username, StringComparison.OrdinalIgnoreCase) && 
            u.Password == password);
        
        if (user == null)
        {
            return null;
        }

        // Проверяем, подтвержден ли клиент
        if (user.Role == Role.Client && !user.IsApproved)
        {
            return null; // Неподтвержденный клиент не может войти
        }

        return user;
    }

    public void Register(string name, string password)
    {
        var newUser = new User(_nextId++, name, password, Role.Client, false);
        _userRepository.Add(newUser);
    }
}
