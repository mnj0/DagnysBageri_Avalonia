namespace Core.Entities;

public class Address : BaseEntity
{
    public required string AddressLine { get; set; }
    public required string PostCode { get; set; }
    public required string City { get; set; }
    public List<SupplierAddress> SupplierAddresses { get; set; } = [];
}
