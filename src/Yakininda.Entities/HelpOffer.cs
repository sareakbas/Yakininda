namespace Yakininda.Entities;

/// <summary>Bir gönüllünün bir talebe "yardım etmek istiyorum" demesi.</summary>
public class HelpOffer
{
    public int Id { get; set; }

    public int HelpRequestId { get; set; }
    public HelpRequest? HelpRequest { get; set; }

    public int HelperId { get; set; }
    public User? Helper { get; set; }

    /// <summary>Gönüllünün talep sahibine kısa notu (örn. "Akşam 6'da gelebilirim").</summary>
    public string? Note { get; set; }

    public OfferStatus Status { get; set; } = OfferStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
