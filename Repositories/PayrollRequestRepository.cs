using FinancialSystem.Models;

namespace FinancialSystem.Repositories;

public class PayrollRequestRepository : IRepository<PayrollRequest>
{
    private List<PayrollRequest> _requests = new List<PayrollRequest>();
    private int _nextId = 1;

    public void Add(PayrollRequest request)
    {
        if (request.Id == 0)
        {
            request.Id = _nextId++;
        }
        else
        {
            if (request.Id >= _nextId)
            {
                _nextId = request.Id + 1;
            }
        }
        _requests.Add(request);
    }

    public List<PayrollRequest> GetAll()
    {
        return _requests.ToList();
    }

    public PayrollRequest? GetById(int id)
    {
        return _requests.FirstOrDefault(r => r.Id == id);
    }

    public List<PayrollRequest> GetByUser(int userId)
    {
        return _requests.Where(r => r.UserId == userId).OrderByDescending(r => r.CreatedAt).ToList();
    }

    public List<PayrollRequest> GetByEnterprise(int enterpriseId)
    {
        return _requests.Where(r => r.EnterpriseId == enterpriseId).OrderByDescending(r => r.CreatedAt).ToList();
    }

    public List<PayrollRequest> GetByStatus(string status)
    {
        return _requests.Where(r => r.Status == status).ToList();
    }

    public void Update(PayrollRequest updatedRequest)
    {
        var existing = GetById(updatedRequest.Id);
        if (existing != null)
        {
            existing.Status = updatedRequest.Status;
        }
    }

    public void Delete(int id)
    {
        var request = GetById(id);
        if (request != null)
        {
            _requests.Remove(request);
        }
    }
}
