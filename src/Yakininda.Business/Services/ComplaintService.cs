using Microsoft.EntityFrameworkCore;
using Yakininda.DataAccess;
using Yakininda.Entities;

namespace Yakininda.Business.Services;

public class ComplaintService
{
    private readonly IRepository<Complaint> _complaints;
    private readonly IRepository<User> _users;

    public ComplaintService(IRepository<Complaint> complaints, IRepository<User> users)
    {
        _complaints = complaints;
        _users = users;
    }

    public async Task<Result> CreateAsync(int reporterId, int reportedUserId, int? requestId, string? reason)
    {
        if (reporterId == reportedUserId) return Result.Fail("Kendinizi şikâyet edemezsiniz.");
        if (await _users.GetByIdAsync(reportedUserId) == null) return Result.Fail("Kullanıcı bulunamadı.");

        reason = (reason ?? "").Trim();
        if (reason.Length < 5) return Result.Fail("Lütfen şikâyetinizi birkaç kelimeyle açıklayın.");

        await _complaints.AddAsync(new Complaint
        {
            ReporterId = reporterId,
            ReportedUserId = reportedUserId,
            HelpRequestId = requestId,
            Reason = reason
        });
        await _complaints.SaveAsync();
        return Result.Ok();
    }

    /// <summary>Yönetici paneli için: önce çözülmemiş şikâyetler.</summary>
    public Task<List<Complaint>> GetAllAsync() =>
        _complaints.Query()
            .Include(c => c.Reporter)
            .Include(c => c.ReportedUser)
            .OrderBy(c => c.IsResolved)
            .ThenByDescending(c => c.CreatedAt)
            .ToListAsync();

    public async Task<Result> ResolveAsync(int complaintId)
    {
        var c = await _complaints.GetByIdAsync(complaintId);
        if (c == null) return Result.Fail("Şikâyet bulunamadı.");
        c.IsResolved = true;
        await _complaints.SaveAsync();
        return Result.Ok();
    }
}
