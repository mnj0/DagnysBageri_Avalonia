namespace Core.Entities;

public class AddressType : BaseEntity
{
    public required string AddressTypeName { get; set; }
    public List<SupplierAddress> SupplierAddresses { get; set; } = [];
}
