namespace Yakininda.Entities;

/// <summary>Bir kullanıcının açtığı yardım talebi (ilan).</summary>
public class HelpRequest
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public RequestCategory Category { get; set; }
    public RequestStatus Status { get; set; } = RequestStatus.Open;

    /// <summary>Acil ilan: "hemen lazım" (örn. akü takviyesi, şarj aleti). Ana sayfada en üstte gösterilir.</summary>
    public bool IsUrgent { get; set; }

    /// <summary>Yardımın en geç ne zamana kadar gerektiği (isteğe bağlı).</summary>
    public DateTime? NeededBy { get; set; }

    // Talebi açan kişi
    public int OwnerId { get; set; }
    public User? Owner { get; set; }

    // Talep sahibinin seçtiği gönüllü (seçilmediyse null)
    public int? HelperId { get; set; }
    public User? Helper { get; set; }

    // Talebin görüneceği mahalle (talep sahibinin mahallesi)
    public int NeighborhoodId { get; set; }
    public Neighborhood? Neighborhood { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? AssignedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    public List<HelpOffer> Offers { get; set; } = new();
    public List<Message> Messages { get; set; } = new();
}
