using EFCore13.Entities;
using System;
using System.Linq;

class Program
{
    static ShelterRepository repository = new ShelterRepository();

    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Притулок собак ===");
            Console.WriteLine("1. Додати собаку");
            Console.WriteLine("2. Додати опікуна");
            Console.WriteLine("3. Показати всіх собак");
            Console.WriteLine("4. Показати доступних собак");
            Console.WriteLine("5. Показати опікунів");
            Console.WriteLine("6. Адопція собаки");
            Console.WriteLine("0. Вихід");
            Console.Write("Вибір: ");

            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1": AddDog(); break;
                case "2": AddAdopter(); break;
                case "3": ShowDogs(false); break;
                case "4": ShowDogs(true); break;
                case "5": ShowAdopters(); break;
                case "6": AdoptDog(); break;
                case "0": return;
                default: Console.WriteLine("Невірний вибір."); break;
            }

            Console.WriteLine("Натисніть будь-яку клавішу...");
            Console.ReadKey();
        }
    }

    static void AddDog()
    {
        Console.Write("Ім'я: "); var name = Console.ReadLine() ?? "";
        Console.Write("Вік: "); var age = int.TryParse(Console.ReadLine(), out var a) ? a : 0;
        Console.Write("Порода: "); var breed = Console.ReadLine() ?? "";

        repository.AddDog(new Dog { Name = name, Age = age, Breed = breed });
        Console.WriteLine("Собака додана!");
    }

    static void AddAdopter()
    {
        Console.Write("Ім'я: "); var name = Console.ReadLine() ?? "";
        Console.Write("Телефон: "); var phone = Console.ReadLine() ?? "";

        repository.AddAdopter(new Adopter { Name = name, Phone = phone });
        Console.WriteLine("Опікун доданий!");
    }

    static void ShowDogs(bool onlyAvailable)
    {
        var dogs = repository.GetDogs(onlyAvailable);
        if (!dogs.Any()) { Console.WriteLine("Собак немає."); return; }

        foreach (var dog in dogs)
            Console.WriteLine($"{dog.Id}. {dog.Name} | {dog.Age} р. | {dog.Breed} | {(dog.IsAdopted ? "Забрано" : "У притулку")}");
    }

    static void ShowAdopters()
    {
        var adopters = repository.GetAdopters();
        if (!adopters.Any()) { Console.WriteLine("Опікунів немає."); return; }

        foreach (var a in adopters)
            Console.WriteLine($"{a.Id}. {a.Name} | {a.Phone}");
    }

    static void AdoptDog()
    {
        var availableDogs = repository.GetDogs(true);
        var adopters = repository.GetAdopters();

        if (!availableDogs.Any()) { Console.WriteLine("Доступних собак немає."); return; }
        if (!adopters.Any()) { Console.WriteLine("Опікунів немає."); return; }

        Console.WriteLine("Доступні собаки:");
        foreach (var dog in availableDogs)
            Console.WriteLine($"{dog.Id}. {dog.Name} | {dog.Breed}");

        Console.Write("Введіть Id собаки для адопції: ");
        int dogId = int.TryParse(Console.ReadLine(), out var d) ? d : -1;

        Console.WriteLine("Опікуни:");
        foreach (var a in adopters)
            Console.WriteLine($"{a.Id}. {a.Name}");

        Console.Write("Введіть Id опікуна: ");
        int adopterId = int.TryParse(Console.ReadLine(), out var o) ? o : -1;

        repository.AdoptDog(dogId, adopterId);
        Console.WriteLine("Собака усиновлена!");
    }
}