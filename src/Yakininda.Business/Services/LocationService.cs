using Microsoft.EntityFrameworkCore;
using Yakininda.DataAccess;
using Yakininda.Entities;

namespace Yakininda.Business.Services;

/// <summary>İl / ilçe / mahalle listeleri (kayıt formundaki açılır menüler için).</summary>
public class LocationService
{
    private readonly IRepository<City> _cities;
    private readonly IRepository<District> _districts;
    private readonly IRepository<Neighborhood> _neighborhoods;

    public LocationService(IRepository<City> cities, IRepository<District> districts, IRepository<Neighborhood> neighborhoods)
    {
        _cities = cities;
        _districts = districts;
        _neighborhoods = neighborhoods;
    }

    public Task<List<City>> GetCitiesAsync() =>
        _cities.Query().OrderBy(c => c.Name).ToListAsync();

    public Task<List<District>> GetDistrictsAsync(int cityId) =>
        _districts.Query().Where(d => d.CityId == cityId).OrderBy(d => d.Name).ToListAsync();

    public Task<List<Neighborhood>> GetNeighborhoodsAsync(int districtId) =>
        _neighborhoods.Query().Where(n => n.DistrictId == districtId).OrderBy(n => n.Name).ToListAsync();
}
