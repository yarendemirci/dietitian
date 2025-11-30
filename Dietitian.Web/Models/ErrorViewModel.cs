using System;
namespace Dietitian.Web.Models
{
	public class ErrorViewModel
	{
        public string? RequestId { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

    }
}

