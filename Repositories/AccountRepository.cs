using FinancialSystem.Models;

namespace FinancialSystem.Repositories;

public class AccountRepository : IRepository<Account>
{
    private List<Account> _accounts = new List<Account>();
    private int _nextId;

    public AccountRepository()
    {
        _nextId = 1;
    }

    public void Add(Account account)
    {
        if (account.Id == 0)
        {
            account.Id = _nextId++;
        }
        else
        {
            // Если ID задан явно, обновляем _nextId если нужно
            if (account.Id >= _nextId)
            {
                _nextId = account.Id + 1;
            }
        }
        _accounts.Add(account);
    }

    public List<Account> GetAll()
    {
        return _accounts.ToList();
    }

    public Account? GetById(int id)
    {
        return _accounts.FirstOrDefault(a => a.Id == id);
    }

    public List<Account> GetByUserId(int userId)
    {
        return _accounts.Where(a => a.UserId == userId).ToList();
    }

    public void Update(Account updatedAccount)
    {
        var existing = GetById(updatedAccount.Id);
        if (existing != null)
        {
            existing.Balance = updatedAccount.Balance;
            existing.IsBlocked = updatedAccount.IsBlocked;
        }
    }

    public void Delete(int id)
    {
        var account = GetById(id);
        if (account != null)
        {
            _accounts.Remove(account);
        }
    }
}
