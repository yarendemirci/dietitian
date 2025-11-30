using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Dietitian.Application.Interfaces;
using Dietitian.Data;
using Dietitian.Domain.DTO;
using Microsoft.EntityFrameworkCore;

namespace Dietitian.Application.Service
{
    public sealed class PaketService : IPaketService
    {
        private readonly ApplicationDbContext _db;
        public PaketService(ApplicationDbContext db) => _db = db;

        public async Task<IReadOnlyList<PaketListDto>> GetAllAsync(CancellationToken ct = default)
            => await _db.Paketlers
                .OrderBy(p => p.Tur).ThenBy(p => p.Ay)
                .Select(p => new PaketListDto
                {
                    Id = p.PaketId,
                    Ad = p.Ad,
                    Tur = p.Tur,
                    Ay = p.Ay,
                    Fiyat = p.Fiyat,
                    EskiFiyat = p.EskiFiyat
                })
                .ToListAsync(ct);

        public async Task<PaketUpdateDto?> GetByIdAsync(int id, CancellationToken ct = default)
            => await _db.Paketlers
                .Where(p => p.PaketId == id)
                .Select(p => new PaketUpdateDto { Id = p.PaketId, Tur = p.Tur, Fiyat = p.Fiyat })
                .FirstOrDefaultAsync(ct);

        public async Task<UpdatePriceResult> UpdatePriceAsync(PaketUpdateDto dto, CancellationToken ct = default)
        {
            if (dto.Fiyat <= 0) throw new ArgumentOutOfRangeException(nameof(dto.Fiyat));

            var entity = await _db.Paketlers.FirstOrDefaultAsync(p => p.PaketId == dto.Id, ct);
            if (entity is null) return UpdatePriceResult.NotFound;
            if (entity.Tur != dto.Tur) return UpdatePriceResult.TurMismatch;

            entity.EskiFiyat = entity.Fiyat;
            entity.Fiyat = dto.Fiyat;
            entity.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
            return UpdatePriceResult.Ok;
        }
    }
}
