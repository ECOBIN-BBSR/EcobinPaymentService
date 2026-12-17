
using EcobinPaymentService.Service.Abstractions;
using EcobinPaymentService.Shared.Constants;
using EcobinPaymentService.Shared.DTOs.Request;
using EcobinPaymentService.Shared.DTOs.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcobinPaymentService.Web.Controllers;

[ApiController]
[Authorize]
[Route("api/payments")]
public class PaymentController : ControllerBase
{
    private readonly ICreatePaymentService _createPaymentService;
    private readonly IActivatePaymentService _activatePaymentService;
    private readonly ICompletePaymentService _completePaymentService;
    private readonly IGetPaymentByIdService _getPaymentByIdService;
    private readonly IGetMyPaymentsService _getMyPaymentsService;

    public PaymentController(
        ICreatePaymentService createPaymentService,
        IActivatePaymentService activatePaymentService,
        ICompletePaymentService completePaymentService,
        IGetPaymentByIdService getPaymentByIdService,
        IGetMyPaymentsService getMyPaymentsService)
    {
        _createPaymentService = createPaymentService;
        _activatePaymentService = activatePaymentService;
        _completePaymentService = completePaymentService;
        _getPaymentByIdService = getPaymentByIdService;
        _getMyPaymentsService = getMyPaymentsService;
    }



    // Create Payment
    [HttpPost]
    [Authorize(Roles = PaymentRoles.Seller)]
    public async Task<ActionResult<PaymentDetailsResponseDto>> Create(
        [FromBody] CreatePaymentRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!TryGetAuthenticatedUserId(out long sellerId))
        {
            return Forbid();
        }

        if (request.SellerId != sellerId)
        {
            return Forbid();
        }

        if (request.BidId == Guid.Empty)
        {
            return BadRequest(new
            {
                message = "A valid BidId is required."
            });
        }

        var payment = await _createPaymentService.HandleAsync(
            request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = payment.Id },
            payment);
    }



    // Activate Payment
    [HttpPost("{id:long}/activate")]
    [Authorize(Roles = PaymentRoles.DeliveryService)]
    public async Task<ActionResult<PaymentDetailsResponseDto>> Activate(
        long id,
        CancellationToken cancellationToken)
    {
        var payment = await _activatePaymentService.HandleAsync(
            id, cancellationToken);

        return Ok(payment);
    }

    // Complete Payment
    [HttpPost("{id:long}/complete")]
    [Authorize(Roles = PaymentRoles.DeliveryService)]
    public async Task<ActionResult<PaymentDetailsResponseDto>> Complete(
        long id,
        CancellationToken cancellationToken)
    {
        var payment = await _completePaymentService.HandleAsync(
            id, cancellationToken);

        return Ok(payment);
    }

    // Retrieve Payment by ID
    [HttpGet("{id:long}")]
    [Authorize(Roles =
        PaymentRoles.Collector + "," +
        PaymentRoles.Seller + "," +
        PaymentRoles.DeliveryService)]
    public async Task<ActionResult<PaymentDetailsResponseDto>> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        // Trusted Delivery Service access
        if (User.IsInRole(PaymentRoles.DeliveryService))
        {
            var servicePayment =
                await _getPaymentByIdService.HandleAsync(
                    id, cancellationToken);

            return Ok(servicePayment);
        }

        // Extract authenticated User ID
        if (!TryGetAuthenticatedUserId(out long userId))
        {
            return Forbid();
        }

        var payment = await _getPaymentByIdService.HandleAsync(
            id, cancellationToken);

        // Verify payment ownership
        bool isBuyer =
            User.IsInRole(PaymentRoles.Collector) &&
            payment.BuyerId == userId;

        bool isSeller =
            User.IsInRole(PaymentRoles.Seller) &&
            payment.SellerId == userId;

        if (!isBuyer && !isSeller)
        {
            return Forbid();
        }

        return Ok(payment);
    }

    // Retrieve authenticated user's payments
    [HttpGet("my")]
    [Authorize(Roles =
        PaymentRoles.Collector + "," + PaymentRoles.Seller)]
    public async Task<ActionResult<List<PaymentDetailsResponseDto>>>
        GetMyPayments(CancellationToken cancellationToken)
    {
        if (!TryGetAuthenticatedUserId(out long userId))
        {
            return Forbid();
        }

        bool isBuyer = User.IsInRole(PaymentRoles.Collector);
        bool isSeller = User.IsInRole(PaymentRoles.Seller);

        // Exactly one marketplace role is expected
        if (isBuyer == isSeller)
        {
            return Forbid();
        }

        string role = isBuyer
            ? PaymentRoles.Collector
            : PaymentRoles.Seller;

        var payments = await _getMyPaymentsService.HandleAsync(
            userId, role, cancellationToken);

        return Ok(payments);
    }

    // Extract User ID from the authenticated JWT
    private bool TryGetAuthenticatedUserId(out long userId)
    {
        var subject = User.FindFirst("sub")?.Value;

        return long.TryParse(subject, out userId)
            && userId > 0;
    }
}
