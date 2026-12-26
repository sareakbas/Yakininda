using Microsoft.EntityFrameworkCore;
using Yakininda.DataAccess;
using Yakininda.Entities;

namespace Yakininda.Business.Services;

/// <summary>Yardım tamamlandıktan sonra tarafların birbirini puanlaması.</summary>
public class RatingService
{
    private readonly IRepository<Rating> _ratings;
    private readonly IRepository<HelpRequest> _requests;

    public RatingService(IRepository<Rating> ratings, IRepository<HelpRequest> requests)
    {
        _ratings = ratings;
        _requests = requests;
    }

    public async Task<Result> RateAsync(int requestId, int fromUserId, int score, string? comment)
    {
        var request = await _requests.GetByIdAsync(requestId);
        if (request == null) return Result.Fail("İlan bulunamadı.");
        if (request.Status != RequestStatus.Completed)
            return Result.Fail("Puanlama, yardım tamamlandıktan sonra yapılabilir.");
        if (score < 1 || score > 5)
            return Result.Fail("Lütfen 1 ile 5 arasında bir puan seçin.");

        int toUserId;
        if (request.OwnerId == fromUserId && request.HelperId.HasValue) toUserId = request.HelperId.Value;
        else if (request.HelperId == fromUserId) toUserId = request.OwnerId;
        else return Result.Fail("Bu ilanı puanlayamazsınız.");

        if (await HasRatedAsync(requestId, fromUserId))
            return Result.Fail("Bu yardım için zaten puan verdiniz.");

        await _ratings.AddAsync(new Rating
        {
            HelpRequestId = requestId,
            FromUserId = fromUserId,
            ToUserId = toUserId,
            Score = score,
            Comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim()
        });
        await _ratings.SaveAsync();
        return Result.Ok();
    }

    public Task<bool> HasRatedAsync(int requestId, int fromUserId) =>
        _ratings.Query().AnyAsync(r => r.HelpRequestId == requestId && r.FromUserId == fromUserId);

    public async Task<RatingSummary> GetSummaryAsync(int userId)
    {
        var scores = await _ratings.Query().Where(r => r.ToUserId == userId).Select(r => r.Score).ToListAsync();
        return scores.Count == 0 ? new RatingSummary(0, 0) : new RatingSummary(scores.Average(), scores.Count);
    }

    public Task<List<Rating>> GetRecentForUserAsync(int userId, int take = 10) =>
        _ratings.Query()
            .Include(r => r.FromUser)
            .Where(r => r.ToUserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .Take(take)
            .ToListAsync();
}
