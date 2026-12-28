using LoyaltyStore.Business.Customers;

namespace LoyaltyStore.Business.Authentication;

public class AuthenticationService : IAuthenticationService
{
    private readonly ICustomerService _customerService;
    private readonly ICustomerRepository _customerRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IAccessTokenGenerator _accessTokenGenerator;

    public AuthenticationService(
        ICustomerService customerService,
        ICustomerRepository customerRepository,
        IPasswordHasher passwordHasher,
        IAccessTokenGenerator accessTokenGenerator)
    {
        _customerService = customerService;
        _customerRepository = customerRepository;
        _passwordHasher = passwordHasher;
        _accessTokenGenerator = accessTokenGenerator;
    }

    public async Task<AuthenticationResponse> RegisterAsync(
        CreateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        await _customerService.CreateAsync(request, cancellationToken);

        return await LoginAsync(new LoginRequest(request.Email, request.Password), cancellationToken);
    }

    public async Task<AuthenticationResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.FindByEmailAsync(request.Email, cancellationToken);

        if (customer is null || !_passwordHasher.VerifyPassword(customer.PasswordHash, request.Password))
        {
            throw new InvalidCredentialsException();
        }

        var accessToken = _accessTokenGenerator.GenerateToken(customer);

        return AuthenticationResponse.FromCustomer(customer, accessToken);
    }
}
