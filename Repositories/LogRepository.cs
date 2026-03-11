using FinancialSystem.Models;

namespace FinancialSystem.Repositories;

public class LogRepository : IRepository<Log>
{
    private List<Log> _logs = new List<Log>();
    private int _nextId = 1;

    public void Add(Log log)
    {
        if (log.Id == 0)
        {
            log.Id = _nextId++;
        }
        else
        {
            if (log.Id >= _nextId)
            {
                _nextId = log.Id + 1;
            }
        }
        _logs.Add(log);
    }

    public List<Log> GetAll()
    {
        return _logs.ToList();
    }

    public Log? GetById(int id)
    {
        return _logs.FirstOrDefault(l => l.Id == id);
    }

    public List<Log> GetByUser(int userId)
    {
        return _logs.Where(l => l.UserId == userId).OrderByDescending(l => l.Timestamp).ToList();
    }

    public void Update(Log log)
    {
        // Логи не обновляются
    }

    public void Delete(int id)
    {
        var log = GetById(id);
        if (log != null)
        {
            _logs.Remove(log);
        }
    }
}
