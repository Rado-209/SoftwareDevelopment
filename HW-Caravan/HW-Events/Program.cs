using System;
using System.Collections.Generic;
using System.Text;

public class Program
{
    static void Main()
    {

        List<Event> events = new List<Event>
        {
            new Event("Концерт", true),
            new Event("Изложба", false),
            new Event("Театър", true),
            new Event("Семинар", false)
        };

        List<Event> returned = GetOpenEvents(events);

        if (returned.Count == 0)
        {
            Console.WriteLine("Няма отворени събития");
        }
        else
        {
            foreach (Event item in returned)
            {
                Console.WriteLine(item.Title);
            }
        }
    }

    static List<Event> GetOpenEvents(List<Event> events)
    {
        List<Event> result = new List<Event>();

        foreach (Event item in events)
        {
            if (item.IsOpen)
            {
                result.Add(item);
            }
        }

        return result;
    }
}