using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Yakininda.DataAccess;
using Yakininda.Entities;

namespace Yakininda.Business.Services;

public class UserService
{
    private readonly IRepository<User> _users;
    private readonly IRepository<Neighborhood> _neighborhoods;
    private readonly PasswordHasher<User> _hasher = new();

    public UserService(IRepository<User> users, IRepository<Neighborhood> neighborhoods)
    {
        _users = users;
        _neighborhoods = neighborhoods;
    }

    /// <summary>
    /// Telefonu tek biçime getirir: "0555 111 22 33", "+90 555..." → "05551112233".
    /// </summary>
    public static string NormalizePhone(string? phone)
    {
        var digits = new string((phone ?? "").Where(char.IsDigit).ToArray());
        if (digits.Length == 12 && digits.StartsWith("90")) digits = digits[2..];
        if (digits.Length == 10) digits = "0" + digits;
        return digits;
    }

    public async Task<Result<User>> RegisterAsync(string fullName, string phone, string? email, string password, int neighborhoodId)
    {
        fullName = (fullName ?? "").Trim();
        phone = NormalizePhone(phone);
        email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();

        if (fullName.Length < 3)
            return Result<User>.Fail("Lütfen adınızı ve soyadınızı yazın.");
        if (phone.Length != 11 || !phone.StartsWith('0'))
            return Result<User>.Fail("Telefon numarası 11 haneli olmalı. Örnek: 0555 111 22 33");
        if ((password ?? "").Length < 6)
            return Result<User>.Fail("Şifre en az 6 karakter olmalı.");
        if (await _neighborhoods.GetByIdAsync(neighborhoodId) == null)
            return Result<User>.Fail("Lütfen mahallenizi seçin.");
        if (await _users.Query().AnyAsync(u => u.Phone == phone))
            return Result<User>.Fail("Bu telefon numarasıyla zaten bir hesap var. Giriş yapmayı deneyin.");

        var user = new User
        {
            FullName = fullName,
            Phone = phone,
            Email = email,
            NeighborhoodId = neighborhoodId
        };
        user.PasswordHash = _hasher.HashPassword(user, password!);

        await _users.AddAsync(user);
        await _users.SaveAsync();
        return Result<User>.Ok(user);
    }

    public async Task<Result<User>> LoginAsync(string phone, string password)
    {
        phone = NormalizePhone(phone);
        var user = await _users.Query().FirstOrDefaultAsync(u => u.Phone == phone);

        if (user == null ||
            _hasher.VerifyHashedPassword(user, user.PasswordHash, password ?? "") == PasswordVerificationResult.Failed)
            return Result<User>.Fail("Telefon numarası veya şifre hatalı.");

        if (user.IsBlocked)
            return Result<User>.Fail("Hesabınız yönetici tarafından durdurulmuştur.");

        return Result<User>.Ok(user);
    }

    public Task<User?> GetByIdAsync(int id) => _users.GetByIdAsync(id);

    /// <summary>Kullanıcıyı mahalle, ilçe ve il bilgisiyle birlikte getirir.</summary>
    public Task<User?> GetWithLocationAsync(int id) =>
        _users.Query()
            .Include(u => u.Neighborhood!).ThenInclude(n => n.District!).ThenInclude(d => d.City)
            .FirstOrDefaultAsync(u => u.Id == id);

    public Task<List<User>> GetAllAsync() =>
        _users.Query()
            .Include(u => u.Neighborhood!).ThenInclude(n => n.District)
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();

    public async Task<Result> SetBlockedAsync(int userId, bool blocked, int adminId)
    {
        if (userId == adminId) return Result.Fail("Kendinizi engelleyemezsiniz.");
        var user = await _users.GetByIdAsync(userId);
        if (user == null) return Result.Fail("Kullanıcı bulunamadı.");
        user.IsBlocked = blocked;
        await _users.SaveAsync();
        return Result.Ok();
    }

    public async Task<Result> SetVerifiedAsync(int userId, bool verified)
    {
        var user = await _users.GetByIdAsync(userId);
        if (user == null) return Result.Fail("Kullanıcı bulunamadı.");
        user.IsVerified = verified;
        await _users.SaveAsync();
        return Result.Ok();
    }
}
