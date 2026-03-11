using FinancialSystem.Models;

namespace FinancialSystem.Repositories;

public class TransactionRepository : IRepository<Transaction>
{
    private List<Transaction> _transactions = new List<Transaction>();
    private int _nextId = 1;

    public void Add(Transaction transaction)
    {
        if (transaction.Id == 0)
        {
            transaction.Id = _nextId++;
        }
        _transactions.Add(transaction);
    }

    public List<Transaction> GetAll()
    {
        return _transactions.ToList();
    }

    public Transaction? GetById(int id)
    {
        return _transactions.FirstOrDefault(t => t.Id == id);
    }

    public List<Transaction> GetByAccountId(int accountId)
    {
        return _transactions
            .Where(t => t.FromAccountId == accountId || t.ToAccountId == accountId)
            .OrderByDescending(t => t.Date)
            .ToList();
    }

    public List<Transaction> GetByUserId(int userId)
    {
        // TODO: нужно будет реализовать позже, когда свяжем с аккаунтами
        return new List<Transaction>();
    }

    public void Update(Transaction transaction)
    {
        // Транзакции не обновляются, только создаются
    }

    public void Delete(int id)
    {
        var transaction = GetById(id);
        if (transaction != null)
        {
            _transactions.Remove(transaction);
        }
    }
}
