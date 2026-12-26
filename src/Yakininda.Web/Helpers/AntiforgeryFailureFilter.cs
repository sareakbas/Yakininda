using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Core.Infrastructure;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Yakininda.Web.Helpers;

/// <summary>
/// Formdaki güvenlik anahtarı (antiforgery token) geçersizse ASP.NET boş bir "400" sayfası döndürür;
/// tarayıcıda bu bembeyaz bir ekran olarak görünür. Bu filtre o durumu yakalar ve kullanıcıyı
/// geldiği sayfaya bir uyarı mesajıyla geri gönderir.
/// Ne zaman olur? Örn. giriş sayfası açıkken uygulama yeniden başlatılırsa, tarayıcıda "geri" gidip
/// eski bir form tekrar gönderilirse veya bu arada başka bir hesapla giriş yapılmışsa.
/// </summary>
public class AntiforgeryFailureFilter : IAlwaysRunResultFilter
{
    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is not IAntiforgeryValidationFailedResult) return;

        var http = context.HttpContext;
        var tempData = http.RequestServices.GetRequiredService<ITempDataDictionaryFactory>().GetTempData(http);
        tempData["Error"] = "Sayfanın süresi dolmuştu. Lütfen işlemi bir kez daha yapın.";
        tempData.Save(); // İstek erken kesildiği için mesajı burada elle kaydediyoruz

        // Kullanıcıyı geldiği sayfaya (yalnızca kendi sitemiz içindeyse) geri gönder
        var target = "/";
        if (Uri.TryCreate(http.Request.Headers.Referer.ToString(), UriKind.Absolute, out var referer)
            && referer.Host == http.Request.Host.Host
            && referer.PathAndQuery.StartsWith('/')
            && !referer.PathAndQuery.StartsWith("//")
            && !referer.PathAndQuery.StartsWith("/\\"))
        {
            target = referer.PathAndQuery;
        }

        context.Result = new LocalRedirectResult(target);
    }

    public void OnResultExecuted(ResultExecutedContext context) { }
}
