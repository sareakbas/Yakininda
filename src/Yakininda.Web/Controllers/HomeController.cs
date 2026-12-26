using Microsoft.AspNetCore.Mvc;
using Yakininda.Business.Services;
using Yakininda.Entities;
using Yakininda.Web.Helpers;
using Yakininda.Web.Models;

namespace Yakininda.Web.Controllers;

public class HomeController : Controller
{
    private readonly HelpRequestService _requests;
    private readonly UserService _users;

    public HomeController(HelpRequestService requests, UserService users)
    {
        _requests = requests;
        _users = users;
    }

    /// <summary>
    /// Ana sayfa = ilan vitrini. Giriş yapılmamışsa giriş sayfasına yönlendirir.
    /// scope: "mahalle" | "ilce" (varsayılan) | "sehir"
    /// </summary>
    public async Task<IActionResult> Index(string? scope, RequestCategory? category, string? q)
    {
        if (User.Identity?.IsAuthenticated != true)
            return RedirectToAction("Login", "Account");

        var listingScope = scope switch
        {
            "mahalle" => ListingScope.Neighborhood,
            "sehir" => ListingScope.City,
            _ => ListingScope.District
        };

        var me = await _users.GetWithLocationAsync(User.GetUserId());

        return View(new HomeViewModel
        {
            FirstName = Labels.FirstName(me!.FullName),
            Listings = await _requests.GetListingsAsync(me.Id, listingScope, category, q),
            Scope = listingScope,
            Category = category,
            Search = q?.Trim(),
            NeighborhoodName = me.Neighborhood!.Name,
            DistrictName = me.Neighborhood.District!.Name,
            CityName = me.Neighborhood.District.City!.Name
        });
    }

    public IActionResult Error() => View();

    /// <summary>404 gibi hata kodları için gösterilen sayfa.</summary>
    public IActionResult Status(int code)
    {
        ViewData["Code"] = code;
        return View();
    }
}
