namespace Yakininda.Entities;

/// <summary>Tamamlanan bir yardımdan sonra tarafların birbirine verdiği puan (1-5).</summary>
public class Rating
{
    public int Id { get; set; }

    public int HelpRequestId { get; set; }
    public HelpRequest? HelpRequest { get; set; }

    public int FromUserId { get; set; }
    public User? FromUser { get; set; }

    public int ToUserId { get; set; }
    public User? ToUser { get; set; }

    public int Score { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
