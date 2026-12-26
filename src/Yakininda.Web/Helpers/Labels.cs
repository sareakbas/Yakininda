using Yakininda.Entities;

namespace Yakininda.Web.Helpers;

/// <summary>Ekranda gösterilecek Türkçe metinler ve simgeler.</summary>
public static class Labels
{
    public static string Category(RequestCategory c) => c switch
    {
        RequestCategory.Market => "Market alışverişi",
        RequestCategory.Pharmacy => "Eczane / ilaç",
        RequestCategory.Carrying => "Taşıma",
        RequestCategory.Paperwork => "Fatura / resmi işler",
        RequestCategory.Companion => "Refakat / eşlik",
        RequestCategory.Borrow => "Ödünç / paylaşım",
        _ => "Diğer"
    };

    /// <summary>Kategori sırası: ekranda bu sırayla gösterilir.</summary>
    public static readonly RequestCategory[] CategoryOrder =
    {
        RequestCategory.Market, RequestCategory.Borrow, RequestCategory.Pharmacy, RequestCategory.Carrying,
        RequestCategory.Paperwork, RequestCategory.Companion, RequestCategory.Other
    };

    /// <summary>Kartlardaki ana düğmenin yazısı (ödünç ilanlarında farklı).</summary>
    public static string OfferButton(RequestCategory c) =>
        c == RequestCategory.Borrow ? "Ödünç verebilirim" : "Yardımcı olabilirim";

    public static string Status(RequestStatus s) => s switch
    {
        RequestStatus.Open => "Yardım bekliyor",
        RequestStatus.Assigned => "Yardımcı bulundu",
        RequestStatus.Completed => "Tamamlandı",
        _ => "İptal edildi"
    };

    public static string StatusCss(RequestStatus s) => s switch
    {
        RequestStatus.Open => "badge-open",
        RequestStatus.Assigned => "badge-assigned",
        RequestStatus.Completed => "badge-done",
        _ => "badge-cancelled"
    };

    /// <summary>Gizlilik için soyadı kısaltılır: "Ayşe Demir" → "Ayşe D."</summary>
    public static string ShortName(string? fullName)
    {
        var parts = (fullName ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length <= 1) return fullName ?? "";
        return string.Join(' ', parts[..^1]) + " " + parts[^1][0] + ".";
    }

    public static string FirstName(string? fullName) =>
        (fullName ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "";

    /// <summary>4.3 → "★★★★☆"</summary>
    public static string Stars(double average)
    {
        var full = (int)Math.Round(average);
        return new string('★', full) + new string('☆', 5 - full);
    }

    /// <summary>Telefonu okunaklı yazar: 05551112233 → 0555 111 22 33</summary>
    public static string Phone(string p) =>
        p.Length == 11 ? $"{p[..4]} {p[4..7]} {p[7..9]} {p[9..]}" : p;

    /// <summary>"az önce", "5 dk önce", "3 saat önce", "dün", "4 gün önce"</summary>
    public static string TimeAgo(DateTime d)
    {
        var diff = System.DateTime.Now - d;
        if (diff.TotalMinutes < 1) return "az önce";
        if (diff.TotalMinutes < 60) return $"{(int)diff.TotalMinutes} dk önce";
        if (diff.TotalHours < 24) return $"{(int)diff.TotalHours} saat önce";
        if (diff.TotalDays < 2) return "dün";
        if (diff.TotalDays < 30) return $"{(int)diff.TotalDays} gün önce";
        return Date(d);
    }

    public static string Initial(string? fullName) =>
        FirstName(fullName).Length > 0 ? FirstName(fullName)[..1].ToUpper() : "?";

    /// <summary>Son tarih için: "Bugün", "Yarın" veya "24 Kasım"</summary>
    public static string Due(DateTime d) =>
        d.Date == System.DateTime.Today ? "Bugün"
        : d.Date == System.DateTime.Today.AddDays(1) ? "Yarın"
        : d.ToString("d MMMM");

    public static string Date(DateTime d) => d.ToString("d MMMM yyyy");
    public static string DateTime(DateTime d) => d.ToString("d MMMM, HH:mm");
}
