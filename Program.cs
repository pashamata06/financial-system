using FinancialSystem.Models;
using FinancialSystem.Repositories;
using FinancialSystem.Services;
using System.Text;

namespace FinancialSystem;

class Program
{
    private static BankRepository _bankRepository = null!;
    private static UserRepository _userRepository = null!;
    private static AccountRepository _accountRepository = null!;
    private static DepositRepository _depositRepository = null!;
    private static EnterpriseRepository _enterpriseRepository = null!;
    private static PayrollRequestRepository _payrollRequestRepository = null!;
    private static TransactionRepository _transactionRepository = null!;
    private static LogRepository _logRepository = null!;
    private static User? _currentUser = null!;

    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        
        // Инициализация репозиториев
        _userRepository = new UserRepository();
        _bankRepository = new BankRepository();
        _accountRepository = new AccountRepository();
        _depositRepository = new DepositRepository();
        _enterpriseRepository = new EnterpriseRepository();
        _payrollRequestRepository = new PayrollRequestRepository();
        _transactionRepository = new TransactionRepository();
        _logRepository = new LogRepository();
        
        // Инициализация сервисов
        var authService = new AuthService(_userRepository);
        
        // Заполняем тестовыми данными
        SeedData();
        
        while (true)
        {
            Console.WriteLine("\n=== Финансовая система ===");
            Console.WriteLine("1. Вход");
            Console.WriteLine("2. Регистрация");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");
            
            var choice = Console.ReadLine();
            
            switch (choice)
            {
                case "1":
                    Login(authService);
                    break;
                case "2":
                    Register(authService);
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неверный выбор. Введите 1, 2 или 0.");
                    break;
            }
        }
    }
    
    static void SeedData()
    {
        // Добавляем банки
        _bankRepository.Add(new Bank(1, "Сбербанк"));
        _bankRepository.Add(new Bank(2, "Т-Банк"));
        _bankRepository.Add(new Bank(3, "Альфа-Банк"));
        
        // Добавляем пользователей
        _userRepository.Add(new User(1, "Admin", "admin123", Role.Admin, true));
        _userRepository.Add(new User(2, "Manager", "manager123", Role.Manager, true));
        _userRepository.Add(new User(3, "Иван Иванов", "client123", Role.Client, true));
        _userRepository.Add(new User(4, "Петр Петров", "client456", Role.Client, false));
        _userRepository.Add(new User(5, "Сергей Сергеев", "client789", Role.Client, true));
        
        // Добавляем счета
        var acc1 = new Account(1, 3, 1); acc1.Balance = 5000; _accountRepository.Add(acc1);
        var acc2 = new Account(2, 3, 2); acc2.Balance = 3000; _accountRepository.Add(acc2);
        var acc3 = new Account(3, 5, 1); acc3.Balance = 10000; _accountRepository.Add(acc3);
        var acc4 = new Account(4, 5, 3); acc4.Balance = 7500; _accountRepository.Add(acc4);
        
        // Добавляем вклады
        var dep1 = new Deposit(1, 3, 1, 6.5m); dep1.Balance = 10000; _depositRepository.Add(dep1);
        var dep2 = new Deposit(2, 5, 2, 5.0m); dep2.Balance = 5000; _depositRepository.Add(dep2);
        
        // Добавляем предприятия
        _enterpriseRepository.Add(new Enterprise(1, "ООО Ромашка"));
        _enterpriseRepository.Add(new Enterprise(2, "ЗАО Прогресс"));
        _enterpriseRepository.Add(new Enterprise(3, "ИП Технология"));
        
        // Добавляем сотрудников предприятий
        _enterpriseRepository.AddEmployee(1, 3); // Иван работает в Ромашке
        _enterpriseRepository.AddEmployee(2, 5); // Сергей работает в Прогрессе
        
        // Добавляем заявки на зарплату
        _payrollRequestRepository.Add(new PayrollRequest(1, 1, 3, "Одобрено"));
        _payrollRequestRepository.Add(new PayrollRequest(2, 2, 5, "Ожидание"));
        
        // Добавляем логи
        _logRepository.Add(new Log(1, 1, "Вход в систему", DateTime.Now.AddHours(-2)));
        _logRepository.Add(new Log(2, 2, "Подтверждение регистрации", DateTime.Now.AddHours(-1)));
        _logRepository.Add(new Log(3, 3, "Перевод 500 ₽", DateTime.Now.AddMinutes(-30)));
    }
    
    static void Login(IAuthService authService)
    {
        Console.Write("Имя пользователя: ");
        var username = Console.ReadLine();
        if (string.IsNullOrEmpty(username))
        {
            Console.WriteLine("Имя пользователя не может быть пустым");
            return;
        }
        
        Console.Write("Пароль: ");
        var password = Console.ReadLine();
        if (string.IsNullOrEmpty(password))
        {
            Console.WriteLine("Пароль не может быть пустым");
            return;
        }
        
        _currentUser = authService.Login(username, password);
        
        if (_currentUser == null)
        {
            Console.WriteLine("Неверные данные или пользователь не подтвержден");
            return;
        }
        
        _logRepository.Add(new Log(0, _currentUser.Id, $"Вход в систему", DateTime.Now));
        
        Console.WriteLine($"\nДобро пожаловать, {_currentUser.Name}!");
        Console.WriteLine($"Ваша роль: {_currentUser.Role}");
        Console.WriteLine("Нажмите Enter для продолжения...");
        Console.ReadLine();
        
        ShowRoleMenu();
    }
    
    static void Register(IAuthService authService)
    {
        Console.Write("Имя пользователя: ");
        var username = Console.ReadLine();
        if (string.IsNullOrEmpty(username))
        {
            Console.WriteLine("Имя пользователя не может быть пустым");
            return;
        }
        
        if (username.Length < 3)
        {
            Console.WriteLine("Имя должно быть не менее 3 символов");
            return;
        }
        
        Console.Write("Пароль: ");
        var password = Console.ReadLine();
        if (string.IsNullOrEmpty(password))
        {
            Console.WriteLine("Пароль не может быть пустым");
            return;
        }
        
        if (password.Length < 4)
        {
            Console.WriteLine("Пароль должен быть не менее 4 символов");
            return;
        }
        
        authService.Register(username, password);
        _logRepository.Add(new Log(0, 0, $"Регистрация нового пользователя {username}", DateTime.Now));
        Console.WriteLine("Регистрация успешна! Ожидайте подтверждения менеджера.");
    }
    
    static void ShowRoleMenu()
    {
        while (_currentUser != null)
        {
            switch (_currentUser.Role)
            {
                case Role.Admin:
                    ShowAdminMenu();
                    break;
                case Role.Manager:
                    ShowManagerMenu();
                    break;
                case Role.Client:
                    ShowClientMenu();
                    break;
            }
        }
    }
    
    // ========== МЕНЮ АДМИНИСТРАТОРА ==========
    
    static void ShowAdminMenu()
    {
        Console.WriteLine("\n=== Меню администратора ===");
        Console.WriteLine("1. Просмотр всех логов");
        Console.WriteLine("2. Отмена последнего действия");
        Console.WriteLine("3. Просмотр всех пользователей");
        Console.WriteLine("4. Блокировка/разблокировка пользователя");
        Console.WriteLine("5. Просмотр статистики");
        Console.WriteLine("0. Выйти из аккаунта");
        Console.Write("Выберите действие: ");
        
        var choice = Console.ReadLine();
        
        switch (choice)
        {
            case "1":
                ShowAllLogs();
                break;
            case "2":
                UndoLastAction();
                break;
            case "3":
                ShowAllUsers();
                break;
            case "4":
                ToggleUserBlock();
                break;
            case "5":
                ShowStatistics();
                break;
            case "0":
                _logRepository.Add(new Log(0, _currentUser!.Id, $"Выход из системы", DateTime.Now));
                _currentUser = null;
                break;
            default:
                Console.WriteLine("Неверный выбор");
                break;
        }
    }
    
    static void ShowAllLogs()
    {
        Console.WriteLine("\n=== Все логи действий ===");
        var logs = _logRepository.GetAll().OrderByDescending(l => l.Timestamp);
        
        foreach (var log in logs)
        {
            string userName = _userRepository.GetById(log.UserId)?.Name ?? "Система";
            Console.WriteLine($"[{log.Timestamp:dd.MM.yyyy HH:mm:ss}] {userName}: {log.Action}");
        }
        
        Console.WriteLine("\nНажмите Enter для продолжения...");
        Console.ReadLine();
    }
    
    static void UndoLastAction()
    {
        Console.WriteLine("\n=== Отмена последнего действия ===");
        
        var lastLog = _logRepository.GetAll().OrderByDescending(l => l.Timestamp).FirstOrDefault();
        if (lastLog == null)
        {
            Console.WriteLine("Нет действий для отмены");
            Console.ReadLine();
            return;
        }
        
        Console.WriteLine($"Последнее действие: {lastLog.Action}");
        Console.Write("Отменить это действие? (да/нет): ");
        
        var confirm = Console.ReadLine();
        if (confirm?.ToLower() == "да")
        {
            _logRepository.Add(new Log(0, _currentUser!.Id, $"Отмена действия: {lastLog.Action}", DateTime.Now));
            Console.WriteLine("Действие отменено (эмуляция)");
        }
        
        Console.ReadLine();
    }
    
    static void ShowAllUsers()
    {
        Console.WriteLine("\n=== Все пользователи ===");
        var users = _userRepository.GetAll();
        
        foreach (var user in users)
        {
            string status = user.IsApproved ? "Активен" : "Ожидает подтверждения";
            Console.WriteLine($"ID: {user.Id} | {user.Name} | {user.Role} | {status}");
        }
        
        Console.WriteLine("\nНажмите Enter для продолжения...");
        Console.ReadLine();
    }
    
    static void ToggleUserBlock()
    {
        Console.Write("Введите ID пользователя: ");
        if (!int.TryParse(Console.ReadLine(), out int userId))
        {
            Console.WriteLine("Неверный ID");
            return;
        }
        
        var user = _userRepository.GetById(userId);
        if (user == null)
        {
            Console.WriteLine("Пользователь не найден");
            return;
        }
        
        user.IsApproved = !user.IsApproved;
        _userRepository.Update(user);
        
        string action = user.IsApproved ? "разблокирован" : "заблокирован";
        _logRepository.Add(new Log(0, _currentUser!.Id, $"Пользователь {user.Name} {action}", DateTime.Now));
        
        Console.WriteLine($"Пользователь {user.Name} {action}");
        Console.ReadLine();
    }
    
    static void ShowStatistics()
    {
        Console.WriteLine("\n=== Статистика системы ===");
        Console.WriteLine($"Пользователей: {_userRepository.GetAll().Count}");
        Console.WriteLine($"Банков: {_bankRepository.GetAll().Count}");
        Console.WriteLine($"Счетов: {_accountRepository.GetAll().Count}");
        Console.WriteLine($"Вкладов: {_depositRepository.GetAll().Count}");
        Console.WriteLine($"Предприятий: {_enterpriseRepository.GetAll().Count}");
        Console.WriteLine($"Транзакций: {_transactionRepository.GetAll().Count}");
        Console.WriteLine($"Логов: {_logRepository.GetAll().Count}");
        
        Console.ReadLine();
    }
    
    // ========== МЕНЮ МЕНЕДЖЕРА ==========
    
    static void ShowManagerMenu()
    {
        Console.WriteLine("\n=== Меню менеджера ===");
        Console.WriteLine("1. Подтверждение регистрации клиентов");
        Console.WriteLine("2. Просмотр всех предприятий с сотрудниками");
        Console.WriteLine("3. Добавить клиента в предприятие");
        Console.WriteLine("4. Удалить клиента из предприятия");
        Console.WriteLine("5. Подтверждение заявок на зарплату");
        Console.WriteLine("6. Блокировка/разблокировка счетов");
        Console.WriteLine("7. Блокировка/разблокировка вкладов");
        Console.WriteLine("8. Просмотр истории счетов клиента");
        Console.WriteLine("9. Просмотр истории вкладов клиента");
        Console.WriteLine("0. Выйти из аккаунта");
        Console.Write("Выберите действие: ");
        
        var choice = Console.ReadLine();
        
        switch (choice)
        {
            case "1":
                ApproveClients();
                break;
            case "2":
                ShowAllEnterprises();
                break;
            case "3":
                AddEmployeeToEnterprise();
                break;
            case "4":
                RemoveEmployeeFromEnterprise();
                break;
            case "5":
                ApprovePayrollRequests();
                break;
            case "6":
                ToggleAccountBlock();
                break;
            case "7":
                ToggleDepositBlock();
                break;
            case "8":
                ViewAccountHistory();
                break;
            case "9":
                ViewDepositHistory();
                break;
            case "0":
                _logRepository.Add(new Log(0, _currentUser!.Id, $"Выход из системы", DateTime.Now));
                _currentUser = null;
                break;
            default:
                Console.WriteLine("Неверный выбор");
                break;
        }
    }
    
    static void ApproveClients()
    {
        Console.WriteLine("\n=== Подтверждение регистрации клиентов ===");
        var unapproved = _userRepository.GetAll()
            .Where(u => u.Role == Role.Client && !u.IsApproved).ToList();
        
        if (unapproved.Count == 0)
        {
            Console.WriteLine("Нет клиентов, ожидающих подтверждения");
            Console.ReadLine();
            return;
        }
        
        foreach (var c in unapproved)
        {
            Console.WriteLine($"ID: {c.Id} | {c.Name}");
        }
        
        Console.Write("Введите ID клиента для подтверждения: ");
        if (!int.TryParse(Console.ReadLine(), out int clientId))
        {
            Console.WriteLine("Неверный ID");
            return;
        }
        
        var selectedClient = _userRepository.GetById(clientId);
        if (selectedClient == null || selectedClient.Role != Role.Client)
        {
            Console.WriteLine("Клиент не найден");
            return;
        }
        
        selectedClient.IsApproved = true;
        _userRepository.Update(selectedClient);
        
        _logRepository.Add(new Log(0, _currentUser!.Id, $"Подтверждена регистрация клиента {selectedClient.Name}", DateTime.Now));
        
        Console.WriteLine($"Клиент {selectedClient.Name} подтвержден");
        Console.ReadLine();
    }
    
    static void ShowAllEnterprises()
    {
        Console.WriteLine("\n=== Предприятия и сотрудники ===");
        var enterprises = _enterpriseRepository.GetAll();
        
        foreach (var enterprise in enterprises)
        {
            Console.WriteLine($"\n{enterprise.Name} (ID: {enterprise.Id}):");
            var employees = _enterpriseRepository.GetEmployees(enterprise.Id);
            
            if (employees.Count == 0)
            {
                Console.WriteLine("  Нет сотрудников");
            }
            else
            {
                foreach (var empId in employees)
                {
                    var user = _userRepository.GetById(empId);
                    if (user != null)
                    {
                        Console.WriteLine($"  - {user.Name} (ID: {user.Id})");
                    }
                }
            }
        }
        
        Console.WriteLine("\nНажмите Enter для продолжения...");
        Console.ReadLine();
    }
    
    static void AddEmployeeToEnterprise()
    {
        Console.WriteLine("\n=== Добавление клиента в предприятие ===");
        
        Console.Write("Введите ID клиента: ");
        if (!int.TryParse(Console.ReadLine(), out int userId))
        {
            Console.WriteLine("Неверный ID");
            return;
        }
        
        var user = _userRepository.GetById(userId);
        if (user == null || user.Role != Role.Client)
        {
            Console.WriteLine("Клиент не найден");
            return;
        }
        
        Console.Write("Введите ID предприятия: ");
        if (!int.TryParse(Console.ReadLine(), out int enterpriseId))
        {
            Console.WriteLine("Неверный ID");
            return;
        }
        
        var enterprise = _enterpriseRepository.GetById(enterpriseId);
        if (enterprise == null)
        {
            Console.WriteLine("Предприятие не найдено");
            return;
        }
        
        if (_enterpriseRepository.IsEmployee(enterpriseId, userId))
        {
            Console.WriteLine("Клиент уже является сотрудником этого предприятия");
            Console.ReadLine();
            return;
        }
        
        _enterpriseRepository.AddEmployee(enterpriseId, userId);
        _logRepository.Add(new Log(0, _currentUser!.Id, $"Добавлен {user.Name} в {enterprise.Name}", DateTime.Now));
        
        Console.WriteLine($"Клиент {user.Name} добавлен в {enterprise.Name}");
        Console.ReadLine();
    }
    
    static void RemoveEmployeeFromEnterprise()
    {
        Console.WriteLine("\n=== Удаление клиента из предприятия ===");
        
        Console.Write("Введите ID клиента: ");
        if (!int.TryParse(Console.ReadLine(), out int userId))
        {
            Console.WriteLine("Неверный ID");
            return;
        }
        
        var user = _userRepository.GetById(userId);
        if (user == null)
        {
            Console.WriteLine("Клиент не найден");
            return;
        }
        
        Console.Write("Введите ID предприятия: ");
        if (!int.TryParse(Console.ReadLine(), out int enterpriseId))
        {
            Console.WriteLine("Неверный ID");
            return;
        }
        
        var enterprise = _enterpriseRepository.GetById(enterpriseId);
        if (enterprise == null)
        {
            Console.WriteLine("Предприятие не найдено");
            return;
        }
        
        if (!_enterpriseRepository.IsEmployee(enterpriseId, userId))
        {
            Console.WriteLine("Клиент не является сотрудником этого предприятия");
            Console.ReadLine();
            return;
        }
        
        _enterpriseRepository.RemoveEmployee(enterpriseId, userId);
        _logRepository.Add(new Log(0, _currentUser!.Id, $"Удален {user.Name} из {enterprise.Name}", DateTime.Now));
        
        Console.WriteLine($"Клиент {user.Name} удален из {enterprise.Name}");
        Console.ReadLine();
    }
    
    static void ApprovePayrollRequests()
    {
        Console.WriteLine("\n=== Подтверждение заявок на зарплату ===");
        var requests = _payrollRequestRepository.GetByStatus("Ожидание");
        
        if (requests.Count == 0)
        {
            Console.WriteLine("Нет заявок, ожидающих подтверждения");
            Console.ReadLine();
            return;
        }
        
        foreach (var req in requests)
        {
            var user = _userRepository.GetById(req.UserId);
            var enterprise = _enterpriseRepository.GetById(req.EnterpriseId);
            Console.WriteLine($"Заявка #{req.Id} | {user?.Name} -> {enterprise?.Name} | {req.CreatedAt:dd.MM.yyyy}");
        }
        
        Console.Write("Введите ID заявки для подтверждения: ");
        if (!int.TryParse(Console.ReadLine(), out int requestId))
        {
            Console.WriteLine("Неверный ID");
            return;
        }
        
        var request = _payrollRequestRepository.GetById(requestId);
        if (request == null)
        {
            Console.WriteLine("Заявка не найдена");
            return;
        }
        
        request.Status = "Одобрено";
        _payrollRequestRepository.Update(request);
        
        _logRepository.Add(new Log(0, _currentUser!.Id, $"Подтверждена заявка #{requestId}", DateTime.Now));
        
        Console.WriteLine("Заявка одобрена");
        Console.ReadLine();
    }
    
    static void ToggleAccountBlock()
    {
        Console.WriteLine("\n=== Блокировка/разблокировка счетов ===");
        
        Console.Write("Введите ID клиента: ");
        if (!int.TryParse(Console.ReadLine(), out int userId))
        {
            Console.WriteLine("Неверный ID");
            return;
        }
        
        var accounts = _accountRepository.GetByUserId(userId);
        if (accounts.Count == 0)
        {
            Console.WriteLine("У клиента нет счетов");
            Console.ReadLine();
            return;
        }
        
        foreach (var acc in accounts)
        {
            var bank = _bankRepository.GetById(acc.BankId);
            string status = acc.IsBlocked ? "ЗАБЛОКИРОВАН" : "Активен";
            Console.WriteLine($"Счет #{acc.Id} | {bank?.Name} | {acc.Balance} ₽ | {status}");
        }
        
        Console.Write("Введите ID счета: ");
        if (!int.TryParse(Console.ReadLine(), out int accountId))
        {
            Console.WriteLine("Неверный ID");
            return;
        }
        
        var account = _accountRepository.GetById(accountId);
        if (account == null)
        {
            Console.WriteLine("Счет не найден");
            return;
        }
        
        account.IsBlocked = !account.IsBlocked;
        _accountRepository.Update(account);
        
        string action = account.IsBlocked ? "заблокирован" : "разблокирован";
        _logRepository.Add(new Log(0, _currentUser!.Id, $"Счет #{accountId} {action}", DateTime.Now));
        
        Console.WriteLine($"Счет #{accountId} {action}");
        Console.ReadLine();
    }
    
    static void ToggleDepositBlock()
    {
        Console.WriteLine("\n=== Блокировка/разблокировка вкладов ===");
        
        Console.Write("Введите ID клиента: ");
        if (!int.TryParse(Console.ReadLine(), out int userId))
        {
            Console.WriteLine("Неверный ID");
            return;
        }
        
        var deposits = _depositRepository.GetByUserId(userId);
        if (deposits.Count == 0)
        {
            Console.WriteLine("У клиента нет вкладов");
            Console.ReadLine();
            return;
        }
        
        foreach (var dep in deposits)
        {
            var bank = _bankRepository.GetById(dep.BankId);
            string status = dep.IsBlocked ? "ЗАБЛОКИРОВАН" : "Активен";
            Console.WriteLine($"Вклад #{dep.Id} | {bank?.Name} | {dep.Balance} ₽ | {status}");
        }
        
        Console.Write("Введите ID вклада: ");
        if (!int.TryParse(Console.ReadLine(), out int depositId))
        {
            Console.WriteLine("Неверный ID");
            return;
        }
        
        var deposit = _depositRepository.GetById(depositId);
        if (deposit == null)
        {
            Console.WriteLine("Вклад не найден");
            return;
        }
        
        deposit.IsBlocked = !deposit.IsBlocked;
        _depositRepository.Update(deposit);
        
        string action = deposit.IsBlocked ? "заблокирован" : "разблокирован";
        _logRepository.Add(new Log(0, _currentUser!.Id, $"Вклад #{depositId} {action}", DateTime.Now));
        
        Console.WriteLine($"Вклад #{depositId} {action}");
        Console.ReadLine();
    }
    
    static void ViewAccountHistory()
    {
        Console.WriteLine("\n=== История счетов клиента ===");
        
        Console.Write("Введите ID клиента: ");
        if (!int.TryParse(Console.ReadLine(), out int userId))
        {
            Console.WriteLine("Неверный ID");
            return;
        }
        
        var user = _userRepository.GetById(userId);
        if (user == null)
        {
            Console.WriteLine("Клиент не найден");
            return;
        }
        
        var accounts = _accountRepository.GetByUserId(userId);
        if (accounts.Count == 0)
        {
            Console.WriteLine("У клиента нет счетов");
            Console.ReadLine();
            return;
        }
        
        foreach (var acc in accounts)
        {
            var bank = _bankRepository.GetById(acc.BankId);
            Console.WriteLine($"\nСчет #{acc.Id} в {bank?.Name}:");
            
            var transactions = _transactionRepository.GetAll()
                .Where(t => t.FromAccountId == acc.Id || t.ToAccountId == acc.Id)
                .OrderByDescending(t => t.Date)
                .Take(5);
            
            foreach (var t in transactions)
            {
                string direction = t.FromAccountId == acc.Id ? "->" : "<-";
                string other = t.FromAccountId == acc.Id ? $"на {t.ToAccountId}" : $"с {t.FromAccountId}";
                Console.WriteLine($"  {t.Date:dd.MM.yyyy HH:mm} | {direction} {t.Amount} ₽ {other}");
            }
        }
        
        Console.ReadLine();
    }
    
    static void ViewDepositHistory()
    {
        Console.WriteLine("\n=== История вкладов клиента ===");
        
        Console.Write("Введите ID клиента: ");
        if (!int.TryParse(Console.ReadLine(), out int userId))
        {
            Console.WriteLine("Неверный ID");
            return;
        }
        
        var user = _userRepository.GetById(userId);
        if (user == null)
        {
            Console.WriteLine("Клиент не найден");
            return;
        }
        
        var deposits = _depositRepository.GetByUserId(userId);
        if (deposits.Count == 0)
        {
            Console.WriteLine("У клиента нет вкладов");
            Console.ReadLine();
            return;
        }
        
        foreach (var dep in deposits)
        {
            var bank = _bankRepository.GetById(dep.BankId);
            Console.WriteLine($"\nВклад #{dep.Id} в {bank?.Name}:");
            
            var transactions = _transactionRepository.GetAll()
                .Where(t => t.ToAccountId == dep.Id || t.FromAccountId == dep.Id)
                .OrderByDescending(t => t.Date)
                .Take(5);
            
            foreach (var t in transactions)
            {
                string desc = t.Description;
                string sign = t.FromAccountId == 0 ? "+" : t.FromAccountId == dep.Id ? "-" : "+";
                Console.WriteLine($"  {t.Date:dd.MM.yyyy HH:mm} | {sign} {t.Amount} ₽ | {desc}");
            }
        }
        
        Console.ReadLine();
    }
    
    // ========== МЕНЮ КЛИЕНТА ==========
    
    static void ShowClientMenu()
    {
        Console.WriteLine("\n=== Меню клиента ===");
        Console.WriteLine("1. Просмотр всех банков");
        Console.WriteLine("2. Мои счета");
        Console.WriteLine("3. Мои вклады");
        Console.WriteLine("4. Мои предприятия");
        Console.WriteLine("5. Открыть счет");
        Console.WriteLine("6. Открыть вклад");
        Console.WriteLine("7. Закрыть счет");
        Console.WriteLine("8. Закрыть вклад");
        Console.WriteLine("9. Перевод средств");
        Console.WriteLine("10. Пополнить вклад");
        Console.WriteLine("11. Начислить проценты");
        Console.WriteLine("12. История операций");
        Console.WriteLine("13. Подать заявку на зарплату");
        Console.WriteLine("14. Получить зарплату");
        Console.WriteLine("0. Выйти из аккаунта");
        Console.Write("Выберите действие: ");
        
        var choice = Console.ReadLine();
        
        switch (choice)
        {
            case "1": ShowAllBanks(); break;
            case "2": ShowMyAccounts(); break;
            case "3": ShowMyDeposits(); break;
            case "4": ShowMyEnterprises(); break;
            case "5": OpenAccount(); break;
            case "6": OpenDeposit(); break;
            case "7": CloseAccount(); break;
            case "8": CloseDeposit(); break;
            case "9": TransferMoney(); break;
            case "10": AddToDeposit(); break;
            case "11": AccrueInterest(); break;
            case "12": ShowTransactionHistory(); break;
            case "13": SubmitPayrollRequest(); break;
            case "14": ReceiveSalary(); break;
            case "0":
                _logRepository.Add(new Log(0, _currentUser!.Id, $"Выход из системы", DateTime.Now));
                _currentUser = null;
                break;
            default:
                Console.WriteLine("Неверный выбор");
                break;
        }
    }
    
    static void ShowAllBanks()
    {
        Console.WriteLine("\n=== Список всех банков ===");
        var banks = _bankRepository.GetAll();
        
        foreach (var bank in banks)
        {
            Console.WriteLine($"  {bank.Id}. {bank.Name}");
        }
        
        Console.WriteLine("\nНажмите Enter для продолжения...");
        Console.ReadLine();
    }
    
    static void ShowMyAccounts()
    {
        Console.WriteLine("\n=== Мои счета ===");
        var accounts = _accountRepository.GetByUserId(_currentUser!.Id);
        
        if (accounts.Count == 0)
        {
            Console.WriteLine("  У вас нет открытых счетов");
        }
        else
        {
            foreach (var account in accounts)
            {
                var bank = _bankRepository.GetById(account.BankId);
                string bankName = bank?.Name ?? "Неизвестный банк";
                string status = account.IsBlocked ? "ЗАБЛОКИРОВАН" : "Активен";
                
                Console.WriteLine($"  Счет #{account.Id} в {bankName}");
                Console.WriteLine($"    Баланс: {account.Balance} ₽");
                Console.WriteLine($"    Статус: {status}");
                Console.WriteLine($"    Открыт: {account.CreatedAt:dd.MM.yyyy}");
                Console.WriteLine();
            }
        }
        
        Console.WriteLine("Нажмите Enter для продолжения...");
        Console.ReadLine();
    }
    
    static void ShowMyDeposits()
    {
        Console.WriteLine("\n=== Мои вклады ===");
        var deposits = _depositRepository.GetByUserId(_currentUser!.Id);
        
        if (deposits.Count == 0)
        {
            Console.WriteLine("  У вас нет открытых вкладов");
        }
        else
        {
            foreach (var deposit in deposits)
            {
                var bank = _bankRepository.GetById(deposit.BankId);
                string bankName = bank?.Name ?? "Неизвестный банк";
                string status = deposit.IsBlocked ? "ЗАБЛОКИРОВАН" : "Активен";
                
                Console.WriteLine($"  Вклад #{deposit.Id} в {bankName}");
                Console.WriteLine($"    Баланс: {deposit.Balance} ₽");
                Console.WriteLine($"    Ставка: {deposit.InterestRate}%");
                Console.WriteLine($"    Статус: {status}");
                Console.WriteLine($"    Открыт: {deposit.CreatedAt:dd.MM.yyyy}");
                Console.WriteLine($"    Проценты начислены: {deposit.LastInterestDate:dd.MM.yyyy}");
                Console.WriteLine();
            }
        }
        
        Console.WriteLine("Нажмите Enter для продолжения...");
        Console.ReadLine();
    }
    
    static void ShowMyEnterprises()
    {
        Console.WriteLine("\n=== Мои предприятия ===");
        var enterprises = _enterpriseRepository.GetEnterprisesForUser(_currentUser!.Id);
        
        if (enterprises.Count == 0)
        {
            Console.WriteLine("  Вы не привязаны ни к одному предприятию");
        }
        else
        {
            foreach (var enterprise in enterprises)
            {
                Console.WriteLine($"  {enterprise.Id}. {enterprise.Name}");
                
                var requests = _payrollRequestRepository.GetByUser(_currentUser!.Id)
                    .Where(r => r.EnterpriseId == enterprise.Id).ToList();
                
                foreach (var req in requests)
                {
                    Console.WriteLine($"     Заявка #{req.Id}: {req.Status} от {req.CreatedAt:dd.MM.yyyy}");
                }
            }
        }
        
        Console.WriteLine("\nНажмите Enter для продолжения...");
        Console.ReadLine();
    }
    
    static void OpenAccount()
    {
        Console.WriteLine("\n=== Открытие нового счета ===");
        
        var banks = _bankRepository.GetAll();
        foreach (var bank in banks)
        {
            Console.WriteLine($"  {bank.Id}. {bank.Name}");
        }
        
        Console.Write("Выберите банк (введите ID): ");
        if (!int.TryParse(Console.ReadLine(), out int bankId))
        {
            Console.WriteLine("Неверный ID банка");
            return;
        }
        
        var selectedBank = _bankRepository.GetById(bankId);
        if (selectedBank == null)
        {
            Console.WriteLine("Банк не найден");
            return;
        }
        
        var newAccount = new Account(0, _currentUser!.Id, bankId);
        _accountRepository.Add(newAccount);
        
        _logRepository.Add(new Log(0, _currentUser!.Id, $"Открыт счет в {selectedBank.Name}", DateTime.Now));
        
        Console.WriteLine($"Счет успешно открыт в банке {selectedBank.Name}!");
        Console.WriteLine($"Номер счета: {newAccount.Id}");
        
        Console.WriteLine("\nНажмите Enter для продолжения...");
        Console.ReadLine();
    }
    
    static void OpenDeposit()
    {
        Console.WriteLine("\n=== Открытие нового вклада ===");
        
        var banks = _bankRepository.GetAll();
        foreach (var bank in banks)
        {
            Console.WriteLine($"  {bank.Id}. {bank.Name}");
        }
        
        Console.Write("Выберите банк (введите ID): ");
        if (!int.TryParse(Console.ReadLine(), out int bankId))
        {
            Console.WriteLine("Неверный ID банка");
            return;
        }
        
        var selectedBank = _bankRepository.GetById(bankId);
        if (selectedBank == null)
        {
            Console.WriteLine("Банк не найден");
            return;
        }
        
        Console.Write("Введите процентную ставку (по умолчанию 5%): ");
        string? rateInput = Console.ReadLine();
        
        decimal rate;
        if (string.IsNullOrEmpty(rateInput))
        {
            rate = 5.0m;
        }
        else if (!decimal.TryParse(rateInput, out rate))
        {
            Console.WriteLine("Неверная ставка, будет использовано значение 5%");
            rate = 5.0m;
        }
        
        var newDeposit = new Deposit(0, _currentUser!.Id, bankId, rate);
        _depositRepository.Add(newDeposit);
        
        _logRepository.Add(new Log(0, _currentUser!.Id, $"Открыт вклад в {selectedBank.Name} под {rate}%", DateTime.Now));
        
        Console.WriteLine($"Вклад успешно открыт в банке {selectedBank.Name}!");
        Console.WriteLine($"Номер вклада: {newDeposit.Id}, Ставка: {rate}%");
        
        Console.WriteLine("\nНажмите Enter для продолжения...");
        Console.ReadLine();
    }
    
    static void CloseAccount()
    {
        Console.WriteLine("\n=== Закрытие счета ===");
        
        var accounts = _accountRepository.GetByUserId(_currentUser!.Id)
            .Where(a => a.Balance == 0).ToList();
        
        if (accounts.Count == 0)
        {
            Console.WriteLine("Нет счетов с нулевым балансом для закрытия");
            Console.ReadLine();
            return;
        }
        
        Console.WriteLine("Счета доступные для закрытия:");
        foreach (var acc in accounts)
        {
            var bank = _bankRepository.GetById(acc.BankId);
            Console.WriteLine($"  Счет #{acc.Id} в {bank?.Name} - баланс: {acc.Balance} ₽");
        }
        
        Console.Write("\nВведите ID счета для закрытия: ");
        if (!int.TryParse(Console.ReadLine(), out int accountId))
        {
            Console.WriteLine("Неверный ID");
            return;
        }
        
        var account = accounts.FirstOrDefault(a => a.Id == accountId);
        if (account == null)
        {
            Console.WriteLine("Счет не найден или на нем есть средства");
            return;
        }
        
        _accountRepository.Delete(accountId);
        _logRepository.Add(new Log(0, _currentUser!.Id, $"Закрыт счет #{accountId}", DateTime.Now));
        
        Console.WriteLine($"Счет #{accountId} успешно закрыт");
        
        Console.WriteLine("\nНажмите Enter для продолжения...");
        Console.ReadLine();
    }
    
    static void CloseDeposit()
    {
        Console.WriteLine("\n=== Закрытие вклада ===");
        
        var deposits = _depositRepository.GetByUserId(_currentUser!.Id)
            .Where(d => d.Balance == 0).ToList();
        
        if (deposits.Count == 0)
        {
            Console.WriteLine("Нет вкладов с нулевым балансом для закрытия");
            Console.ReadLine();
            return;
        }
        
        Console.WriteLine("Вклады доступные для закрытия:");
        foreach (var dep in deposits)
        {
            var bank = _bankRepository.GetById(dep.BankId);
            Console.WriteLine($"  Вклад #{dep.Id} в {bank?.Name} - баланс: {dep.Balance} ₽");
        }
        
        Console.Write("\nВведите ID вклада для закрытия: ");
        if (!int.TryParse(Console.ReadLine(), out int depositId))
        {
            Console.WriteLine("Неверный ID");
            return;
        }
        
        var deposit = deposits.FirstOrDefault(d => d.Id == depositId);
        if (deposit == null)
        {
            Console.WriteLine("Вклад не найден или на нем есть средства");
            return;
        }
        
        _depositRepository.Delete(depositId);
        _logRepository.Add(new Log(0, _currentUser!.Id, $"Закрыт вклад #{depositId}", DateTime.Now));
        
        Console.WriteLine($"Вклад #{depositId} успешно закрыт");
        
        Console.WriteLine("\nНажмите Enter для продолжения...");
        Console.ReadLine();
    }
    
    static void TransferMoney()
    {
        Console.WriteLine("\n=== Перевод средств ===");
        Console.WriteLine("1. Со счета на счет");
        Console.WriteLine("2. Со счета на вклад");
        Console.WriteLine("3. С вклада на счет");
        Console.Write("Выберите тип перевода: ");
        
        var type = Console.ReadLine();
        
        switch (type)
        {
            case "1": TransferAccountToAccount(); break;
            case "2": TransferAccountToDeposit(); break;
            case "3": TransferDepositToAccount(); break;
            default: Console.WriteLine("Неверный выбор"); break;
        }
    }
    
    static void TransferAccountToAccount()
    {
        var accounts = _accountRepository.GetByUserId(_currentUser!.Id);
        if (accounts.Count == 0)
        {
            Console.WriteLine("У вас нет счетов");
            Console.ReadLine();
            return;
        }
        
        Console.WriteLine("\nВаши счета:");
        foreach (var acc in accounts)
        {
            var bank = _bankRepository.GetById(acc.BankId);
            string status = acc.IsBlocked ? " (ЗАБЛОКИРОВАН)" : "";
            Console.WriteLine($"  {acc.Id}. {bank?.Name} - {acc.Balance} ₽{status}");
        }
        
        Console.Write("\nВыберите счет для списания: ");
        if (!int.TryParse(Console.ReadLine(), out int fromId)) return;
        
        var fromAccount = accounts.FirstOrDefault(a => a.Id == fromId);
        if (fromAccount == null)
        {
            Console.WriteLine("Счет не найден");
            return;
        }
        
        if (fromAccount.IsBlocked)
        {
            Console.WriteLine("Счет заблокирован");
            return;
        }
        
        Console.Write("Введите ID счета получателя: ");
        if (!int.TryParse(Console.ReadLine(), out int toId)) return;
        
        var toAccount = _accountRepository.GetById(toId);
        if (toAccount == null)
        {
            Console.WriteLine("Счет получателя не найден");
            return;
        }
        
        if (toAccount.IsBlocked)
        {
            Console.WriteLine("Счет получателя заблокирован");
            return;
        }
        
        Console.Write("Введите сумму: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal amount) || amount <= 0)
        {
            Console.WriteLine("Неверная сумма");
            return;
        }
        
        if (fromAccount.Balance < amount)
        {
            Console.WriteLine("Недостаточно средств");
            return;
        }
        
        fromAccount.Balance -= amount;
        toAccount.Balance += amount;
        
        _accountRepository.Update(fromAccount);
        _accountRepository.Update(toAccount);
        
        var transaction = new Transaction(0, fromId, toId, amount, "Перевод между счетами");
        _transactionRepository.Add(transaction);
        
        _logRepository.Add(new Log(0, _currentUser!.Id, $"Перевод {amount} ₽ со счета #{fromId} на счет #{toId}", DateTime.Now));
        
        Console.WriteLine($"\nПеревод выполнен!");
        Console.ReadLine();
    }
    
    static void TransferAccountToDeposit()
    {
        var accounts = _accountRepository.GetByUserId(_currentUser!.Id);
        var deposits = _depositRepository.GetByUserId(_currentUser!.Id);
        
        if (accounts.Count == 0)
        {
            Console.WriteLine("У вас нет счетов");
            Console.ReadLine();
            return;
        }
        
        if (deposits.Count == 0)
        {
            Console.WriteLine("У вас нет вкладов");
            Console.ReadLine();
            return;
        }
        
        Console.WriteLine("\nВаши счета:");
        foreach (var acc in accounts)
        {
            var bank = _bankRepository.GetById(acc.BankId);
            string status = acc.IsBlocked ? " (ЗАБЛОКИРОВАН)" : "";
            Console.WriteLine($"  {acc.Id}. {bank?.Name} - {acc.Balance} ₽{status}");
        }
        
        Console.Write("\nВыберите счет для списания: ");
        if (!int.TryParse(Console.ReadLine(), out int fromId)) return;
        
        var fromAccount = accounts.FirstOrDefault(a => a.Id == fromId);
        if (fromAccount == null || fromAccount.IsBlocked)
        {
            Console.WriteLine("Счет не найден или заблокирован");
            return;
        }
        
        Console.WriteLine("\nВаши вклады:");
        foreach (var dep in deposits)
        {
            var bank = _bankRepository.GetById(dep.BankId);
            string status = dep.IsBlocked ? " (ЗАБЛОКИРОВАН)" : "";
            Console.WriteLine($"  {dep.Id}. {bank?.Name} - {dep.Balance} ₽ (ставка {dep.InterestRate}%){status}");
        }
        
        Console.Write("Выберите вклад для пополнения: ");
        if (!int.TryParse(Console.ReadLine(), out int toId)) return;
        
        var toDeposit = deposits.FirstOrDefault(d => d.Id == toId);
        if (toDeposit == null || toDeposit.IsBlocked)
        {
            Console.WriteLine("Вклад не найден или заблокирован");
            return;
        }
        
        Console.Write("Введите сумму: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal amount) || amount <= 0)
        {
            Console.WriteLine("Неверная сумма");
            return;
        }
        
        if (fromAccount.Balance < amount)
        {
            Console.WriteLine("Недостаточно средств");
            return;
        }
        
        fromAccount.Balance -= amount;
        toDeposit.Balance += amount;
        
        _accountRepository.Update(fromAccount);
        _depositRepository.Update(toDeposit);
        
        var transaction = new Transaction(0, fromId, toId, amount, "Перевод со счета на вклад");
        _transactionRepository.Add(transaction);
        
        _logRepository.Add(new Log(0, _currentUser!.Id, $"Перевод {amount} ₽ со счета #{fromId} на вклад #{toId}", DateTime.Now));
        
        Console.WriteLine($"\nПеревод выполнен!");
        Console.ReadLine();
    }
    
    static void TransferDepositToAccount()
    {
        var accounts = _accountRepository.GetByUserId(_currentUser!.Id);
        var deposits = _depositRepository.GetByUserId(_currentUser!.Id);
        
        if (accounts.Count == 0)
        {
            Console.WriteLine("У вас нет счетов");
            Console.ReadLine();
            return;
        }
        
        if (deposits.Count == 0)
        {
            Console.WriteLine("У вас нет вкладов");
            Console.ReadLine();
            return;
        }
        
        Console.WriteLine("\nВаши вклады:");
        foreach (var dep in deposits)
        {
            var bank = _bankRepository.GetById(dep.BankId);
            string status = dep.IsBlocked ? " (ЗАБЛОКИРОВАН)" : "";
            Console.WriteLine($"  {dep.Id}. {bank?.Name} - {dep.Balance} ₽ (ставка {dep.InterestRate}%){status}");
        }
        
        Console.Write("\nВыберите вклад для списания: ");
        if (!int.TryParse(Console.ReadLine(), out int fromId)) return;
        
        var fromDeposit = deposits.FirstOrDefault(d => d.Id == fromId);
        if (fromDeposit == null || fromDeposit.IsBlocked)
        {
            Console.WriteLine("Вклад не найден или заблокирован");
            return;
        }
        
        Console.WriteLine("\nВаши счета:");
        foreach (var acc in accounts)
        {
            var bank = _bankRepository.GetById(acc.BankId);
            string status = acc.IsBlocked ? " (ЗАБЛОКИРОВАН)" : "";
            Console.WriteLine($"  {acc.Id}. {bank?.Name} - {acc.Balance} ₽{status}");
        }
        
        Console.Write("Выберите счет получателя: ");
        if (!int.TryParse(Console.ReadLine(), out int toId)) return;
        
        var toAccount = accounts.FirstOrDefault(a => a.Id == toId);
        if (toAccount == null || toAccount.IsBlocked)
        {
            Console.WriteLine("Счет не найден или заблокирован");
            return;
        }
        
        Console.Write("Введите сумму: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal amount) || amount <= 0)
        {
            Console.WriteLine("Неверная сумма");
            return;
        }
        
        if (fromDeposit.Balance < amount)
        {
            Console.WriteLine("Недостаточно средств");
            return;
        }
        
        fromDeposit.Balance -= amount;
        toAccount.Balance += amount;
        
        _depositRepository.Update(fromDeposit);
        _accountRepository.Update(toAccount);
        
        var transaction = new Transaction(0, fromId, toId, amount, "Перевод с вклада на счет");
        _transactionRepository.Add(transaction);
        
        _logRepository.Add(new Log(0, _currentUser!.Id, $"Перевод {amount} ₽ с вклада #{fromId} на счет #{toId}", DateTime.Now));
        
        Console.WriteLine($"\nПеревод выполнен!");
        Console.ReadLine();
    }
    
    static void AddToDeposit()
    {
        Console.WriteLine("\n=== Пополнение вклада ===");
        
        var deposits = _depositRepository.GetByUserId(_currentUser!.Id);
        if (deposits.Count == 0)
        {
            Console.WriteLine("У вас нет вкладов");
            Console.ReadLine();
            return;
        }
        
        var accounts = _accountRepository.GetByUserId(_currentUser!.Id);
        if (accounts.Count == 0)
        {
            Console.WriteLine("У вас нет счетов для пополнения");
            Console.ReadLine();
            return;
        }
        
        Console.WriteLine("Ваши вклады:");
        foreach (var dep in deposits)
        {
            var bank = _bankRepository.GetById(dep.BankId);
            Console.WriteLine($"  {dep.Id}. {bank?.Name} - {dep.Balance} ₽");
        }
        
        Console.Write("Выберите вклад для пополнения: ");
        if (!int.TryParse(Console.ReadLine(), out int depositId)) return;
        
        var deposit = deposits.FirstOrDefault(d => d.Id == depositId);
        if (deposit == null || deposit.IsBlocked)
        {
            Console.WriteLine("Вклад не найден или заблокирован");
            return;
        }
        
        Console.WriteLine("\nВаши счета:");
        foreach (var acc in accounts)
        {
            var bank = _bankRepository.GetById(acc.BankId);
            Console.WriteLine($"  {acc.Id}. {bank?.Name} - {acc.Balance} ₽");
        }
        
        Console.Write("Выберите счет для списания: ");
        if (!int.TryParse(Console.ReadLine(), out int accountId)) return;
        
        var account = accounts.FirstOrDefault(a => a.Id == accountId);
        if (account == null || account.IsBlocked)
        {
            Console.WriteLine("Счет не найден или заблокирован");
            return;
        }
        
        Console.Write("Введите сумму: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal amount) || amount <= 0)
        {
            Console.WriteLine("Неверная сумма");
            return;
        }
        
        if (account.Balance < amount)
        {
            Console.WriteLine("Недостаточно средств");
            return;
        }
        
        account.Balance -= amount;
        deposit.Balance += amount;
        
        _accountRepository.Update(account);
        _depositRepository.Update(deposit);
        
        var transaction = new Transaction(0, accountId, depositId, amount, "Пополнение вклада");
        _transactionRepository.Add(transaction);
        
        _logRepository.Add(new Log(0, _currentUser!.Id, $"Пополнение вклада #{depositId} на {amount} ₽", DateTime.Now));
        
        Console.WriteLine($"\nВклад пополнен на {amount} ₽");
        Console.ReadLine();
    }
    
    static void AccrueInterest()
    {
        Console.WriteLine("\n=== Начисление процентов по вкладам ===");
        
        var deposits = _depositRepository.GetByUserId(_currentUser!.Id);
        if (deposits.Count == 0)
        {
            Console.WriteLine("У вас нет вкладов");
            Console.ReadLine();
            return;
        }
        
        bool accrued = false;
        
        foreach (var deposit in deposits)
        {
            if (deposit.IsBlocked) continue;
            
            var daysPassed = (DateTime.Now - deposit.LastInterestDate).Days;
            if (daysPassed > 0 && deposit.Balance > 0)
            {
                var interest = deposit.Balance * (deposit.InterestRate / 100) * daysPassed / 365;
                if (interest > 0.01m)
                {
                    deposit.Balance += interest;
                    deposit.LastInterestDate = DateTime.Now;
                    _depositRepository.Update(deposit);
                    
                    var transaction = new Transaction(0, 0, deposit.Id, interest, "Начисление процентов");
                    _transactionRepository.Add(transaction);
                    
                    Console.WriteLine($"Вклад #{deposit.Id}: начислено {interest:F2} ₽");
                    accrued = true;
                }
            }
        }
        
        if (!accrued)
        {
            Console.WriteLine("Нет вкладов для начисления процентов");
        }
        
        Console.WriteLine("\nНажмите Enter для продолжения...");
        Console.ReadLine();
    }
    
    static void ShowTransactionHistory()
    {
        Console.WriteLine("\n=== История операций ===");
        Console.WriteLine("1. По счетам");
        Console.WriteLine("2. По вкладам");
        Console.Write("Выберите: ");
        
        var choice = Console.ReadLine();
        
        switch (choice)
        {
            case "1": ShowAccountHistory(); break;
            case "2": ShowDepositHistory(); break;
            default: Console.WriteLine("Неверный выбор"); break;
        }
    }
    
    static void ShowAccountHistory()
    {
        var accounts = _accountRepository.GetByUserId(_currentUser!.Id);
        if (accounts.Count == 0)
        {
            Console.WriteLine("У вас нет счетов");
            Console.ReadLine();
            return;
        }
        
        Console.WriteLine("Выберите счет:");
        foreach (var acc in accounts)
        {
            var bank = _bankRepository.GetById(acc.BankId);
            Console.WriteLine($"  {acc.Id}. {bank?.Name} - {acc.Balance} ₽");
        }
        
        Console.Write("\nВведите ID счета: ");
        if (!int.TryParse(Console.ReadLine(), out int accountId)) return;
        
        var transactions = _transactionRepository.GetAll()
            .Where(t => t.FromAccountId == accountId || t.ToAccountId == accountId)
            .OrderByDescending(t => t.Date)
            .ToList();
        
        if (transactions.Count == 0)
        {
            Console.WriteLine("Нет операций");
        }
        else
        {
            Console.WriteLine($"\nИстория по счету #{accountId}:");
            Console.WriteLine("----------------------------------------------------");
            foreach (var t in transactions)
            {
                string direction = t.FromAccountId == accountId ? "СПИСАНИЕ" : "ПОСТУПЛЕНИЕ";
                string other = t.FromAccountId == accountId ? $"на {t.ToAccountId}" : $"с {t.FromAccountId}";
                Console.WriteLine($"{t.Date:dd.MM.yyyy HH:mm} | {direction} | {t.Amount} ₽ | {other} | {t.Description}");
            }
        }
        
        Console.ReadLine();
    }
    
    static void ShowDepositHistory()
    {
        var deposits = _depositRepository.GetByUserId(_currentUser!.Id);
        if (deposits.Count == 0)
        {
            Console.WriteLine("У вас нет вкладов");
            Console.ReadLine();
            return;
        }
        
        Console.WriteLine("Выберите вклад:");
        foreach (var dep in deposits)
        {
            var bank = _bankRepository.GetById(dep.BankId);
            Console.WriteLine($"  {dep.Id}. {bank?.Name} - {dep.Balance} ₽");
        }
        
        Console.Write("\nВведите ID вклада: ");
        if (!int.TryParse(Console.ReadLine(), out int depositId)) return;
        
        var transactions = _transactionRepository.GetAll()
            .Where(t => t.ToAccountId == depositId || t.FromAccountId == depositId)
            .OrderByDescending(t => t.Date)
            .ToList();
        
        if (transactions.Count == 0)
        {
            Console.WriteLine("Нет операций");
        }
        else
        {
            Console.WriteLine($"\nИстория по вкладу #{depositId}:");
            Console.WriteLine("----------------------------------------------------");
            foreach (var t in transactions)
            {
                string sign = t.FromAccountId == 0 ? "+" : (t.FromAccountId == depositId ? "-" : "+");
                Console.WriteLine($"{t.Date:dd.MM.yyyy HH:mm} | {sign} {t.Amount} ₽ | {t.Description}");
            }
        }
        
        Console.ReadLine();
    }
    
    static void SubmitPayrollRequest()
    {
        Console.WriteLine("\n=== Подача заявки на зарплатный проект ===");
        
        var enterprises = _enterpriseRepository.GetEnterprisesForUser(_currentUser!.Id);
        if (enterprises.Count == 0)
        {
            Console.WriteLine("Вы не привязаны ни к одному предприятию");
            Console.ReadLine();
            return;
        }
        
        Console.WriteLine("Ваши предприятия:");
        foreach (var ent in enterprises)
        {
            Console.WriteLine($"  {ent.Id}. {ent.Name}");
        }
        
        Console.Write("Выберите ID предприятия: ");
        if (!int.TryParse(Console.ReadLine(), out int enterpriseId)) return;
        
        var enterprise = enterprises.FirstOrDefault(e => e.Id == enterpriseId);
        if (enterprise == null)
        {
            Console.WriteLine("Предприятие не найдено");
            return;
        }
        
        var existingRequests = _payrollRequestRepository.GetByUser(_currentUser!.Id)
            .Where(r => r.EnterpriseId == enterpriseId && (r.Status == "Ожидание" || r.Status == "Одобрено"));
        
        if (existingRequests.Any())
        {
            Console.WriteLine("У вас уже есть активная заявка на это предприятие");
            Console.ReadLine();
            return;
        }
        
        var request = new PayrollRequest(0, enterpriseId, _currentUser!.Id, "Ожидание");
        _payrollRequestRepository.Add(request);
        
        _logRepository.Add(new Log(0, _currentUser!.Id, $"Подана заявка на зарплату в {enterprise.Name}", DateTime.Now));
        
        Console.WriteLine("Заявка подана! Ожидайте подтверждения менеджера.");
        Console.ReadLine();
    }
    
    static void ReceiveSalary()
    {
        Console.WriteLine("\n=== Получение зарплаты ===");
        
        var approvedRequests = _payrollRequestRepository.GetByUser(_currentUser!.Id)
            .Where(r => r.Status == "Одобрено").ToList();
        
        if (approvedRequests.Count == 0)
        {
            Console.WriteLine("Нет одобренных заявок на зарплату");
            Console.ReadLine();
            return;
        }
        
        foreach (var req in approvedRequests)
        {
            var enterprise = _enterpriseRepository.GetById(req.EnterpriseId);
            Console.WriteLine($"Заявка #{req.Id}: {enterprise?.Name} (одобрена {req.CreatedAt:dd.MM.yyyy})");
        }
        
        Console.Write("Введите ID заявки: ");
        if (!int.TryParse(Console.ReadLine(), out int requestId)) return;
        
        var request = approvedRequests.FirstOrDefault(r => r.Id == requestId);
        if (request == null)
        {
            Console.WriteLine("Заявка не найдена");
            return;
        }
        
        var accounts = _accountRepository.GetByUserId(_currentUser!.Id);
        if (accounts.Count == 0)
        {
            Console.WriteLine("У вас нет счетов для получения зарплаты");
            Console.ReadLine();
            return;
        }
        
        Console.WriteLine("Выберите счет для зачисления:");
        foreach (var acc in accounts)
        {
            var bank = _bankRepository.GetById(acc.BankId);
            string status = acc.IsBlocked ? " (ЗАБЛОКИРОВАН)" : "";
            Console.WriteLine($"  {acc.Id}. {bank?.Name} - {acc.Balance} ₽{status}");
        }
        
        Console.Write("Введите ID счета: ");
        if (!int.TryParse(Console.ReadLine(), out int accountId)) return;
        
        var account = accounts.FirstOrDefault(a => a.Id == accountId);
        if (account == null || account.IsBlocked)
        {
            Console.WriteLine("Счет не найден или заблокирован");
            return;
        }
        
        decimal salary = 50000;
        
        account.Balance += salary;
        _accountRepository.Update(account);
        
        request.Status = "Выплачено";
        _payrollRequestRepository.Update(request);
        
        var transaction = new Transaction(0, 0, accountId, salary, $"Зарплата от предприятия");
        _transactionRepository.Add(transaction);
        
        _logRepository.Add(new Log(0, _currentUser!.Id, $"Получена зарплата {salary} ₽", DateTime.Now));
        
        Console.WriteLine($"Зарплата {salary} ₽ зачислена на счет #{accountId}");
        Console.WriteLine($"Новый баланс: {account.Balance} ₽");
        Console.ReadLine();
    }
}
