using LoyaltyStore.Business.Authentication;
using LoyaltyStore.Business.Customers;
using Microsoft.AspNetCore.Mvc;

namespace LoyaltyStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthenticationController : ControllerBase
{
    private readonly IAuthenticationService _authenticationService;

    public AuthenticationController(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthenticationResponse>> Register(
        CreateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _authenticationService.RegisterAsync(request, cancellationToken);

        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpPost("login")]
    public Task<AuthenticationResponse> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        return _authenticationService.LoginAsync(request, cancellationToken);
    }
}
