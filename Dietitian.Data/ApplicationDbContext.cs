// Dietitian.Data/ApplicationDbContext.cs
using Dietitian.Domain;
using Dietitian.Domain.Entities;
using Dietitian.Domain.Enum;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Paketler> Paketlers => Set<Paketler>();
    public DbSet<SatinAlim> SatinAlims => Set<SatinAlim>();

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        // ---- User
        b.Entity<User>(e =>
        {
            e.HasKey(u => u.UserId);
            e.Property(u => u.FullName).HasMaxLength(200);
            e.Property(u => u.Email).HasMaxLength(256);
            e.HasIndex(u => u.Email).IsUnique(); // aynı e-posta yalnızca bir kullanıcı
        });

        // ---- Paketler
        b.Entity<Paketler>(e =>
        {
            e.HasKey(p => p.PaketId);

            e.Property(p => p.Ad).IsRequired().HasMaxLength(200);
            e.Property(p => p.Tur).IsRequired();
            e.Property(p => p.Ay).IsRequired();

            // Para alanları
            e.Property(p => p.Fiyat).HasPrecision(18, 2);
            e.Property(p => p.EskiFiyat).HasPrecision(18, 2);

            // UpdatedAt DB tarafında UTC default
            e.Property(p => p.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

            // Aynı Tür + Ay bir kez
            e.HasIndex(p => new { p.Tur, p.Ay }).IsUnique();
        });

        // ---- SatinAlim
        b.Entity<SatinAlim>(e =>
        {
            e.Property(sa => sa.PriceAtPurchase).HasPrecision(18, 2);

            e.HasOne(sa => sa.Paket)
             .WithMany(p => p.SatinAlimlar)
             .HasForeignKey(sa => sa.PaketId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ---- Seed: Online & YüzYüze 1/3/6/12; Detoks 1
        int id = 1;
        var seeds = new List<Paketler>();
        void Add(PaketTuru tur, int ay, string ad, decimal fiyat)
            => seeds.Add(new Paketler
            {
                PaketId = id++,
                Tur = tur,
                Ay = ay,
                Ad = ad,
                Fiyat = fiyat,
                // UpdatedAt migration’da sabitlenecek (tasarım zamanı)
                UpdatedAt = DateTime.UtcNow
            });

        foreach (var ay in new[] { 1, 3, 6, 12 })
        {
            Add(PaketTuru.Online, ay, $"Online Diyet {ay} Ay", ay switch { 1 => 1800, 3 => 4500, 6 => 8000, 12 => 14000, _ => 0 });
            Add(PaketTuru.YuzYuze, ay, $"Yüz Yüze Diyet {ay} Ay", ay switch { 1 => 3000, 3 => 7500, 6 => 13000, 12 => 22000, _ => 0 });
        }
        Add(PaketTuru.Detoks, 1, "Detoks Kampı 1 Ay", 4000);

        b.Entity<Paketler>().HasData(seeds);
    }
}
