using Microsoft.EntityFrameworkCore;
using Yakininda.Entities;

namespace Yakininda.DataAccess;

/// <summary>
/// Veritabanı bağlantısı. Her DbSet bir tabloya karşılık gelir.
/// SQLite ve SQL Server için aynı sınıf kullanılır.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<City> Cities => Set<City>();
    public DbSet<District> Districts => Set<District>();
    public DbSet<Neighborhood> Neighborhoods => Set<Neighborhood>();
    public DbSet<User> Users => Set<User>();
    public DbSet<HelpRequest> HelpRequests => Set<HelpRequest>();
    public DbSet<HelpOffer> HelpOffers => Set<HelpOffer>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<Rating> Ratings => Set<Rating>();
    public DbSet<Complaint> Complaints => Set<Complaint>();
    public DbSet<SeedInfo> SeedInfos => Set<SeedInfo>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        // --- Konum ---
        b.Entity<City>().Property(x => x.Name).HasMaxLength(50).IsRequired();
        b.Entity<District>().Property(x => x.Name).HasMaxLength(50).IsRequired();
        b.Entity<Neighborhood>().Property(x => x.Name).HasMaxLength(80).IsRequired();

        // --- Kullanıcı ---
        b.Entity<User>(e =>
        {
            e.Property(x => x.FullName).HasMaxLength(100).IsRequired();
            e.Property(x => x.Phone).HasMaxLength(11).IsRequired();
            e.Property(x => x.Email).HasMaxLength(150);
            e.HasIndex(x => x.Phone).IsUnique(); // Aynı telefonla iki hesap açılamaz
        });

        // --- Yardım talebi ---
        b.Entity<HelpRequest>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(100).IsRequired();
            e.Property(x => x.Description).HasMaxLength(1000);
            // User tablosuna iki ayrı bağlantı olduğu için açıkça belirtiyoruz
            e.HasOne(x => x.Owner).WithMany().HasForeignKey(x => x.OwnerId);
            e.HasOne(x => x.Helper).WithMany().HasForeignKey(x => x.HelperId);
            e.HasIndex(x => new { x.Status, x.NeighborhoodId });
        });

        b.Entity<HelpOffer>().Property(x => x.Note).HasMaxLength(300);
        b.Entity<Message>().Property(x => x.Text).HasMaxLength(1000).IsRequired();

        b.Entity<Rating>(e =>
        {
            e.Property(x => x.Comment).HasMaxLength(500);
            e.HasOne(x => x.FromUser).WithMany().HasForeignKey(x => x.FromUserId);
            e.HasOne(x => x.ToUser).WithMany().HasForeignKey(x => x.ToUserId);
            // Bir kişi aynı talep için yalnızca bir kez puan verebilir
            e.HasIndex(x => new { x.HelpRequestId, x.FromUserId }).IsUnique();
        });

        b.Entity<Complaint>(e =>
        {
            e.Property(x => x.Reason).HasMaxLength(1000).IsRequired();
            e.HasOne(x => x.Reporter).WithMany().HasForeignKey(x => x.ReporterId);
            e.HasOne(x => x.ReportedUser).WithMany().HasForeignKey(x => x.ReportedUserId);
        });

        // Silme işlemleri zincirleme (cascade) olmasın.
        // SQL Server, aynı tabloya birden fazla cascade yolunu kabul etmez.
        foreach (var fk in b.Model.GetEntityTypes().SelectMany(t => t.GetForeignKeys()))
            fk.DeleteBehavior = DeleteBehavior.Restrict;
    }
}
