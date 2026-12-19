using Client.DTOs;
using Core.Entities;

namespace Client.Extensions;

public static class ProductMapping
{
    public static ProductListDto MapTo(this Product product)
    {
        return new ProductListDto
        {
            Id = product.Id,
            ItemNumber = product.ItemNumber,
            ItemName = product.ItemName,
            PricePerKg = product.PricePerKg,
            SupplierName = product.Supplier is null ? "Saknas" : product.Supplier.SupplierName
        };
    }
}
