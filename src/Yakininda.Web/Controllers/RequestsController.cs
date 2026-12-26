using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Yakininda.Business;
using Yakininda.Business.Services;
using Yakininda.Entities;
using Yakininda.Web.Helpers;
using Yakininda.Web.Models;

namespace Yakininda.Web.Controllers;

[Authorize]
public class RequestsController : Controller
{
    private readonly HelpRequestService _requests;
    private readonly MessageService _messages;
    private readonly RatingService _ratings;
    private readonly UserService _users;

    public RequestsController(HelpRequestService requests, MessageService messages, RatingService ratings, UserService users)
    {
        _requests = requests;
        _messages = messages;
        _ratings = ratings;
        _users = users;
    }

    private int Me => User.GetUserId();

    // ------------------------------------------------------------ Yeni talep

    [HttpGet]
    public IActionResult Create() => View(new CreateRequestViewModel());

    [HttpPost]
    public async Task<IActionResult> Create(CreateRequestViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _requests.CreateAsync(Me, model.Category!.Value, model.Title, model.Description, model.NeededBy, model.IsUrgent);
        if (!result.Success)
        {
            ModelState.AddModelError("", result.Error!);
            return View(model);
        }

        TempData["Success"] = "İlanınız yayınlandı! Yakınınızdaki gönüllüler artık görebilir.";
        return RedirectToAction(nameof(Details), new { id = result.Value!.Id });
    }

    // ------------------------------------------------------------ Listeler

    /// <summary>Eski adres: artık ilanlar ana sayfada listeleniyor.</summary>
    public IActionResult Nearby() => RedirectToAction("Index", "Home");

    public async Task<IActionResult> Mine()
    {
        var all = await _requests.GetMyRequestsAsync(Me);
        return View("List", new RequestListViewModel
        {
            Title = "İlanlarım",
            EmptyText = "Henüz bir ilan vermediniz.",
            Active = all.Where(r => r.Status is RequestStatus.Open or RequestStatus.Assigned).ToList(),
            Past = all.Where(r => r.Status is RequestStatus.Completed or RequestStatus.Cancelled).ToList()
        });
    }

    public async Task<IActionResult> Helping()
    {
        var all = await _requests.GetHelpingAsync(Me);
        return View("List", new RequestListViewModel
        {
            Title = "Yardımlarım",
            EmptyText = "Henüz hiçbir ilana “Yardımcı olabilirim” demediniz.",
            Active = all.Where(r => r.Status is RequestStatus.Open or RequestStatus.Assigned).ToList(),
            Past = all.Where(r => r.Status is RequestStatus.Completed or RequestStatus.Cancelled).ToList()
        });
    }

    // ------------------------------------------------------------ Ayrıntı sayfası

    public async Task<IActionResult> Details(int id)
    {
        var request = await _requests.GetDetailsAsync(id);
        if (request == null) return NotFound();

        var me = Me;
        var involved = request.OwnerId == me || request.HelperId == me || request.Offers.Any(o => o.HelperId == me);

        // Açık talepleri herkes görebilir; diğerlerini yalnızca ilgili kişiler ve yönetici görebilir.
        if (request.Status != RequestStatus.Open && !involved && !User.IsInRole(nameof(UserRole.Admin)))
        {
            TempData["Error"] = "Bu ilan artık yardım beklemiyor.";
            return RedirectToAction("Index", "Home");
        }

        var model = new RequestDetailsViewModel
        {
            Request = request,
            CurrentUserId = me,
            CanChat = MessageService.CanChat(request, me)
        };
        if (model.CanChat) model.Messages = await _messages.GetForRequestAsync(id);
        model.CanRate = request.Status == RequestStatus.Completed
                        && (model.IsOwner || model.IsHelper)
                        && !await _ratings.HasRatedAsync(id, me);

        // Sayfada görünen kişilerin puanları
        var userIds = new HashSet<int> { request.OwnerId };
        if (request.HelperId.HasValue) userIds.Add(request.HelperId.Value);
        foreach (var o in request.Offers) userIds.Add(o.HelperId);
        foreach (var uid in userIds) model.Ratings[uid] = await _ratings.GetSummaryAsync(uid);

        return View(model);
    }

    // ------------------------------------------------------------ İşlemler (formlardan POST)

    /// <summary>
    /// "Yardımcı olabilirim" düğmesi. Ana sayfadaki karttan basılırsa returnUrl ile aynı sayfaya döner.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Offer(int id, string? note, string? returnUrl)
    {
        var result = await _requests.OfferHelpAsync(id, Me, note);
        if (!Url.IsLocalUrl(returnUrl))
            return Back(id, result, "Teşekkürler! Teklifiniz iletildi. İlan sahibi sizi seçerse burada göreceksiniz.");

        if (result.Success) TempData["Success"] = "Teşekkürler! Teklifiniz iletildi. İlan sahibi kabul ederse “Yardımlarım” sayfasında göreceksiniz.";
        else TempData["Error"] = result.Error;
        return Redirect(returnUrl!);
    }

    [HttpPost]
    public async Task<IActionResult> WithdrawOffer(int id) =>
        Back(id, await _requests.WithdrawOfferAsync(id, Me), "Teklifiniz geri çekildi.");

    [HttpPost]
    public async Task<IActionResult> AcceptOffer(int id, int offerId) =>
        Back(id, await _requests.AcceptOfferAsync(id, offerId, Me),
            "Yardımcınızı seçtiniz. Artık telefonla arayabilir veya mesaj yazabilirsiniz.");

    [HttpPost]
    public async Task<IActionResult> Complete(int id) =>
        Back(id, await _requests.CompleteAsync(id, Me),
            "Ne güzel! Yardım tamamlandı. Lütfen yardımcınızı puanlayın.");

    [HttpPost]
    public async Task<IActionResult> Cancel(int id) =>
        Back(id, await _requests.CancelAsync(id, Me), "İlanınız kaldırıldı.");

    [HttpPost]
    public async Task<IActionResult> Quit(int id) =>
        Back(id, await _requests.QuitAsync(id, Me), "Bu yardımdan vazgeçtiniz. İlan yeniden yayında.");

    [HttpPost]
    public async Task<IActionResult> SendMessage(int id, string? text)
    {
        var result = await _messages.SendAsync(id, Me, text);
        if (!result.Success) TempData["Error"] = result.Error;
        return RedirectToAction(nameof(Details), null, new { id }, "mesajlar");
    }

    [HttpPost]
    public async Task<IActionResult> Rate(int id, int score, string? comment) =>
        Back(id, await _ratings.RateAsync(id, Me, score, comment), "Puanınız kaydedildi. Teşekkür ederiz!");

    /// <summary>İşlem sonucunu mesaj olarak gösterip ayrıntı sayfasına döner.</summary>
    private IActionResult Back(int id, Result result, string successMessage)
    {
        if (result.Success) TempData["Success"] = successMessage;
        else TempData["Error"] = result.Error;
        return RedirectToAction(nameof(Details), new { id });
    }
}
