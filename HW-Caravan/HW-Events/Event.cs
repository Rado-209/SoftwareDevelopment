public class Event
{
    public string Title { get; set; }
    public bool IsOpen { get; set; }

    public Event(string title, bool isOpen)
    {
        Title = title;
        IsOpen = isOpen;
    }
}