using Microsoft.EntityFrameworkCore;
using Yakininda.DataAccess;
using Yakininda.Entities;

namespace Yakininda.Business.Services;

/// <summary>İlan vitrininde ne kadar geniş bir alana bakılacağı.</summary>
public enum ListingScope
{
    Neighborhood, // Mahallem
    District,     // İlçem
    City          // Tüm şehir
}

/// <summary>
/// Yardım taleplerinin tüm akışı:
/// talep aç → gönüllüler teklif verir → sahibi birini seçer → yardım tamamlanır.
/// </summary>
public class HelpRequestService
{
    private readonly IRepository<HelpRequest> _requests;
    private readonly IRepository<HelpOffer> _offers;
    private readonly IRepository<User> _users;

    public HelpRequestService(IRepository<HelpRequest> requests, IRepository<HelpOffer> offers, IRepository<User> users)
    {
        _requests = requests;
        _offers = offers;
        _users = users;
    }

    // ---------------------------------------------------------------- Okuma

    public Task<HelpRequest?> GetDetailsAsync(int id) =>
        _requests.Query()
            .Include(r => r.Owner)
            .Include(r => r.Helper)
            .Include(r => r.Neighborhood!).ThenInclude(n => n.District)
            .Include(r => r.Offers).ThenInclude(o => o.Helper)
            .FirstOrDefaultAsync(r => r.Id == id);

    /// <summary>
    /// Ana sayfadaki ilan vitrini: kullanıcının mahallesindeki, ilçesindeki veya şehrindeki açık ilanlar.
    /// Kendi ilanları ve engellenmiş kişilerin ilanları gösterilmez.
    /// </summary>
    public async Task<List<HelpRequest>> GetListingsAsync(int userId, ListingScope scope, RequestCategory? category, string? search)
    {
        var me = await _users.Query()
            .Include(u => u.Neighborhood!).ThenInclude(n => n.District)
            .FirstAsync(u => u.Id == userId);

        var query = _requests.Query()
            .Include(r => r.Owner)
            .Include(r => r.Neighborhood!).ThenInclude(n => n.District)
            .Include(r => r.Offers)
            .Where(r => r.Status == RequestStatus.Open && r.OwnerId != userId && !r.Owner!.IsBlocked);

        switch (scope)
        {
            case ListingScope.Neighborhood:
                query = query.Where(r => r.NeighborhoodId == me.NeighborhoodId);
                break;
            case ListingScope.District:
                var districtId = me.Neighborhood!.DistrictId;
                query = query.Where(r => r.Neighborhood!.DistrictId == districtId);
                break;
            case ListingScope.City:
                var cityId = me.Neighborhood!.District!.CityId;
                query = query.Where(r => r.Neighborhood!.District!.CityId == cityId);
                break;
        }

        if (category.HasValue)
            query = query.Where(r => r.Category == category.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(r => EF.Functions.Like(r.Title, pattern) || EF.Functions.Like(r.Description, pattern));
        }

        // Acil ilanlar her zaman en üstte, sonra en yeniler
        return await query.OrderByDescending(r => r.IsUrgent).ThenByDescending(r => r.CreatedAt).ToListAsync();
    }

