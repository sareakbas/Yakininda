using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Yakininda.Business.Services;
using Yakininda.Entities;
using Yakininda.Web.Helpers;
using Yakininda.Web.Models;

namespace Yakininda.Web.Controllers;

public class AccountController : Controller
{
    private readonly UserService _users;
    private readonly LocationService _locations;
    private readonly RatingService _ratings;
    private readonly HelpRequestService _requests;

    public AccountController(UserService users, LocationService locations, RatingService ratings, HelpRequestService requests)
    {
        _users = users;
        _locations = locations;
        _ratings = ratings;
        _requests = requests;
    }

    // ------------------------------------------------------------ Giriş

    [HttpGet]
    public IActionResult Login(string? returnUrl)
    {
        // Zaten giriş yapılmışsa tekrar giriş formu göstermeye gerek yok
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        return View(new LoginViewModel
        {
            ReturnUrl = returnUrl,
            Phone = TempData["RegisteredPhone"] as string ?? "" // Yeni kayıttan geldiyse numara hazır olsun
        });
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _users.LoginAsync(model.Phone, model.Password);
        if (!result.Success)
        {
            ModelState.AddModelError("", result.Error!);
            return View(model);
        }

        await SignInAsync(result.Value!);
        if (Url.IsLocalUrl(model.ReturnUrl)) return Redirect(model.ReturnUrl!);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    // ------------------------------------------------------------ Kayıt

    [HttpGet]
    public async Task<IActionResult> Register()
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");

        var model = new RegisterViewModel();
        await FillLocationListsAsync(model);
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await _users.RegisterAsync(model.FullName, model.Phone, model.Email, model.Password, model.NeighborhoodId);
            if (result.Success)
            {
                // Kayıttan sonra otomatik giriş yapılmaz: kullanıcı giriş sayfasına yönlendirilir
                // ve yeni şifresiyle kendisi giriş yapar. Telefon numarası formda hazır gelir.
                TempData["Success"] = "Hesabınız oluşturuldu. Şimdi şifrenizle giriş yapabilirsiniz.";
                TempData["RegisteredPhone"] = result.Value!.Phone;
                return RedirectToAction(nameof(Login));
            }
            ModelState.AddModelError("", result.Error!);
        }

        await FillLocationListsAsync(model);
        return View(model);
    }

    // ------------------------------------------------------------ Profil

    [Authorize]
    public async Task<IActionResult> Profile(int? id)
    {
        var me = User.GetUserId();
        var user = await _users.GetWithLocationAsync(id ?? me);
        if (user == null) return NotFound();

        return View(new ProfileViewModel
        {
            User = user,
            IsMe = user.Id == me,
            Rating = await _ratings.GetSummaryAsync(user.Id),
            CompletedHelps = await _requests.CountCompletedHelpsAsync(user.Id),
            RecentRatings = await _ratings.GetRecentForUserAsync(user.Id)
        });
    }

    // ------------------------------------------------------------ Yardımcı metotlar

    private Task SignInAsync(User user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Role, user.Role.ToString())
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        return HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = false }); // Tarayıcı kapanınca oturum biter
    }

    /// <summary>İl/ilçe/mahalle menülerini, seçili değerlere göre doldurur.</summary>
    private async Task FillLocationListsAsync(RegisterViewModel model)
    {
        var cities = await _locations.GetCitiesAsync();
        if (model.CityId == 0 && cities.Count == 1) model.CityId = cities[0].Id; // Tek il varsa otomatik seç

        model.Cities = cities.Select(c => new SelectListItem(c.Name, c.Id.ToString())).ToList();
        if (model.CityId > 0)
            model.Districts = (await _locations.GetDistrictsAsync(model.CityId))
                .Select(d => new SelectListItem(d.Name, d.Id.ToString())).ToList();
        if (model.DistrictId > 0)
            model.Neighborhoods = (await _locations.GetNeighborhoodsAsync(model.DistrictId))
                .Select(n => new SelectListItem(n.Name, n.Id.ToString())).ToList();
    }
}
