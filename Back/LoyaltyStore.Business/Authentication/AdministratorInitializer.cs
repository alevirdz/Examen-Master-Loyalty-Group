using LoyaltyStore.Business.Common;
using LoyaltyStore.Business.Customers;
using LoyaltyStore.Entities.Customers;

namespace LoyaltyStore.Business.Authentication;

public class AdministratorInitializer
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;
    private readonly AdministratorSettings _settings;

    public AdministratorInitializer(
        ICustomerRepository customerRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork,
        AdministratorSettings settings)
    {
        _customerRepository = customerRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
        _settings = settings;
    }

    public async Task CreateAdministratorIfMissingAsync(CancellationToken cancellationToken)
    {
        if (await _customerRepository.FindByEmailAsync(_settings.Email, cancellationToken) is not null)
        {
            return;
        }

        var administrator = new Customer(
            "Administrador",
            "General",
            "Oficina central",
            _settings.Email,
            _passwordHasher.HashPassword(_settings.Password),
            CustomerRole.Administrator);

        _customerRepository.Add(administrator);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
