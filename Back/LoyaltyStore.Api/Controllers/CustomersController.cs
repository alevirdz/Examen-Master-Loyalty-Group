using LoyaltyStore.Business.Customers;
using LoyaltyStore.Entities.Customers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoyaltyStore.Api.Controllers;

[Authorize(Roles = nameof(CustomerRole.Administrator))]
public class CustomersController : CrudController<CreateCustomerRequest, UpdateCustomerRequest, CustomerResponse>
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService) : base(customerService)
    {
        _customerService = customerService;
    }

    [HttpGet("{id:guid}/articles")]
    public Task<IReadOnlyList<CustomerArticleResponse>> GetPurchasedArticles(
        Guid id,
        CancellationToken cancellationToken)
    {
        return _customerService.GetPurchasedArticlesAsync(id, cancellationToken);
    }
}
