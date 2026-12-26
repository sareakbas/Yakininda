using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Yakininda.Business;
using Yakininda.Entities;

namespace Yakininda.Web.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Lütfen telefon numaranızı yazın.")]
    [Display(Name = "Telefon numaranız")]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Lütfen şifrenizi yazın.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifreniz")]
    public string Password { get; set; } = "";

    public string? ReturnUrl { get; set; }
}

public class RegisterViewModel
{
    [Required(ErrorMessage = "Lütfen adınızı ve soyadınızı yazın.")]
    [StringLength(100)]
    [Display(Name = "Adınız ve soyadınız")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Lütfen telefon numaranızı yazın.")]
    [Display(Name = "Telefon numaranız")]
    public string Phone { get; set; } = "";

    [EmailAddress(ErrorMessage = "E-posta adresi geçerli görünmüyor.")]
    [Display(Name = "E-posta adresiniz (isteğe bağlı)")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Lütfen bir şifre belirleyin.")]
    [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalı.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre (en az 6 karakter)")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Lütfen şifrenizi tekrar yazın.")]
    [Compare(nameof(Password), ErrorMessage = "Şifreler birbirini tutmuyor.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre (tekrar)")]
    public string PasswordAgain { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "Lütfen ilinizi seçin.")]
    [Display(Name = "İl")]
    public int CityId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Lütfen ilçenizi seçin.")]
    [Display(Name = "İlçe")]
    public int DistrictId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Lütfen mahallenizi seçin.")]
    [Display(Name = "Mahalle")]
    public int NeighborhoodId { get; set; }

    [Range(typeof(bool), "true", "true", ErrorMessage = "Devam etmek için onay vermeniz gerekiyor.")]
    public bool AcceptTerms { get; set; }

    // Açılır menülerin seçenekleri
    public List<SelectListItem> Cities { get; set; } = new();
    public List<SelectListItem> Districts { get; set; } = new();
    public List<SelectListItem> Neighborhoods { get; set; } = new();
}

public class ProfileViewModel
{
    public User User { get; set; } = null!;
    public bool IsMe { get; set; }
    public RatingSummary Rating { get; set; } = new(0, 0);
    public int CompletedHelps { get; set; }
    public List<Rating> RecentRatings { get; set; } = new();
}
