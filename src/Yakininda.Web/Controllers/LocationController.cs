using Microsoft.AspNetCore.Mvc;
using Yakininda.Business.Services;

namespace Yakininda.Web.Controllers;

/// <summary>Kayıt formundaki il → ilçe → mahalle menülerini doldurmak için JSON verir.</summary>
public class LocationController : Controller
{
    private readonly LocationService _locations;

    public LocationController(LocationService locations) => _locations = locations;

    public async Task<IActionResult> Districts(int id) =>
        Json((await _locations.GetDistrictsAsync(id)).Select(d => new { id = d.Id, name = d.Name }));

    public async Task<IActionResult> Neighborhoods(int id) =>
        Json((await _locations.GetNeighborhoodsAsync(id)).Select(n => new { id = n.Id, name = n.Name }));
}
