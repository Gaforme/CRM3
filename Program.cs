using NiniCRM2;

public class Program
{
    public static async Task Main(string[] args)
    {
        var crmService = CrmService.Instance;
        var notifier = new Notifier();
        crmService.ClientAdded += notifier.OnClientAdded;
        Console.WriteLine("--- Система CRM запущена ---");
        Console.WriteLine("Добавляем клиента...");
        Client client = new Client(1, "Иван Иванов", "ivan@exemple.com", DateTime.Now);
        crmService.AddClient(client);

        Console.ReadLine();
    }

    public static void PrintCollection<T>(List<T> items)
    {
        if (!items.Any())
        {
            Console.WriteLine("Список пуст.");
            return;
        }
        foreach (var item in items)
        {
            Console.WriteLine(item);
        }
    }
}