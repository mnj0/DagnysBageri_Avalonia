namespace Core.Entities;

// Join table, composite key (AddressId, SupplierId, AddressTypeId) set in Fluent API
public class SupplierAddress
{
    public int AddressId { get; set; }
    public int SupplierId { get; set; }
    public int AddressTypeId { get; set; }
    public Address Address { get; set; } = null!;
    public Supplier Supplier { get; set; } = null!;
    public AddressType AddressType { get; set; } = null!;
}
