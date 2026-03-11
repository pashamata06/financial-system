using FinancialSystem.Models;

namespace FinancialSystem.Repositories;

public class UserRepository : IRepository<User>
{
    private List<User> _users = new List<User>();
    private int _nextId = 1;

    public void Add(User user)
    {
        // Если ID не задан, присваиваем новый
        if (user.Id == 0)
        {
            user.Id = _nextId++;
        }
        _users.Add(user);
    }

    public List<User> GetAll()
    {
        return _users.ToList(); // Возвращаем копию
    }

    public User? GetById(int id)
    {
        return _users.FirstOrDefault(u => u.Id == id);
    }

    public void Update(User updatedUser)
    {
        var existing = GetById(updatedUser.Id);
        if (existing != null)
        {
            existing.Name = updatedUser.Name;
            existing.Password = updatedUser.Password;
            existing.Role = updatedUser.Role;
            existing.IsApproved = updatedUser.IsApproved;
        }
    }

    public void Delete(int id)
    {
        var user = GetById(id);
        if (user != null)
        {
            _users.Remove(user);
        }
    }
}
