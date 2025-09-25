namespace MotoRental.Domain.Entities;

public class MotoNotification : Entity
{
    public string MotoId { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public DateTime NotificationDate { get; private set; }

    private MotoNotification() { }

    public MotoNotification(string motoId, string message)
    {
        MotoId = motoId;
        Message = message;
        NotificationDate = DateTime.UtcNow;
    }
}
