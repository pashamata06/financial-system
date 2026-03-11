using FinancialSystem.Models;

namespace FinancialSystem.Repositories;

public class BankRepository : IRepository<Bank>
{
    private List<Bank> _banks = new List<Bank>();
    private int _nextId = 1;

    public void Add(Bank bank)
    {
        if (bank.Id == 0)
        {
            bank.Id = _nextId++;
        }
        _banks.Add(bank);
    }

    public List<Bank> GetAll()
    {
        return _banks.ToList();
    }

    public Bank? GetById(int id)
    {
        return _banks.FirstOrDefault(b => b.Id == id);
    }

    public void Update(Bank updatedBank)
    {
        var existing = GetById(updatedBank.Id);
        if (existing != null)
        {
            existing.Name = updatedBank.Name;
        }
    }

    public void Delete(int id)
    {
        var bank = GetById(id);
        if (bank != null)
        {
            _banks.Remove(bank);
        }
    }
}
