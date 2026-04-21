using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GestionSalaries.Models;
using GestionSalaries.Services;

namespace GestionSalaries.ViewModels;

public partial class HistoriqueViewModel : ViewModelBase
{
    private readonly HistoriqueService _service;
    public ObservableCollection<HistoriqueSalaire> Items { get; } = new();

    public HistoriqueViewModel(HistoriqueService s)
    {
        _service = s;
        _ = LoadAsync();
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        var list = await _service.GetAllAsync();
        Items.Clear();
        foreach (var h in list) Items.Add(h);
    }
}
