using System.ComponentModel.DataAnnotations;
using Yakininda.Business;
using Yakininda.Business.Services;
using Yakininda.Entities;

namespace Yakininda.Web.Models;

public class HomeViewModel
{
    public string FirstName { get; set; } = "";
    public List<HelpRequest> Listings { get; set; } = new();
    public ListingScope Scope { get; set; }
    public RequestCategory? Category { get; set; }
    public string? Search { get; set; }
    public string NeighborhoodName { get; set; } = "";
    public string DistrictName { get; set; } = "";
    public string CityName { get; set; } = "";

    /// <summary>Linklerde kullanılan kısa kapsam adı.</summary>
    public string ScopeKey => Scope switch
    {
        ListingScope.Neighborhood => "mahalle",
        ListingScope.City => "sehir",
        _ => "ilce"
    };
}

public class CreateRequestViewModel
{
    [Required(ErrorMessage = "Lütfen yardımın türünü seçin.")]
    public RequestCategory? Category { get; set; }

    [Required(ErrorMessage = "Lütfen ne istediğinizi kısaca yazın.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Başlık 3 ile 100 karakter arasında olmalı.")]
    [Display(Name = "Kısaca ne istiyorsunuz?")]
    public string Title { get; set; } = "";

    [StringLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
    [Display(Name = "Ayrıntılar (isteğe bağlı)")]
    public string? Description { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "En geç ne zamana lazım? (isteğe bağlı)")]
    public DateTime? NeededBy { get; set; }

    /// <summary>"Acil – hemen lazım" seçeneği.</summary>
    public bool IsUrgent { get; set; }
}

public class RequestListViewModel
{
    public string Title { get; set; } = "";
    public string EmptyText { get; set; } = "";
    public List<HelpRequest> Active { get; set; } = new();
    public List<HelpRequest> Past { get; set; } = new();
}

public class RequestDetailsViewModel
{
    public HelpRequest Request { get; set; } = null!;
    public int CurrentUserId { get; set; }

    public bool IsOwner => Request.OwnerId == CurrentUserId;
    public bool IsHelper => Request.HelperId == CurrentUserId;

    /// <summary>Talep sahibi için karşı taraf gönüllü, gönüllü için talep sahibidir.</summary>
    public User? OtherParty => IsOwner ? Request.Helper : IsHelper ? Request.Owner : null;

    public HelpOffer? MyPendingOffer =>
        Request.Offers.FirstOrDefault(o => o.HelperId == CurrentUserId && o.Status == OfferStatus.Pending);

    public List<HelpOffer> PendingOffers =>
        Request.Offers.Where(o => o.Status == OfferStatus.Pending).OrderBy(o => o.CreatedAt).ToList();

    public bool CanChat { get; set; }
    public List<Message> Messages { get; set; } = new();
    public bool CanRate { get; set; }

    /// <summary>Sayfada adı geçen kişilerin puanları (kullanıcı Id → özet).</summary>
    public Dictionary<int, RatingSummary> Ratings { get; set; } = new();
}

public class ComplaintViewModel
{
    public int ReportedUserId { get; set; }
    public string ReportedUserName { get; set; } = "";
    public int? RequestId { get; set; }

    [Required(ErrorMessage = "Lütfen ne olduğunu kısaca yazın.")]
    [StringLength(1000, MinimumLength = 5, ErrorMessage = "Lütfen şikâyetinizi birkaç kelimeyle açıklayın.")]
    [Display(Name = "Ne oldu?")]
    public string Reason { get; set; } = "";
}

public class AdminViewModel
{
    public SiteStats Stats { get; set; } = new(0, 0, 0);
    public List<Complaint> Complaints { get; set; } = new();
}
