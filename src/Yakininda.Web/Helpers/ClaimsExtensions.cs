using System.Security.Claims;

namespace Yakininda.Web.Helpers;

public static class ClaimsExtensions
{
    /// <summary>Giriş yapmış kullanıcının Id'si.</summary>
    public static int GetUserId(this ClaimsPrincipal user) =>
        user.GetUserIdOrNull() ?? throw new InvalidOperationException("Kullanıcı giriş yapmamış.");

    public static int? GetUserIdOrNull(this ClaimsPrincipal user) =>
        int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
}
