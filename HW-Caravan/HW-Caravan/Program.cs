using System;
using System.Collections.Generic;
using System.Text;

public class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        // Стъпка 1
        Caravan caravan1 = new Caravan(1, "Family", 2, 5, true);
        Caravan caravan2 = new Caravan(2, "Mini", 1, 2, true);

        Console.WriteLine("--- Стъпка 2: информация ---");
        caravan1.PrintInfo();
        caravan2.PrintInfo();

        Console.WriteLine("--- Стъпка 3: проверка за гости ---");
        Console.WriteLine($"caravan1, 2 гости: {caravan1.CanAccommodate(2)}");
        Console.WriteLine($"caravan1, 5 гости: {caravan1.CanAccommodate(5)}");
        Console.WriteLine($"caravan1, 1 гост: {caravan1.CanAccommodate(1)}");
        Console.WriteLine($"caravan2, 3 гости: {caravan2.CanAccommodate(3)}");

        Console.WriteLine("--- Стъпка 4: резервация ---");
        bool first = caravan1.Reserve();
        Console.WriteLine($"Първи опит: {first}");
        caravan1.PrintInfo();
        caravan2.PrintInfo();

        bool second = caravan1.Reserve();
        Console.WriteLine($"Втори опит: {second}");
        caravan1.PrintInfo();
        caravan2.PrintInfo();

        caravan1.Release();
        Console.WriteLine("След Release():");
        caravan1.PrintInfo();
        caravan2.PrintInfo();

        // Стъпка 5
        Caravan caravan3 = new Caravan(3, "Adventure", 2, 4, true);
        List<Caravan> caravans = new List<Caravan> { caravan1, caravan2, caravan3 };

        Console.WriteLine("--- Стъпка 5: търсене на Id 1 ---");
        Caravan? found = FindById(caravans, 1);
        if (found == null)
        {
            Console.WriteLine("Няма каравана с такова Id");
        }
        else
        {
            found.PrintInfo();
            bool reserved = found.Reserve();
            Console.WriteLine($"Резервация: {reserved}");
            found.PrintInfo();
        }

        Console.WriteLine("caravan1 (същият обект):");
        caravan1.PrintInfo();

        Console.WriteLine("--- Стъпка 5: търсене на Id 99 ---");
        Caravan? missing = FindById(caravans, 99);
        if (missing == null)
        {
            Console.WriteLine("Няма каравана с такова Id");
        }

        caravan1.Release();

        // Стъпки 6, 7 и 8
        Console.WriteLine();
        Console.WriteLine("=== Финален сценарий ===");
        foreach (Caravan caravan in caravans)
        {
            caravan.PrintInfo();
        }

        Console.Write("Въведи Id: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Невалиден формат");
        }
        else if (id <= 0)
        {
            Console.WriteLine("Id трябва да е положително");
        }
        else
        {
            Caravan? selected = FindById(caravans, id);
            if (selected == null)
            {
                Console.WriteLine("Няма каравана с такова Id");
            }
            else
            {
                selected.PrintInfo();

                Console.Write("Въведи брой гости: ");
                if (!int.TryParse(Console.ReadLine(), out int guests))
                {
                    Console.WriteLine("Невалиден формат");
                }
                else if (guests <= 0)
                {
                    Console.WriteLine("Броят гости трябва да е положителен");
                }
                else if (!selected.CanAccommodate(guests))
                {
                    Console.WriteLine("Караваната не е подходяща");
                }
                else
                {
                    Console.WriteLine("Караваната е подходяща");

                    if (selected.Reserve())
                    {
                        Console.WriteLine("Успешна резервация");
                    }
                    else
                    {
                        Console.WriteLine("Караваната вече е резервирана");
                    }
                }
            }
        }

        // Стъпка 7: само свободните каравани
        Console.WriteLine("--- Свободни каравани ---");
        List<Caravan> availableCaravans = GetAvailableCaravans(caravans);
        if (availableCaravans.Count == 0)
        {
            Console.WriteLine("Няма свободни каравани");
        }
        else
        {
            foreach (Caravan caravan in availableCaravans)
            {
                caravan.PrintInfo();
            }
        }

        // Допълнителна задача 1
        Console.WriteLine("--- Допълнителна задача 1 ---");
        bool changed = caravan1.ChangeGuestsRange(3, 6);
        Console.WriteLine($"Промяна на диапазона: {changed}");
        caravan1.PrintInfo();

        // Допълнителна задача 2
        Console.WriteLine("--- Допълнителна задача 2 ---");
        List<Caravan> models = new List<Caravan>
        {
            new Caravan(4, "Family Plus", 2, 6, true),
            new Caravan(5, "Family Mini", 1, 3, true),
            new Caravan(6, "Adventure", 2, 4, true)
        };

        string[] searches = { "Family", "Mini", "Adventure", "Sport" };
        foreach (string text in searches)
        {
            Console.WriteLine($"Търсене: {text}");
            List<Caravan> results = SearchByModel(models, text);
            if (results.Count == 0)
            {
                Console.WriteLine("Няма намерени каравани");
            }
            else
            {
                foreach (Caravan caravan in results)
                {
                    caravan.PrintInfo();
                }
            }
        }
    }

    // Стъпка 5
    static Caravan? FindById(List<Caravan> caravans, int id)
    {
        foreach (Caravan caravan in caravans)
        {
            if (caravan.Id == id)
            {
                return caravan;
            }
        }

        return null;
    }

    // Стъпка 7
    static List<Caravan> GetAvailableCaravans(List<Caravan> caravans)
    {
        List<Caravan> result = new List<Caravan>();

        foreach (Caravan caravan in caravans)
        {
            if (caravan.IsAvailable)
            {
                result.Add(caravan);
            }
        }

        return result;
    }

    // Допълнителна задача 2
    static List<Caravan> SearchByModel(List<Caravan> caravans, string searchedText)
    {
        List<Caravan> result = new List<Caravan>();

        if (string.IsNullOrWhiteSpace(searchedText))
        {
            return result;
        }

        foreach (Caravan caravan in caravans)
        {
            if (caravan.Model.ToLower().Contains(searchedText.ToLower()))
            {
                result.Add(caravan);
            }
        }

        return result;
    }
}