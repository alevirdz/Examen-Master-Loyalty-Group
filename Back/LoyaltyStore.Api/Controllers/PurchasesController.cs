using LoyaltyStore.Api.Security;
using LoyaltyStore.Business.Customers;
using LoyaltyStore.Business.Purchases;
using LoyaltyStore.Entities.Customers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoyaltyStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = nameof(CustomerRole.Customer))]
public class PurchasesController : ControllerBase
{
    private readonly IPurchaseService _purchaseService;
    private readonly ICustomerService _customerService;

    public PurchasesController(IPurchaseService purchaseService, ICustomerService customerService)
    {
        _purchaseService = purchaseService;
        _customerService = customerService;
    }

    [HttpGet]
    public Task<IReadOnlyList<CustomerArticleResponse>> GetMyPurchases(CancellationToken cancellationToken)
    {
        return _customerService.GetPurchasedArticlesAsync(GetAuthenticatedCustomerId(), cancellationToken);
    }

    [HttpPost]
    public async Task<IActionResult> PurchaseArticles(PurchaseRequest request, CancellationToken cancellationToken)
    {
        await _purchaseService.PurchaseArticlesAsync(GetAuthenticatedCustomerId(), request, cancellationToken);

        return StatusCode(StatusCodes.Status201Created);
    }

    private Guid GetAuthenticatedCustomerId()
    {
        return Guid.Parse(User.FindFirst(JwtClaimNames.CustomerId)!.Value);
    }
}
