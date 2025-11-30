using System.Threading;
using System.Threading.Tasks;
using Dietitian.Domain.DTO;

namespace Dietitian.Application.Interfaces
{
    public interface ISatinAlimService
    {
        Task<int> CreateAsync(SatinAlimDto dto, CancellationToken ct = default);
    }
}