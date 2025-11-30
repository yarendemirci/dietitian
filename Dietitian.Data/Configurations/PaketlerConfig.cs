using Dietitian.Domain.Entities;
using Dietitian.Domain.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dietitian.Data.Configurations
{
    public sealed class PaketlerConfig : IEntityTypeConfiguration<Paketler>
    {
        public void Configure(EntityTypeBuilder<Paketler> b)
        {
            b.ToTable("Paketler");
            b.HasKey(p => p.PaketId);

            b.Property(p => p.Ad)
             .IsRequired()
             .HasMaxLength(200);

            b.Property(p => p.Tur).IsRequired();
            b.Property(p => p.Ay).IsRequired();

            // Para alanları: decimal(18,2)
            b.Property(p => p.Fiyat).HasPrecision(18, 2);
            b.Property(p => p.EskiFiyat).HasPrecision(18, 2);

            // SQL Server için UTC varsayılanı
            b.Property(p => p.UpdatedAt)
             .HasDefaultValueSql("GETUTCDATE()");

            // Aynı Tür + Ay bir kez olsun
            b.HasIndex(p => new { p.Tur, p.Ay }).IsUnique();

            // İlişki (SatınAlım -> Paket)
            b.HasMany(p => p.SatinAlimlar)
             .WithOne(sa => sa.Paket!)
             .HasForeignKey(sa => sa.PaketId)
             .OnDelete(DeleteBehavior.Restrict);

            // ---- Seed (başlangıç) ----
            var id = 1;
            var seeds = new List<Paketler>();
            void Add(PaketTuru tur, int ay, string ad, decimal fiyat)
                => seeds.Add(new Paketler { PaketId = id++, Tur = tur, Ay = ay, Ad = ad, Fiyat = fiyat });

            foreach (var ay in new[] { 1, 3, 6, 12 })
            {
                Add(PaketTuru.Online, ay, $"Online Diyet {ay} Ay", ay switch { 1 => 1800, 3 => 4500, 6 => 8000, 12 => 14000, _ => 0 });
                Add(PaketTuru.YuzYuze, ay, $"Yüz Yüze Diyet {ay} Ay", ay switch { 1 => 3000, 3 => 7500, 6 => 13000, 12 => 22000, _ => 0 });
            }
            Add(PaketTuru.Detoks, 1, "Detoks Kampı 1 Ay", 4000);

            b.HasData(seeds);
        }
    }
}
