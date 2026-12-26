using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Yakininda.Business.Services;
using Yakininda.Web.Helpers;
using Yakininda.Web.Models;

namespace Yakininda.Web.Controllers;

[Authorize]
public class ComplaintsController : Controller
{
    private readonly ComplaintService _complaints;
    private readonly UserService _users;

    public ComplaintsController(ComplaintService complaints, UserService users)
    {
        _complaints = complaints;
        _users = users;
    }

    [HttpGet]
    public async Task<IActionResult> Create(int userId, int? requestId)
    {
        var user = await _users.GetByIdAsync(userId);
        if (user == null) return NotFound();
        return View(new ComplaintViewModel
        {
            ReportedUserId = userId,
            ReportedUserName = Labels.ShortName(user.FullName),
            RequestId = requestId
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create(ComplaintViewModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await _complaints.CreateAsync(User.GetUserId(), model.ReportedUserId, model.RequestId, model.Reason);
            if (result.Success)
            {
                TempData["Success"] = "Şikâyetiniz yöneticilere iletildi. En kısa sürede incelenecek.";
                return model.RequestId.HasValue
                    ? RedirectToAction("Details", "Requests", new { id = model.RequestId })
                    : RedirectToAction("Index", "Home");
            }
            ModelState.AddModelError("", result.Error!);
        }
        return View(model);
    }
}
