using Core.Entities;

namespace Core.Specifications;

public class SupplierSpecification : BaseSpecification<Supplier>
{
    public SupplierSpecification()
    {
        AddInclude("SupplierAddresses.Address");
        AddOrderByAscending(s => s.SupplierName);
    }
}
