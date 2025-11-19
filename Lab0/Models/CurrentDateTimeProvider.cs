namespace Lab0.Models;

public class CurrentDateTimeProvider : IDateTimeProvider
{
    public DateTime GetCurrentTime()
    {
        return DateTime.Now; 
    }
}