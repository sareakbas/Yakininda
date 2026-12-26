using System.Globalization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Yakininda.Business;
using Yakininda.Business.Services;
using Yakininda.DataAccess;
using Yakininda.Web.Helpers;

var builder = WebApplication.CreateBuilder(args);

// Tarih ve sayılar Türkçe biçimde gösterilsin (21.11.2026 gibi)
var turkish = new CultureInfo("tr-TR");
CultureInfo.DefaultThreadCurrentCulture = turkish;
CultureInfo.DefaultThreadCurrentUICulture = turkish;

// MVC + tüm POST formlarında otomatik CSRF koruması
builder.Services.AddControllersWithViews(o =>
{
    o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    o.Filters.Add<AntiforgeryFailureFilter>(); // Geçersiz form anahtarında beyaz ekran yerine uyarı
});

// --- Katmanlar ---
// appsettings.json içindeki "DatabaseProvider" değeri: "Sqlite" veya "SqlServer"
var provider = builder.Configuration["DatabaseProvider"] ?? "Sqlite";
var connectionString = builder.Configuration.GetConnectionString(provider)
    ?? throw new InvalidOperationException($"appsettings.json içinde '{provider}' bağlantı cümlesi bulunamadı.");
builder.Services.AddDataAccess(provider, connectionString);
builder.Services.AddBusiness();

// --- Giriş (çerez tabanlı) ---
// Oturum tarayıcı kapanınca biter ve uygulama her yeniden başlatıldığında önceki oturumlar geçersiz olur;
// yani uygulama açılınca her zaman giriş sayfası gelir.
var appStartedUtc = DateTimeOffset.UtcNow;
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Account/Login";
        o.AccessDeniedPath = "/";
        o.ExpireTimeSpan = TimeSpan.FromHours(8); // İşlem yapılmazsa 8 saat sonra oturum kapanır
        o.SlidingExpiration = true;
        // Her istekte: uygulama yeniden başlatıldıysa, kullanıcı engellendiyse veya silindiyse oturumu kapat
        o.Events.OnValidatePrincipal = async ctx =>
        {
            var issuedAfterAppStart = ctx.Properties.IssuedUtc is { } issued && issued >= appStartedUtc;
            var users = ctx.HttpContext.RequestServices.GetRequiredService<UserService>();
            var id = ctx.Principal?.GetUserIdOrNull();
            var user = id == null ? null : await users.GetByIdAsync(id.Value);
            if (!issuedAfterAppStart || user == null || user.IsBlocked)
            {
                ctx.RejectPrincipal();
                await ctx.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        };
    });

var app = builder.Build();

// Veritabanını oluştur ve başlangıç verilerini ekle
using (var scope = app.Services.CreateScope())
{
    // Geliştirme ortamında örnek veriler güncellendiyse veritabanı yeniden kurulur
    DatabaseInitializer.Initialize(
        scope.ServiceProvider.GetRequiredService<AppDbContext>(),
        allowReset: app.Environment.IsDevelopment());
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

// İçeriği boş hata yanıtları (404 vb.) beyaz ekran yerine anlaşılır bir sayfa göstersin
app.UseStatusCodePagesWithReExecute("/Home/Status", "?code={0}");

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");

// Geliştirme ortamında "dotnet run" deyince tarayıcı kendiliğinden açılsın.
// (dotnet watch zaten kendisi açtığı için o durumda tekrar açmıyoruz.)
if (app.Environment.IsDevelopment() && Environment.GetEnvironmentVariable("DOTNET_WATCH") != "1")
{
    app.Lifetime.ApplicationStarted.Register(() =>
    {
        var url = app.Urls.FirstOrDefault() ?? "http://localhost:5080";
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch
        {
            // Tarayıcı açılamazsa sorun değil; adres terminalde yazıyor.
        }
    });
}

app.Run();
