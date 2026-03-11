using FinancialSystem.Models;

namespace FinancialSystem.Repositories;

public class DepositRepository : IRepository<Deposit>
{
    private List<Deposit> _deposits = new List<Deposit>();
    private int _nextId = 1;

    public void Add(Deposit deposit)
    {
        if (deposit.Id == 0)
        {
            deposit.Id = _nextId++;
        }
        else
        {
            if (deposit.Id >= _nextId)
            {
                _nextId = deposit.Id + 1;
            }
        }
        _deposits.Add(deposit);
    }

    public List<Deposit> GetAll()
    {
        return _deposits.ToList();
    }

    public Deposit? GetById(int id)
    {
        return _deposits.FirstOrDefault(d => d.Id == id);
    }

    public List<Deposit> GetByUserId(int userId)
    {
        return _deposits.Where(d => d.UserId == userId).ToList();
    }

    public void Update(Deposit updatedDeposit)
    {
        var existing = GetById(updatedDeposit.Id);
        if (existing != null)
        {
            existing.Balance = updatedDeposit.Balance;
            existing.IsBlocked = updatedDeposit.IsBlocked;
            existing.LastInterestDate = updatedDeposit.LastInterestDate;
        }
    }

    public void Delete(int id)
    {
        var deposit = GetById(id);
        if (deposit != null)
        {
            _deposits.Remove(deposit);
        }
    }
}
