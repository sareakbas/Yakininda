using Microsoft.EntityFrameworkCore;
using Yakininda.DataAccess;
using Yakininda.Entities;

namespace Yakininda.Business.Services;

/// <summary>
/// Talep sahibi ile seçilen gönüllü arasındaki mesajlaşma.
/// Gizlilik için mesajlaşma ancak bir gönüllü seçildikten sonra açılır.
/// </summary>
public class MessageService
{
    private readonly IRepository<Message> _messages;
    private readonly IRepository<HelpRequest> _requests;

    public MessageService(IRepository<Message> messages, IRepository<HelpRequest> requests)
    {
        _messages = messages;
        _requests = requests;
    }

    public static bool CanChat(HelpRequest r, int userId) =>
        r.HelperId != null &&
        (r.OwnerId == userId || r.HelperId == userId) &&
        r.Status is RequestStatus.Assigned or RequestStatus.Completed;

    public Task<List<Message>> GetForRequestAsync(int requestId) =>
        _messages.Query()
            .Include(m => m.Sender)
            .Where(m => m.HelpRequestId == requestId)
            .OrderBy(m => m.SentAt)
            .ToListAsync();

    public async Task<Result> SendAsync(int requestId, int senderId, string? text)
    {
        var request = await _requests.GetByIdAsync(requestId);
        if (request == null) return Result.Fail("İlan bulunamadı.");
        if (!CanChat(request, senderId))
            return Result.Fail("Mesajlaşma, bir yardımcı seçildikten sonra açılır.");

        text = (text ?? "").Trim();
        if (text.Length == 0) return Result.Fail("Boş mesaj gönderilemez.");
        if (text.Length > 1000) return Result.Fail("Mesaj çok uzun (en fazla 1000 karakter).");

        await _messages.AddAsync(new Message { HelpRequestId = requestId, SenderId = senderId, Text = text });
        await _messages.SaveAsync();
        return Result.Ok();
    }
}
