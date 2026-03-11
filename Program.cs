using FinancialSystem.Models;

namespace FinancialSystem;

class Program
{
    static void Main(string[] args)
    {
        // Создаем тестовые данные
        var bank1 = new Bank(1, "Сбербанк");
        var bank2 = new Bank(2, "Т-Банк");
        
        var admin = new User(1, "Admin", "admin123", Role.Admin, true);
        var manager = new User(2, "Manager", "manager123", Role.Manager, true);
        var client1 = new User(3, "Иван Иванов", "client123", Role.Client, true);
        var client2 = new User(4, "Петр Петров", "client456", Role.Client, false); // Неподтвержденный
        
        // Выводим информацию
        Console.WriteLine("=== Финансовая система ===");
        Console.WriteLine();
        
        Console.WriteLine("Банки:");
        Console.WriteLine($"  {bank1.Id}: {bank1.Name}");
        Console.WriteLine($"  {bank2.Id}: {bank2.Name}");
        Console.WriteLine();
        
        Console.WriteLine("Пользователи:");
        Console.WriteLine($"  {admin.Id}: {admin.Name} - {admin.Role} (Подтвержден: {admin.IsApproved})");
        Console.WriteLine($"  {manager.Id}: {manager.Name} - {manager.Role} (Подтвержден: {manager.IsApproved})");
        Console.WriteLine($"  {client1.Id}: {client1.Name} - {client1.Role} (Подтвержден: {client1.IsApproved})");
        Console.WriteLine($"  {client2.Id}: {client2.Name} - {client2.Role} (Подтвержден: {client2.IsApproved})");
    }
}
