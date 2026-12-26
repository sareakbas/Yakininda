namespace Yakininda.Entities;

/// <summary>
/// Veritabanındaki örnek verilerin hangi sürümle oluşturulduğunu tutar (tek satırlık tablo).
/// Geliştirme ortamında sürüm değişmişse veritabanı kendiliğinden yeniden kurulur.
/// </summary>
public class SeedInfo
{
    public int Id { get; set; }
    public int Version { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
