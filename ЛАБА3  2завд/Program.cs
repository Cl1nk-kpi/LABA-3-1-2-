using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
class BankClient
{
    public string Id { get; private set; }
    public string Name { get; private set; }
    public int Rating { get; private set; }
    private static int ClientCount = 0;

    [JsonConstructor]
    public BankClient(string id, string name, int rating)
    {
        Id = id;
        Name = name;
        Rating = rating;
        ClientCount++;
        Console.WriteLine($"Створено нового користувача, id: {Id} , name: {Name} , rating: {Rating} ");
    }
    public BankClient(string StartID, string StartName) : this(StartID, StartName, 0) // створення новго клієнта з рейтингом 0
    {

    }
    public override string ToString()
    {
        return ($"id: {Id} , name: {Name} , rating: {Rating}");
    }
    public static int GetClientCount()
    {
        return ClientCount;
    }


    public void PlusRating(int points)
    {
        Rating = Rating + points;
        Console.WriteLine($"Рейтинг клієнта {Name} підвищено на {points} Балів, тепер рейтинг становить {Rating} ");
    }

    public bool CheckRating()
    {
        if (Rating >= 80)
        {
            return true;
        }
        else
        {
            return false;
        }


    }

    ~BankClient()  // Деструктор
    {
        Console.WriteLine($"Клієнта {Name}  видалено ");
    }

  
    public static void SaveToJson(BankClient client, string filePath) // зберігаєм об'єкт у файл (Серіалізація)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };

        string jsonString = JsonSerializer.Serialize(client, options); // Перетворюємо об'єкт у текст JSON

        File.WriteAllText(filePath, jsonString);

        Console.WriteLine($"\n[JSON] Дані клієнта {client.Name} збережено у файл: {filePath}");
    }
   
    public static BankClient LoadFromJson(string filePath) // відкриває файл JSON і створює об’єкт (Десеріалізація)
    {
        if (File.Exists(filePath))
        {
            string jsonString = File.ReadAllText(filePath);

            BankClient client = JsonSerializer.Deserialize<BankClient>(jsonString);// перетворюємо текст назад в об'єкт BankClient

            Console.WriteLine($"[JSON] Дані успішно завантажено з файлу: {filePath}\n");
            return client;
        }
        else
        {
            Console.WriteLine($"[Помилка] Файл {filePath} не знайдено!");
            return null; 
        }
    }   

}
class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        BankClient client1 = new BankClient("Timur213", " Tymur Tsyhanok", 80);

        BankClient client2 = new BankClient("STUDENT228", " Oleg");

        Console.WriteLine("Кількість клієнтів банку: " + BankClient.GetClientCount());

        Console.WriteLine("Чи надійний Олег? " + client2.CheckRating());
        client2.PlusRating(50);
        Console.WriteLine("ЧИ надвійний тепер оолег? " + client2.CheckRating());
        client2.PlusRating(40); Console.WriteLine(client2.Rating);
        Console.WriteLine("ЧИ надвійний тепер  yfi оолег? " + client2.CheckRating());
        Console.WriteLine("\n");
        Console.WriteLine(client1.ToString());
        Console.WriteLine(client2.ToString());

        Console.WriteLine("\n");

        string path = "clientData.json"; // зберігаємо Тимура у файл
        BankClient.SaveToJson(client1, path);
        
        BankClient client3_fromFile = BankClient.LoadFromJson(path);//створюємо нового клієнта беручи дані з файлу

        if (client3_fromFile != null) // перевіряєм чи він є і виводим
        {
            Console.WriteLine("Дані завантаженого клієнта:");
            Console.WriteLine(client3_fromFile.ToString());
        }
        Console.WriteLine("gthtdshrf usjn[f;e");

    }
}

