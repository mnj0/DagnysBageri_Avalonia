namespace Client.DTOs;

public class ProductListDto
{
    public int Id { get; set; }
    public required string ItemNumber { get; set; }
    public required string ItemName { get; set; }
    public decimal PricePerKg { get; set; }
    public required string SupplierName { get; set; }
}
