using LoyaltyStore.Entities.Common;

namespace LoyaltyStore.Entities.Stores;

public class Store
{
    private Store()
    {
    }

    public Store(string branchName, string address)
    {
        Id = Guid.CreateVersion7();
        UpdateDetails(branchName, address);
    }

    public Guid Id { get; private set; }

    public string BranchName { get; private set; } = string.Empty;

    public string Address { get; private set; } = string.Empty;

    public void UpdateDetails(string branchName, string address)
    {
        BranchName = Guard.RequireText(branchName, nameof(BranchName));
        Address = Guard.RequireText(address, nameof(Address));
    }
}
