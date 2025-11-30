using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Dietitian.Domain.DTO;

namespace Dietitian.Application.Interfaces
{
    public interface IPaketService
    {
        // LİSTE: PaketListDto dönecek
        Task<IReadOnlyList<PaketListDto>> GetAllAsync(CancellationToken ct = default);

        // TEK OKUMA: fiyat güncelle ekranı için
        Task<PaketUpdateDto?> GetByIdAsync(int id, CancellationToken ct = default);

        Task<UpdatePriceResult> UpdatePriceAsync(PaketUpdateDto dto, CancellationToken ct = default);
    }

    public enum UpdatePriceResult { Ok, NotFound, TurMismatch }
}
