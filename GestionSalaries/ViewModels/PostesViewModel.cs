using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GestionSalaries.Models;
using GestionSalaries.Services;

namespace GestionSalaries.ViewModels;

public partial class PostesViewModel : ViewModelBase
{
    private readonly PosteService _service;

    public ObservableCollection<Poste> Items { get; } = new();

    [ObservableProperty] private Poste? _selected;
    [ObservableProperty] private Poste? _editing;
    [ObservableProperty] private bool _isEditing;
    [ObservableProperty] private bool _isNew;
    [ObservableProperty] private string? _error;

    public PostesViewModel(PosteService s)
    {
        _service = s;
        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        var list = await _service.GetAllAsync();
        Items.Clear();
        foreach (var p in list) Items.Add(p);
    }

    [RelayCommand]
    private void New()
    {
        Editing = new Poste();
        IsNew = true;
        IsEditing = true;
        Error = null;
    }

    [RelayCommand]
    private void Edit()
    {
        if (Selected == null) return;
        Editing = new Poste
        {
            Id = Selected.Id,
            Titre = Selected.Titre,
            SalaireBase = Selected.SalaireBase,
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
        if (string.IsNullOrWhiteSpace(Editing.Titre))
        {
            Error = "Le titre est obligatoire.";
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
