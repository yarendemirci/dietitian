using System;
using Dietitian.Domain.Enum;

namespace Dietitian.Domain.DTO
{
	public class PaketListDto
	{
        public int Id { get; set; }          // PaketId
        public string Ad { get; set; } = "";
        public PaketTuru Tur { get; set; }
        public int Ay { get; set; }
        public decimal Fiyat { get; set; }
        public decimal? EskiFiyat { get; set; }
    }
}

