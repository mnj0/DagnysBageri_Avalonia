namespace Core.Entities;

public class Supplier : BaseEntity
{
    public required string SupplierName { get; set; }
    public required string ContactPerson { get; set; }
    public required string Phone { get; set; }
    public required string Email { get; set; }
    public List<Product> Products { get; set; } = [];
    public List<SupplierAddress> SupplierAddresses { get; set; } = [];
}
