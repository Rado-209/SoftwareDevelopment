using System;

public class Caravan
{
    public int Id { get; set; }
    public string Model { get; set; }
    public int MinGuests { get; set; }
    public int MaxGuests { get; set; }
    public bool IsAvailable { get; set; }


    public Caravan(int id, string model, int minGuests, int maxGuests, bool isAvailable)
    {
        Id = id;
        Model = model;
        MinGuests = minGuests;
        MaxGuests = maxGuests;
        IsAvailable = isAvailable;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Id: {Id}, Модел: {Model}, Гости: {MinGuests}-{MaxGuests}, Свободна: {IsAvailable}");
    }

    public bool CanAccommodate(int guests)
    {
        return guests >= MinGuests && guests <= MaxGuests;
    }

    public bool Reserve()
    {
        if (IsAvailable)
        {
            IsAvailable = false;
            return true;
        }

        return false;
    }

    public void Release()
    {
        IsAvailable = true;
    }

    public static bool IsValidGuestsRange(int min, int max)
    {
        return min > 0 && max >= min;
    }

    public bool ChangeGuestsRange(int newMin, int newMax)
    {
        if (!IsValidGuestsRange(newMin, newMax))
        {
            return false;
        }

        MinGuests = newMin;
        MaxGuests = newMax;
        return true;
    }
}