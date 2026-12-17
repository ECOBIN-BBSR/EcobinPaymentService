
using System.Net;
using EcobinPaymentService.Shared.Constants;
using EcobinPaymentService.Shared.DTOs.Request;
using EcobinPaymentService.Shared.DTOs.Response;
using EcobinPaymentService.Web.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcobinPaymentService.Web.Controllers;

#if DEBUG
[NonController]
[ApiController]
[Route("api/dev-auth")]
public class DevAuthController : ControllerBase
{
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IWebHostEnvironment _environment;
    private readonly IConfiguration _configuration;

    public DevAuthController(
        IJwtTokenService jwtTokenService,
        IWebHostEnvironment environment,
        IConfiguration configuration)
    {
        _jwtTokenService = jwtTokenService;
        _environment = environment;
        _configuration = configuration;
    }

    [HttpPost("token")]
    [AllowAnonymous]
    public ActionResult<DevTokenResponseDto> GenerateToken(
        [FromBody] DevTokenRequestDto request)
    {
        if (!_environment.IsDevelopment() ||
            !_configuration.GetValue<bool>("DevAuth:Enabled"))
        {
            return NotFound();
        }

        var remoteIp = HttpContext.Connection.RemoteIpAddress;

        if (remoteIp is null)
        {
            return NotFound();
        }

        if (remoteIp.IsIPv4MappedToIPv6)
        {
            remoteIp = remoteIp.MapToIPv4();
        }

        if (!IPAddress.IsLoopback(remoteIp))
        {
            return NotFound();
        }


        var identity = request.Identity.Trim().ToLowerInvariant();

        var role = identity switch
        {
            "buyer" => PaymentRoles.Buyer,
            "seller" => PaymentRoles.Seller,
            "delivery" => PaymentRoles.DeliveryService,
            _ => null
        };

        if (role is null)
        {
            return BadRequest(new
            {
                message = "Invalid development identity."
            });
        }

        long userId;

        if (role == PaymentRoles.DeliveryService)
        {
            userId = 100L;
        }
        else
        {
            if (!request.UserId.HasValue ||
                request.UserId.Value <= 0)
            {
                return BadRequest(new
                {
                    message = "A valid user ID is required."
                });
            }

            userId = request.UserId.Value;
        }


        var token = _jwtTokenService.GenerateToken(
            userId, role);

        Response.Headers["Cache-Control"] = "no-store";
        Response.Headers["Pragma"] = "no-cache";

        return Ok(token);
    }
}

#endif
