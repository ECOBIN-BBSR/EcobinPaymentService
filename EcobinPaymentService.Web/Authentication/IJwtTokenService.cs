
using EcobinPaymentService.Shared.DTOs.Response;

namespace EcobinPaymentService.Web.Authentication;

public interface IJwtTokenService
{
    DevTokenResponseDto GenerateToken(
        long userId,
        string role);
}
