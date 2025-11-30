using System;
using Dietitian.Domain.Enum;
namespace Dietitian.Domain.Entities
{
    public class Paketler
    {
        public int PaketId { get; set; }
        public string Ad { get; set; }
        public PaketTuru Tur { get; set; }
        public int Ay { get; set; }
        public decimal Fiyat { get; set; }
        public decimal? EskiFiyat { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<SatinAlim> SatinAlimlar { get; set; } = new List<SatinAlim>();
    }
}

