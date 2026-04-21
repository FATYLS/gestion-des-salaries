using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GestionSalaries.Models;
using GestionSalaries.Services;

namespace GestionSalaries.ViewModels;

public partial class EmployesViewModel : ViewModelBase
{
    private readonly EmployeService _service;
    private readonly DepartementService _deptService;
    private readonly PosteService _posteService;
    private readonly ExportService _exportService;

    public ObservableCollection<Employe> Employes { get; } = new();
    public ObservableCollection<Departement> Departements { get; } = new();
    public ObservableCollection<Poste> Postes { get; } = new();
    public Array StatutValues { get; } = Enum.GetValues(typeof(StatutEmploye));
    public Array SexeValues { get; } = Enum.GetValues(typeof(Sexe));

    [ObservableProperty] private string? _searchText;
    [ObservableProperty] private Departement? _filterDepartement;
    [ObservableProperty] private Poste? _filterPoste;
    [ObservableProperty] private Employe? _selectedEmploye;
    [ObservableProperty] private Employe? _editing;
    [ObservableProperty] private bool _isEditing;
    [ObservableProperty] private bool _isNew;
    [ObservableProperty] private string _formTitle = "";
    [ObservableProperty] private string? _error;

    public EmployesViewModel(EmployeService s, DepartementService d, PosteService p, ExportService ex)
    {
        _service = s;
        _deptService = d;
        _posteService = p;
        _exportService = ex;
        _ = LoadAsync();
    }

    partial void OnSearchTextChanged(string? value) => _ = LoadAsync();
    partial void OnFilterDepartementChanged(Departement? value) => _ = LoadAsync();
    partial void OnFilterPosteChanged(Poste? value) => _ = LoadAsync();

    private async Task LoadAsync()
    {
        if (Departements.Count == 0)
        {
            foreach (var d in await _deptService.GetAllAsync()) Departements.Add(d);
            foreach (var p in await _posteService.GetAllAsync()) Postes.Add(p);
        }

        var list = await _service.GetAllAsync(SearchText, FilterDepartement?.Id, FilterPoste?.Id);
        Employes.Clear();
        foreach (var e in list) Employes.Add(e);
    }

    [RelayCommand]
    private async Task NewEmployeAsync()
    {
        Editing = new Employe
        {
            Matricule = await _service.GenerateMatriculeAsync(),
            DateEmbauche = DateTime.Today,
            DateNaissance = DateTime.Today.AddYears(-25),
            Statut = StatutEmploye.Actif
        };
        IsNew = true;
        IsEditing = true;
        FormTitle = "Nouveau salarié";
        Error = null;
    }

    [RelayCommand]
    private void EditEmploye()
    {
        if (SelectedEmploye == null) return;
        Editing = new Employe
        {
            Id = SelectedEmploye.Id,
            Matricule = SelectedEmploye.Matricule,
            Nom = SelectedEmploye.Nom,
            Prenom = SelectedEmploye.Prenom,
            Email = SelectedEmploye.Email,
            Telephone = SelectedEmploye.Telephone,
            Adresse = SelectedEmploye.Adresse,
            DateNaissance = SelectedEmploye.DateNaissance,
            DateEmbauche = SelectedEmploye.DateEmbauche,
            Sexe = SelectedEmploye.Sexe,
            Statut = SelectedEmploye.Statut,
            Salaire = SelectedEmploye.Salaire,
            PhotoPath = SelectedEmploye.PhotoPath,
            DepartementId = SelectedEmploye.DepartementId,
            PosteId = SelectedEmploye.PosteId
        };
        IsNew = false;
        IsEditing = true;
        FormTitle = $"Modifier {SelectedEmploye.NomComplet}";
        Error = null;
    }

    [RelayCommand]
    private void CancelEdit()
    {
        IsEditing = false;
        Editing = null;
        Error = null;
    }

    [RelayCommand]
    private async Task SaveEmployeAsync()
    {
        if (Editing == null) return;

        if (string.IsNullOrWhiteSpace(Editing.Nom) || string.IsNullOrWhiteSpace(Editing.Prenom)
            || string.IsNullOrWhiteSpace(Editing.Matricule))
        {
            Error = "Matricule, Nom et Prénom sont obligatoires.";
            return;
        }
        if (Editing.Salaire < 0)
        {
            Error = "Le salaire ne peut pas être négatif.";
            return;
        }

        try
        {
            if (IsNew) await _service.AddAsync(Editing);
            else await _service.UpdateAsync(Editing);

            IsEditing = false;
            Editing = null;
            await LoadAsync();
        }
        catch (Exception ex)
        {
            Error = ex.Message;
        }
    }

    [RelayCommand]
    private async Task DeleteEmployeAsync()
    {
        if (SelectedEmploye == null) return;
        await _service.DeleteAsync(SelectedEmploye.Id);
        SelectedEmploye = null;
        await LoadAsync();
    }

    [RelayCommand]
    private async Task PickPhotoAsync()
    {
        if (Editing == null) return;
        var top = GetTopLevel();
        if (top == null) return;

        var files = await top.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Choisir une photo",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("Images") { Patterns = new[] { "*.jpg", "*.jpeg", "*.png", "*.bmp" } }
            }
        });

        if (files.Count == 0) return;
        var src = files[0].TryGetLocalPath();
        if (src == null) return;

        var photosDir = Path.Combine(AppContext.BaseDirectory, "Assets", "Photos");
        Directory.CreateDirectory(photosDir);
        var destName = $"emp_{Guid.NewGuid():N}{Path.GetExtension(src)}";
        var dest = Path.Combine(photosDir, destName);
        File.Copy(src, dest, true);

        Editing.PhotoPath = dest;
        OnPropertyChanged(nameof(Editing));
    }

    [RelayCommand]
    private async Task ExportExcelAsync()
    {
        var top = GetTopLevel();
        if (top == null) return;

        var file = await top.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Exporter en Excel",
            SuggestedFileName = $"salaries_{DateTime.Now:yyyyMMdd_HHmm}.xlsx",
            DefaultExtension = "xlsx",
            FileTypeChoices = new[] { new FilePickerFileType("Excel") { Patterns = new[] { "*.xlsx" } } }
        });
        if (file == null) return;
        var path = file.TryGetLocalPath();
        if (path == null) return;
        _exportService.ExportEmployesToExcel(Employes, path);
    }

    [RelayCommand]
    private async Task ExportPdfAsync()
    {
        var top = GetTopLevel();
        if (top == null) return;

        var file = await top.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Exporter en PDF",
            SuggestedFileName = $"salaries_{DateTime.Now:yyyyMMdd_HHmm}.pdf",
            DefaultExtension = "pdf",
            FileTypeChoices = new[] { new FilePickerFileType("PDF") { Patterns = new[] { "*.pdf" } } }
        });
        if (file == null) return;
        var path = file.TryGetLocalPath();
        if (path == null) return;
        _exportService.ExportEmployesToPdf(Employes, path);
    }

    private static TopLevel? GetTopLevel()
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desk)
            return desk.MainWindow;
        return null;
    }
}
