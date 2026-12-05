
using System.ComponentModel.DataAnnotations;

namespace EcobinPaymentService.Shared.DTOs.Request;

public class CompletePaymentRequestDto
{
    [Range(typeof(decimal), "0.01", "9999999999999999.99")]
    public decimal AmountReceived { get; set; }

    [MaxLength(500)]
    public string? Remarks { get; set; }
}
