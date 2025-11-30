using System;
using Dietitian.Domain.Enum;

namespace Dietitian.Web.Models
{
	public class PackageViewModel
	{
        public int Id { get; set; }
        public PaketTuru Tur { get; set; }
        public int Ay { get; set; }
        public string Ad { get; set; } = "";   
        public string Baslik { get; set; }
        public decimal Fiyat { get; set; }
        public decimal? EskiFiyat { get; set; }
    }
}

