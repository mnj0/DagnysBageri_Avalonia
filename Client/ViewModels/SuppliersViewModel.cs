using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Shared;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;

namespace Client.ViewModels;

public partial class SuppliersViewModel : ViewModelBase
{
    private readonly IGenericRepository<Supplier> _suppliers;
    private readonly MappingProfiles _mapper;
    private int _id;

    [ObservableProperty] public partial ObservableCollection<SupplierListDto> Suppliers { get; set; } = [];

    [ObservableProperty] public partial bool ShowForm { get; set; }
    [ObservableProperty] public partial bool ShowDialog { get; set; }
    [ObservableProperty] public partial string ErrorMessage { get; set; } = "";

    [ObservableProperty] public partial string SupplierName { get; set; } = "";
    [ObservableProperty] public partial string ContactPerson { get; set; } = "";
    [ObservableProperty] public partial string Phone { get; set; } = "";
    [ObservableProperty] public partial string Email { get; set; } = "";

    public SuppliersViewModel(IGenericRepository<Supplier> suppliers, MappingProfiles mapper)
    {
        _suppliers = suppliers;
        _mapper = mapper;
        _ = Run(Load);
    }

    [RelayCommand]
    private void Add()
    {
        SupplierName = ContactPerson = Phone = Email = ErrorMessage = "";
        ShowForm = true;
    }

    [RelayCommand]
    private Task Save() => Run(async () =>
    {
        if (string.IsNullOrWhiteSpace(SupplierName) || string.IsNullOrWhiteSpace(ContactPerson)
            || string.IsNullOrWhiteSpace(Phone) || string.IsNullOrWhiteSpace(Email))
        {
            ErrorMessage = "Fyll i namn, kontaktperson, telefon och e-post.";
            return;
        }

        _suppliers.Add(new Supplier
        {
            SupplierName = SupplierName.Trim(),
            ContactPerson = ContactPerson.Trim(),
            Phone = Phone.Trim(),
            Email = Email.Trim()
        });
        await _suppliers.SaveAllAsync();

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
        var supplier = await _suppliers.FindByIdAsync(_id);
        if (supplier is null) return;

        // the database sets supplier_id to null on the supplier's products
        _suppliers.Delete(supplier);
        await _suppliers.SaveAllAsync();
        await Load();
    });

    [RelayCommand]
    private void Cancel() => ShowForm = ShowDialog = false;

    private async Task Load()
    {
        var entities = await _suppliers.ListAsync(new SupplierSpecification());
        Suppliers = new(entities.Select(_mapper.MapTo));
    }

    private async Task Run(Func<Task> action)
    {
        try { await action(); }
        catch (Exception ex) { ErrorMessage = ex.Message; }
    }
}
