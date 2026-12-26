using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Extensions;
using Client.Shared;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;

namespace Client.ViewModels;

public partial class ProductsViewModel : ViewModelBase
{
    private readonly IGenericRepository<Product> _products;
    private int _id; // 0 = new product

    [ObservableProperty] public partial string SearchValue { get; set; } = "";
    [ObservableProperty] public partial ObservableCollection<ProductListDto> Products { get; set; } = [];
    [ObservableProperty] public partial ObservableCollection<SupplierListDto> Suppliers { get; set; } = [];

    [ObservableProperty] public partial bool ShowForm { get; set; }
    [ObservableProperty] public partial bool ShowDialog { get; set; }
    [ObservableProperty] public partial string ErrorMessage { get; set; } = "";

    [ObservableProperty] public partial string ItemNumber { get; set; } = "";
    [ObservableProperty] public partial string ItemName { get; set; } = "";
    [ObservableProperty] public partial decimal? Price { get; set; }
    [ObservableProperty] public partial SupplierListDto? SelectedSupplier { get; set; }

    public ProductsViewModel(IGenericRepository<Product> products, IGenericRepository<Supplier> suppliers, MappingProfiles mapper)
    {
        _products = products;
        _ = Run(async () =>
        {
            var entities = await suppliers.ListAsync(new SupplierSpecification());
            Suppliers = new(entities.Select(mapper.MapTo));
            await Load();
        });
    }

    [RelayCommand]
    private Task Search() => Run(Load);

    [RelayCommand]
    private void Add()
    {
        _id = 0;
        ItemNumber = ItemName = ErrorMessage = "";
        Price = null;
        SelectedSupplier = null;
        ShowForm = true;
    }

    [RelayCommand]
    private Task Edit(int id) => Run(async () =>
    {
        var product = await _products.FindByIdAsync(id);
        if (product is null) return;

        _id = id;
        ItemNumber = product.ItemNumber;
        ItemName = product.ItemName;
        Price = product.PricePerKg;
        SelectedSupplier = Suppliers.FirstOrDefault(s => s.Id == product.SupplierId);
        ErrorMessage = "";
        ShowForm = true;
    });

    [RelayCommand]
    private Task Save() => Run(async () =>
    {
        if (string.IsNullOrWhiteSpace(ItemNumber) || string.IsNullOrWhiteSpace(ItemName) || Price is null)
        {
            ErrorMessage = "Fyll i artikelnr, namn och pris.";
            return;
        }

        var number = ItemNumber.Trim();
        var same = await _products.ListAsync(
            new BaseSpecification<Product>(p => p.ItemNumber == number && p.Id != _id));
        if (same.Count > 0)
        {
            ErrorMessage = "Artikelnumret finns redan.";
            return;
        }

        var product = _id == 0
            ? new Product { ItemNumber = number, ItemName = "" }
            : await _products.FindByIdAsync(_id);
        if (product is null) return;

        product.ItemNumber = number;
        product.ItemName = ItemName.Trim();
        product.PricePerKg = Price.Value;
        product.SupplierId = SelectedSupplier?.Id;

        if (_id == 0) _products.Add(product);
        await _products.SaveAllAsync();

        ShowForm = false;
        await Load();
    });

    [RelayCommand]
    private void Delete(int id)
    {
        _id = id;
        ErrorMessage = "";
        ShowDialog = true;
    }

    [RelayCommand]
    private Task Confirm() => Run(async () =>
    {
        ShowDialog = false;
        var found = await _products.ListAsync(new ProductSpecification(""));
        var product = found.FirstOrDefault(p => p.Id == _id);
        if (product is null) return;

        if (product.RecipeIngredients.Count > 0)
        {
            ErrorMessage = "Produkten används i ett recept och kan inte tas bort.";
            return;
        }

        _products.Delete(product);
        await _products.SaveAllAsync();
        await Load();
    });

    [RelayCommand]
    private void Cancel() => ShowForm = ShowDialog = false;

    private async Task Load()
    {
        var entities = await _products.ListAsync(new ProductSpecification(SearchValue));
        Products = new(entities.Select(p => p.MapTo()));
    }

    private async Task Run(Func<Task> action)
    {
        try { await action(); }
        catch (Exception ex) { ErrorMessage = ex.Message; }
    }
}