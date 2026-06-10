namespace RevenueRecognition.Api.Services;

public interface IClock
{
    DateTime Today { get; }
    DateTime UtcNow { get; }
}


public class SystemClock : IClock
{
    public DateTime Today => DateTime.UtcNow.Date;
    public DateTime UtcNow => DateTime.UtcNow;
}