namespace Yakininda.Entities;

/// <summary>Bir kullanıcının başka bir kullanıcı hakkındaki şikâyeti. Yönetici inceler.</summary>
public class Complaint
{
    public int Id { get; set; }

    public int ReporterId { get; set; }
    public User? Reporter { get; set; }

    public int ReportedUserId { get; set; }
    public User? ReportedUser { get; set; }

    // Şikâyet bir talep üzerinden yapıldıysa
    public int? HelpRequestId { get; set; }
    public HelpRequest? HelpRequest { get; set; }

    public string Reason { get; set; } = "";
    public bool IsResolved { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
