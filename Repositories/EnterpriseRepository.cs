using FinancialSystem.Models;

namespace FinancialSystem.Repositories;

public class EnterpriseRepository : IRepository<Enterprise>
{
    private List<Enterprise> _enterprises = new List<Enterprise>();
    private Dictionary<int, List<int>> _employees = new Dictionary<int, List<int>>();
    private int _nextId = 1;

    public void Add(Enterprise enterprise)
    {
        if (enterprise.Id == 0)
        {
            enterprise.Id = _nextId++;
        }
        else
        {
            if (enterprise.Id >= _nextId)
            {
                _nextId = enterprise.Id + 1;
            }
        }
        _enterprises.Add(enterprise);
        _employees[enterprise.Id] = new List<int>();
    }

    public List<Enterprise> GetAll()
    {
        return _enterprises.ToList();
    }

    public Enterprise? GetById(int id)
    {
        return _enterprises.FirstOrDefault(e => e.Id == id);
    }

    public void Update(Enterprise updatedEnterprise)
    {
        var existing = GetById(updatedEnterprise.Id);
        if (existing != null)
        {
            existing.Name = updatedEnterprise.Name;
        }
    }

    public void Delete(int id)
    {
        var enterprise = GetById(id);
        if (enterprise != null)
        {
            _enterprises.Remove(enterprise);
            _employees.Remove(id);
        }
    }

    public void AddEmployee(int enterpriseId, int userId)
    {
        if (!_employees.ContainsKey(enterpriseId))
        {
            _employees[enterpriseId] = new List<int>();
        }
        if (!_employees[enterpriseId].Contains(userId))
        {
            _employees[enterpriseId].Add(userId);
        }
    }

    public void RemoveEmployee(int enterpriseId, int userId)
    {
        if (_employees.ContainsKey(enterpriseId))
        {
            _employees[enterpriseId].Remove(userId);
        }
    }

    public List<int> GetEmployees(int enterpriseId)
    {
        return _employees.ContainsKey(enterpriseId) ? _employees[enterpriseId].ToList() : new List<int>();
    }

    public List<Enterprise> GetEnterprisesForUser(int userId)
    {
        var result = new List<Enterprise>();
        foreach (var kvp in _employees)
        {
            if (kvp.Value.Contains(userId))
            {
                var enterprise = GetById(kvp.Key);
                if (enterprise != null)
                {
                    result.Add(enterprise);
                }
            }
        }
        return result;
    }

    public bool IsEmployee(int enterpriseId, int userId)
    {
        return _employees.ContainsKey(enterpriseId) && _employees[enterpriseId].Contains(userId);
    }
}
