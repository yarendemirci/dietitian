using System;
using Dietitian.Domain.Enum;

namespace Dietitian.Domain.DTO
{
	public class PaketUpdateDto
	{
        public int Id { get; set; }
        public PaketTuru Tur { get; set; }
        public decimal Fiyat { get; set; }
    }
}

