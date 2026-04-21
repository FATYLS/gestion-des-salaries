using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using GestionSalaries.Services;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace GestionSalaries.ViewModels;

public partial class DashboardViewModel : ViewModelBase
{
    private readonly EmployeService _empService;
    private readonly DepartementService _deptService;
    private readonly PosteService _posteService;

    [ObservableProperty] private int _totalEmployes;
    [ObservableProperty] private int _totalDepartements;
    [ObservableProperty] private int _totalPostes;
    [ObservableProperty] private decimal _masseSalariale;
    [ObservableProperty] private int _actifs;
    [ObservableProperty] private int _inactifs;
    [ObservableProperty] private int _enConge;

    [ObservableProperty] private ISeries[] _departementSeries = new ISeries[]
    {
        new ColumnSeries<int> { Values = new[] { 0 }, Fill = new SolidColorPaint(SKColor.Parse("#2563EB")) }
    };
    [ObservableProperty] private Axis[] _departementXAxes = new[] { new Axis { Labels = new[] { "" } } };
    [ObservableProperty] private Axis[] _departementYAxes = new[] { new Axis { MinLimit = 0 } };

    [ObservableProperty] private ISeries[] _statutSeries = new ISeries[]
    {
        new PieSeries<int> { Values = new[] { 1 }, Fill = new SolidColorPaint(SKColor.Parse("#10B981")) }
    };

    public DashboardViewModel(EmployeService e, DepartementService d, PosteService p)
    {
        _empService = e;
        _deptService = d;
        _posteService = p;
        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        var employes = await _empService.GetAllAsync();
        var departements = await _deptService.GetAllAsync();
        var postes = await _posteService.GetAllAsync();

        TotalEmployes = employes.Count;
        TotalDepartements = departements.Count;
        TotalPostes = postes.Count;
        MasseSalariale = employes.Sum(e => e.Salaire);
        Actifs = employes.Count(e => e.Statut == Models.StatutEmploye.Actif);
        Inactifs = employes.Count(e => e.Statut == Models.StatutEmploye.Inactif);
        EnConge = employes.Count(e => e.Statut == Models.StatutEmploye.Conge);

        var byDept = departements
            .Select(d => new { d.Nom, Count = employes.Count(e => e.DepartementId == d.Id) })
            .ToList();

        DepartementSeries = new ISeries[]
        {
            new ColumnSeries<int>
            {
                Values = byDept.Select(x => x.Count).ToArray(),
                Name = "Salariés",
                Fill = new SolidColorPaint(SKColor.Parse("#2563EB"))
            }
        };
        DepartementXAxes = new Axis[]
        {
            new Axis
            {
                Labels = byDept.Select(x => x.Nom).ToArray(),
                LabelsRotation = 0,
                TextSize = 12
            }
        };
        DepartementYAxes = new Axis[]
        {
            new Axis { MinLimit = 0, TextSize = 12 }
        };

        StatutSeries = new ISeries[]
        {
            new PieSeries<int>
            {
                Values = new[] { Actifs },
                Name = "Actifs",
                Fill = new SolidColorPaint(SKColor.Parse("#10B981"))
            },
            new PieSeries<int>
            {
                Values = new[] { EnConge },
                Name = "En congé",
                Fill = new SolidColorPaint(SKColor.Parse("#F59E0B"))
            },
            new PieSeries<int>
            {
                Values = new[] { Inactifs },
                Name = "Inactifs",
                Fill = new SolidColorPaint(SKColor.Parse("#EF4444"))
            }
        };
    }
}
