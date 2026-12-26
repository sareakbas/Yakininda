using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Yakininda.Business;
using Yakininda.Business.Services;
using Yakininda.Web.Helpers;
using Yakininda.Web.Models;

namespace Yakininda.Web.Controllers;

/// <summary>Yönetici paneli: şikâyetler, kullanıcı onaylama/engelleme, istatistikler.</summary>
[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly UserService _users;
    private readonly ComplaintService _complaints;
    private readonly HelpRequestService _requests;

    public AdminController(UserService users, ComplaintService complaints, HelpRequestService requests)
    {
        _users = users;
        _complaints = complaints;
        _requests = requests;
    }

    public async Task<IActionResult> Index() => View(new AdminViewModel
    {
        Stats = await _requests.GetStatsAsync(),
        Complaints = await _complaints.GetAllAsync()
    });

    public async Task<IActionResult> Users() => View(await _users.GetAllAsync());

    [HttpPost]
    public async Task<IActionResult> Block(int id, bool block, string? returnTo) =>
        Done(await _users.SetBlockedAsync(id, block, User.GetUserId()),
            block ? "Kullanıcı engellendi." : "Kullanıcının engeli kaldırıldı.", returnTo);

    [HttpPost]
    public async Task<IActionResult> Verify(int id, bool verify) =>
        Done(await _users.SetVerifiedAsync(id, verify),
            verify ? "Kullanıcı onaylandı." : "Kullanıcının onayı kaldırıldı.", nameof(Users));

    [HttpPost]
    public async Task<IActionResult> Resolve(int id) =>
        Done(await _complaints.ResolveAsync(id), "Şikâyet çözüldü olarak işaretlendi.", nameof(Index));

    private IActionResult Done(Result result, string successMessage, string? returnTo)
    {
        if (result.Success) TempData["Success"] = successMessage;
        else TempData["Error"] = result.Error;
        return RedirectToAction(returnTo == nameof(Index) ? nameof(Index) : nameof(Users));
    }
}
