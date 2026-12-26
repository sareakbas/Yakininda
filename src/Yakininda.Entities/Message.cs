namespace Yakininda.Entities;

/// <summary>Bir talep içinde, talep sahibi ile seçilen gönüllü arasındaki mesaj.</summary>
public class Message
{
    public int Id { get; set; }

    public int HelpRequestId { get; set; }
    public HelpRequest? HelpRequest { get; set; }

    public int SenderId { get; set; }
    public User? Sender { get; set; }

    public string Text { get; set; } = "";
    public DateTime SentAt { get; set; } = DateTime.Now;
}
