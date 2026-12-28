using LoyaltyStore.Business.Authentication;
using LoyaltyStore.Business.Common;
using LoyaltyStore.Entities.Customers;

namespace LoyaltyStore.Business.Customers;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public CustomerService(
        ICustomerRepository customerRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _customerRepository = customerRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<CustomerResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var customers = await _customerRepository.GetAllAsync(cancellationToken);

        return customers.Select(CustomerResponse.FromCustomer).ToList();
    }

    public async Task<CustomerResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var customer = await GetCustomerOrThrowAsync(id, cancellationToken);

        return CustomerResponse.FromCustomer(customer);
    }

    public async Task<IReadOnlyList<CustomerArticleResponse>> GetPurchasedArticlesAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        await GetCustomerOrThrowAsync(id, cancellationToken);

        return await _customerRepository.GetPurchasedArticlesAsync(id, cancellationToken);
    }

    public async Task<CustomerResponse> CreateAsync(CreateCustomerRequest request, CancellationToken cancellationToken)
    {
        var customer = new Customer(
            request.FirstName,
            request.LastName,
            request.Address,
            request.Email,
            _passwordHasher.HashPassword(request.Password));

        await EnsureEmailIsAvailableAsync(customer.Email, customer.Id, cancellationToken);

        _customerRepository.Add(customer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return CustomerResponse.FromCustomer(customer);
    }

    public async Task<CustomerResponse> UpdateAsync(
        Guid id,
        UpdateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var customer = await GetCustomerOrThrowAsync(id, cancellationToken);

        customer.UpdateProfile(request.FirstName, request.LastName, request.Address);
        customer.ChangeEmail(request.Email);

        await EnsureEmailIsAvailableAsync(customer.Email, customer.Id, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return CustomerResponse.FromCustomer(customer);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var customer = await GetCustomerOrThrowAsync(id, cancellationToken);

        if (await _customerRepository.HasPurchasesAsync(id, cancellationToken))
        {
            throw new ConflictException("No se puede eliminar un cliente con compras");
        }

        _customerRepository.Remove(customer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Customer> GetCustomerOrThrowAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _customerRepository.FindByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("No se encontró el cliente");
    }

    private async Task EnsureEmailIsAvailableAsync(string email, Guid customerId, CancellationToken cancellationToken)
    {
        if (await _customerRepository.IsEmailUsedByAnotherCustomerAsync(email, customerId, cancellationToken))
        {
            throw new ConflictException($"El correo {email} ya está registrado");
        }
    }
}
