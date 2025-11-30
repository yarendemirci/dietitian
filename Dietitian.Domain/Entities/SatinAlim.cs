using System;
using Dietitian.Domain.Enum;

namespace Dietitian.Domain.Entities
{
	public class SatinAlim
	{
        public int SatinAlimId { get; set; }
        public string UserId { get; set; } = default!;
        public int PaketId { get; set; }
        public decimal PriceAtPurchase { get; set; }   
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public PaketOdemeTuru Status { get; set; } = PaketOdemeTuru.Pending;

        public Paketler? Paket { get; set; }
    }
}

