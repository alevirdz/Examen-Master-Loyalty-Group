using LoyaltyStore.Business.Common;
using LoyaltyStore.Entities.Customers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoyaltyStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class CrudController<TCreateRequest, TUpdateRequest, TResponse> : ControllerBase
{
    private readonly ICrudService<TCreateRequest, TUpdateRequest, TResponse> _crudService;

    protected CrudController(ICrudService<TCreateRequest, TUpdateRequest, TResponse> crudService)
    {
        _crudService = crudService;
    }

    [HttpGet]
    public Task<IReadOnlyList<TResponse>> GetAll(CancellationToken cancellationToken)
    {
        return _crudService.GetAllAsync(cancellationToken);
    }

    [HttpGet("{id:guid}")]
    public Task<TResponse> GetById(Guid id, CancellationToken cancellationToken)
    {
        return _crudService.GetByIdAsync(id, cancellationToken);
    }

    [Authorize(Roles = nameof(CustomerRole.Administrator))]
    [HttpPost]
    public async Task<ActionResult<TResponse>> Create(TCreateRequest request, CancellationToken cancellationToken)
    {
        var response = await _crudService.CreateAsync(request, cancellationToken);

        return StatusCode(StatusCodes.Status201Created, response);
    }

    [Authorize(Roles = nameof(CustomerRole.Administrator))]
    [HttpPut("{id:guid}")]
    public Task<TResponse> Update(Guid id, TUpdateRequest request, CancellationToken cancellationToken)
    {
        return _crudService.UpdateAsync(id, request, cancellationToken);
    }

    [Authorize(Roles = nameof(CustomerRole.Administrator))]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _crudService.DeleteAsync(id, cancellationToken);

        return NoContent();
    }
}
