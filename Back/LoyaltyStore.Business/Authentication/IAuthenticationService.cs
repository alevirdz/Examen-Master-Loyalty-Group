using LoyaltyStore.Business.Customers;

namespace LoyaltyStore.Business.Authentication;

public interface IAuthenticationService
{
    Task<AuthenticationResponse> RegisterAsync(CreateCustomerRequest request, CancellationToken cancellationToken);

    Task<AuthenticationResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
}
