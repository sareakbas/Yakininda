using Microsoft.EntityFrameworkCore;

namespace Yakininda.DataAccess;

/// <summary>
/// Tüm tablolar için ortak veri erişim işlemleri.
/// İş katmanı (Business) veritabanına yalnızca bu arayüz üzerinden ulaşır.
/// </summary>
public interface IRepository<T> where T : class
{
    /// <summary>Sorgu yazmak için başlangıç noktası (Where, Include, OrderBy eklenebilir).</summary>
    IQueryable<T> Query();
    Task<T?> GetByIdAsync(int id);
    Task AddAsync(T entity);
    void Remove(T entity);

    /// <summary>
    /// Bekleyen tüm değişiklikleri veritabanına yazar.
    /// Not: Bir istek içindeki tüm repository'ler aynı AppDbContext'i paylaşır,
    /// yani tek bir SaveAsync çağrısı hepsini birlikte kaydeder.
    /// </summary>
    Task SaveAsync();
}

public class Repository<T> : IRepository<T> where T : class
{
    private readonly AppDbContext _db;

    public Repository(AppDbContext db) => _db = db;

    public IQueryable<T> Query() => _db.Set<T>();
    public async Task<T?> GetByIdAsync(int id) => await _db.Set<T>().FindAsync(id);
    public async Task AddAsync(T entity) => await _db.Set<T>().AddAsync(entity);
    public void Remove(T entity) => _db.Set<T>().Remove(entity);
    public Task SaveAsync() => _db.SaveChangesAsync();
}
