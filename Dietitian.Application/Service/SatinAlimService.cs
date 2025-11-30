using System.Threading;
using System.Threading.Tasks;
using Dietitian.Application.Interfaces;
using Dietitian.Data;
using Dietitian.Domain.DTO;
using Dietitian.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Dietitian.Application.Service
{
    public sealed class SatinAlimService : ISatinAlimService
    {
        private readonly ApplicationDbContext _db;
        public SatinAlimService(ApplicationDbContext db) => _db = db;

        public async Task<int> CreateAsync(SatinAlimDto dto, CancellationToken ct = default)
        {
            var paket = await _db.Paketlers.FirstOrDefaultAsync(p => p.PaketId == dto.PaketId, ct);
            if (paket is null) throw new InvalidOperationException("Paket bulunamadı.");

            var entity = new SatinAlim
            {
                PaketId = paket.PaketId,
                UserId = dto.UserId!,             // Controller token’dan set edecek
                PriceAtPurchase = paket.Fiyat     // snapshot
            };

            _db.SatinAlims.Add(entity);
            await _db.SaveChangesAsync(ct);
            return entity.SatinAlimId;
        }
    }
}
