using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GestionSalaries.Models;
using GestionSalaries.Services;

namespace GestionSalaries.ViewModels;

public partial class DepartementsViewModel : ViewModelBase
{
    private readonly DepartementService _service;

    public ObservableCollection<Departement> Items { get; } = new();

    [ObservableProperty] private Departement? _selected;
    [ObservableProperty] private Departement? _editing;
    [ObservableProperty] private bool _isEditing;
    [ObservableProperty] private bool _isNew;
    [ObservableProperty] private string? _error;

    public DepartementsViewModel(DepartementService s)
    {
        _service = s;
        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        var list = await _service.GetAllAsync();
        Items.Clear();
        foreach (var d in list) Items.Add(d);
    }

    [RelayCommand]
    private void New()
    {
        Editing = new Departement();
        IsNew = true;
        IsEditing = true;
        Error = null;
    }

    [RelayCommand]
    private void Edit()
    {
        if (Selected == null) return;
        Editing = new Departement
        {
            Id = Selected.Id,
            Nom = Selected.Nom,
            Description = Selected.Description
        };
        IsNew = false;
        IsEditing = true;
        Error = null;
    }

    [RelayCommand]
    private void Cancel()
    {
        IsEditing = false;
        Editing = null;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (Editing == null) return;
        if (string.IsNullOrWhiteSpace(Editing.Nom))
        {
            Error = "Le nom est obligatoire.";
            return;
        }
        if (IsNew) await _service.AddAsync(Editing);
        else await _service.UpdateAsync(Editing);
        IsEditing = false;
        Editing = null;
        await LoadAsync();
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (Selected == null) return;
        await _service.DeleteAsync(Selected.Id);
        Selected = null;
        await LoadAsync();
    }
}
