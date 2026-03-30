using System;
class BankClient
{
    private readonly string id;
    private string name;
    private int rating;
    private static int ClientCount = 0;

    public BankClient(string StartID, string StartName, int StartRating) // конструктор
    {
        id = StartID;
        name = StartName;
        rating = StartRating;
        ClientCount++;
        Console.WriteLine($"Створено нового користувача, id: {id} , name: {name} , rating: {rating} ");
    }
    public BankClient(string StartID, string StartName) : this(StartID, StartName, 0) // створення новго клієнта з рейтингом 0
    {

    }
    public override string ToString()
    {
        return($"id: {id} , name: {name} , rating: {rating}");
    }
    public static int GetClientCount()
    {
        return ClientCount;
    }

    public int Rating     // властивість тільки для читання
    {
        get
        {
            return rating;
        }
    }

    public void PlusRating(int points)
    {
        rating = rating + points;
        Console.WriteLine($"Рейтинг клієнта {name} підвищено на {points} Балів, тепер рейтинг становить {rating} ");
    }

    public bool CheckRating()
    {
        if (rating >= 80)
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
            Console.WriteLine($"Клієнта {name}  видалено ");
        }
}
class Program
{
        static void Main()
        {
            BankClient client1 = new BankClient("Timur213", " Tymur Tsyhanok",80);

            BankClient client2 = new BankClient("STUDENT228", " Oleg");
      
            Console.WriteLine("Кількість клієнтів банку: " + BankClient.GetClientCount());

            Console.WriteLine("Чи надійний Олег? " + client2.CheckRating());
            client2.PlusRating(50);
            Console.WriteLine("ЧИ надвійний тепер Олег? " + client2.CheckRating());
            client2.PlusRating(40); Console.WriteLine(client2.Rating);
            Console.WriteLine("ЧИ надвійний тепер  наш Олег? " + client2.CheckRating());
            Console.WriteLine("\n");
            Console.WriteLine(client1.ToString());
            Console.WriteLine(client2.ToString());

       
        }
}

