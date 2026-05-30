namespace SyncUp.Entities.Concrete;

public class Message
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    // Mesajı göndərən istifadəçi (Relation)
    public string SenderId { get; set; } = string.Empty;
    public AppUser? Sender { get; set; }
}
