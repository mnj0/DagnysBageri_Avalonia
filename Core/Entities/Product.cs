namespace Core.Entities;

public class Product : BaseEntity
{
    public required string ItemNumber { get; set; }
    public required string ItemName { get; set; }
    public decimal PricePerKg { get; set; }
    public int? SupplierId { get; set; } // null when supplier is deleted
    public Supplier? Supplier { get; set; }
    public Inventory? Inventory { get; set; }
}
