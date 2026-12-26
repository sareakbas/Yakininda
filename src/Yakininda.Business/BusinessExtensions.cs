using Microsoft.Extensions.DependencyInjection;
using Yakininda.Business.Services;

namespace Yakininda.Business;

public static class BusinessExtensions
{
    /// <summary>İş katmanındaki tüm servisleri uygulamaya ekler.</summary>
    public static IServiceCollection AddBusiness(this IServiceCollection services)
    {
        services.AddScoped<UserService>();
        services.AddScoped<LocationService>();
        services.AddScoped<HelpRequestService>();
        services.AddScoped<MessageService>();
        services.AddScoped<RatingService>();
        services.AddScoped<ComplaintService>();
        return services;
    }
}
