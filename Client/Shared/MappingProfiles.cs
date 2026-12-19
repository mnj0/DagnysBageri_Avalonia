using System.Collections.Generic;
using System.Linq;
using Client.DTOs;
using Core.Entities;
using Riok.Mapperly.Abstractions;

namespace Client.Shared;

[Mapper]
public partial class MappingProfiles
{
    [MapProperty(nameof(Supplier.SupplierAddresses), nameof(SupplierListDto.Address), Use = nameof(FirstAddressLine))]
    [MapProperty(nameof(Supplier.SupplierAddresses), nameof(SupplierListDto.PostCode), Use = nameof(FirstPostCode))]
    [MapProperty(nameof(Supplier.SupplierAddresses), nameof(SupplierListDto.City), Use = nameof(FirstCity))]
    [MapperIgnoreSource(nameof(Supplier.Products))]
    public partial SupplierListDto MapTo(Supplier supplier);

    // shortcut: first address only, upgrade when the UI must show every address type
    private static string FirstAddressLine(List<SupplierAddress> a) => a.FirstOrDefault()?.Address.AddressLine ?? "Saknas";
    private static string FirstPostCode(List<SupplierAddress> a) => a.FirstOrDefault()?.Address.PostCode ?? "Saknas";
    private static string FirstCity(List<SupplierAddress> a) => a.FirstOrDefault()?.Address.City ?? "Saknas";
}