    /// <summary>Kullanıcının kendi açtığı talepler.</summary>
    public Task<List<HelpRequest>> GetMyRequestsAsync(int ownerId) =>
        _requests.Query()
            .Include(r => r.Helper)
            .Include(r => r.Neighborhood)
            .Include(r => r.Offers)
            .Where(r => r.OwnerId == ownerId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

    /// <summary>Kullanıcının yardım ettiği veya yardım teklif ettiği talepler.</summary>
    public Task<List<HelpRequest>> GetHelpingAsync(int helperId) =>
        _requests.Query()
            .Include(r => r.Owner)
            .Include(r => r.Neighborhood)
            .Include(r => r.Offers)
            .Where(r => r.HelperId == helperId ||
                        r.Offers.Any(o => o.HelperId == helperId && o.Status == OfferStatus.Pending))
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

    public Task<int> CountCompletedHelpsAsync(int helperId) =>
        _requests.Query().CountAsync(r => r.HelperId == helperId && r.Status == RequestStatus.Completed);

    public async Task<SiteStats> GetStatsAsync() => new(
        await _users.Query().CountAsync(u => u.Role == UserRole.User),
        await _requests.Query().CountAsync(),
        await _requests.Query().CountAsync(r => r.Status == RequestStatus.Completed));

    // ---------------------------------------------------------------- Talep sahibi işlemleri

    public async Task<Result<HelpRequest>> CreateAsync(int ownerId, RequestCategory category, string title, string? description, DateTime? neededBy, bool isUrgent = false)
    {
        var owner = await _users.GetByIdAsync(ownerId);
        if (owner == null || owner.IsBlocked)
            return Result<HelpRequest>.Fail("İlan verme yetkiniz yok.");

        title = (title ?? "").Trim();
        if (title.Length < 3)
            return Result<HelpRequest>.Fail("Lütfen ne istediğinizi kısaca yazın.");
        if (neededBy.HasValue && neededBy.Value.Date < DateTime.Today)
            return Result<HelpRequest>.Fail("Geçmiş bir tarih seçtiniz. Lütfen bugünü veya ileri bir günü seçin.");

        var request = new HelpRequest
        {
            OwnerId = ownerId,
            Category = category,
            Title = title,
            Description = (description ?? "").Trim(),
            NeededBy = neededBy?.Date,
            IsUrgent = isUrgent,
            NeighborhoodId = owner.NeighborhoodId, // Talep, sahibinin mahallesinde görünür
            Status = RequestStatus.Open
        };

        await _requests.AddAsync(request);
        await _requests.SaveAsync();
        return Result<HelpRequest>.Ok(request);
    }

    /// <summary>Talep sahibi, teklif veren gönüllülerden birini seçer.</summary>
    public async Task<Result> AcceptOfferAsync(int requestId, int offerId, int ownerId)
    {
        var request = await _requests.Query().Include(r => r.Offers).FirstOrDefaultAsync(r => r.Id == requestId);
        if (request == null || request.OwnerId != ownerId)
            return Result.Fail("İlan bulunamadı.");
        if (request.Status != RequestStatus.Open)
            return Result.Fail("Bu ilan için zaten bir yardımcı seçilmiş.");

        var offer = request.Offers.FirstOrDefault(o => o.Id == offerId && o.Status == OfferStatus.Pending);
        if (offer == null)
            return Result.Fail("Bu teklif artık geçerli değil.");

        offer.Status = OfferStatus.Accepted;
        request.HelperId = offer.HelperId;
        request.Status = RequestStatus.Assigned;
        request.AssignedAt = DateTime.Now;

        // Diğer bekleyen teklifler reddedilir
        foreach (var other in request.Offers.Where(o => o.Id != offerId && o.Status == OfferStatus.Pending))
            other.Status = OfferStatus.Rejected;

        await _requests.SaveAsync();
        return Result.Ok();
    }

    /// <summary>Talep sahibi yardımı aldığını onaylar.</summary>
    public async Task<Result> CompleteAsync(int requestId, int ownerId)
    {
        var request = await _requests.GetByIdAsync(requestId);
        if (request == null || request.OwnerId != ownerId)
            return Result.Fail("İlan bulunamadı.");
        if (request.Status != RequestStatus.Assigned)
            return Result.Fail("Yalnızca bir yardımcı seçilmiş ilanlar tamamlanabilir.");

        request.Status = RequestStatus.Completed;
        request.CompletedAt = DateTime.Now;
        await _requests.SaveAsync();
        return Result.Ok();
    }

    public async Task<Result> CancelAsync(int requestId, int ownerId)
    {
        var request = await _requests.Query().Include(r => r.Offers).FirstOrDefaultAsync(r => r.Id == requestId);
        if (request == null || request.OwnerId != ownerId)
            return Result.Fail("İlan bulunamadı.");
        if (request.Status is RequestStatus.Completed or RequestStatus.Cancelled)
            return Result.Fail("Bu ilan zaten kapanmış.");

        request.Status = RequestStatus.Cancelled;
        foreach (var o in request.Offers.Where(o => o.Status == OfferStatus.Pending))
            o.Status = OfferStatus.Rejected;

        await _requests.SaveAsync();
        return Result.Ok();
    }

    // ---------------------------------------------------------------- Gönüllü işlemleri

    public async Task<Result> OfferHelpAsync(int requestId, int helperId, string? note)
    {
        var request = await _requests.Query().Include(r => r.Offers).FirstOrDefaultAsync(r => r.Id == requestId);
        var helper = await _users.GetByIdAsync(helperId);

        if (request == null) return Result.Fail("İlan bulunamadı.");
        if (helper == null || helper.IsBlocked) return Result.Fail("Yardım teklif etme yetkiniz yok.");
        if (request.OwnerId == helperId) return Result.Fail("Kendi ilanınıza yardım teklif edemezsiniz.");
        if (request.Status != RequestStatus.Open) return Result.Fail("Bu ilan artık yardım beklemiyor.");
        if (request.Offers.Any(o => o.HelperId == helperId && o.Status == OfferStatus.Pending))
            return Result.Fail("Bu ilana zaten yardım teklif ettiniz.");

        await _offers.AddAsync(new HelpOffer
        {
            HelpRequestId = requestId,
            HelperId = helperId,
            Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim()
        });
        await _offers.SaveAsync();
        return Result.Ok();
    }

    /// <summary>Gönüllü, henüz seçilmeden teklifini geri çeker.</summary>
    public async Task<Result> WithdrawOfferAsync(int requestId, int helperId)
    {
        var offer = await _offers.Query()
            .FirstOrDefaultAsync(o => o.HelpRequestId == requestId && o.HelperId == helperId && o.Status == OfferStatus.Pending);
        if (offer == null) return Result.Fail("Geri çekilecek bir teklifiniz yok.");

        offer.Status = OfferStatus.Withdrawn;
        await _offers.SaveAsync();
        return Result.Ok();
    }

    /// <summary>Seçilen gönüllü vazgeçer; talep yeniden "yardım bekliyor" olur.</summary>
    public async Task<Result> QuitAsync(int requestId, int helperId)
    {
        var request = await _requests.Query().Include(r => r.Offers).FirstOrDefaultAsync(r => r.Id == requestId);
        if (request == null || request.HelperId != helperId || request.Status != RequestStatus.Assigned)
            return Result.Fail("Bu ilanda yardımcı olarak görünmüyorsunuz.");

        var accepted = request.Offers.FirstOrDefault(o => o.HelperId == helperId && o.Status == OfferStatus.Accepted);
        if (accepted != null) accepted.Status = OfferStatus.Withdrawn;

        request.HelperId = null;
        request.AssignedAt = null;
        request.Status = RequestStatus.Open;
        await _requests.SaveAsync();
        return Result.Ok();
    }
}
