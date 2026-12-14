
namespace EcobinPaymentService.Shared.DTOs.Response;

public class DevTokenResponseDto
{
    public string AccessToken { get; set; } = string.Empty;

    public string TokenType { get; set; } = "Bearer";

    public long UserId { get; set; }

    public string Role { get; set; } = string.Empty;

    public string ExpiresAt { get; set; } = string.Empty;
}
