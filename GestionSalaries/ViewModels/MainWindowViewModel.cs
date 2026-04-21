using System;
using Avalonia.Controls.ApplicationLifetimes;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GestionSalaries.Services;
using GestionSalaries.Views;
using Microsoft.Extensions.DependencyInjection;

namespace GestionSalaries.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IServiceProvider _sp;
    private readonly AuthService _auth;

    [ObservableProperty] private ViewModelBase? _currentPage;
    [ObservableProperty] private string _currentPageTitle = "Dashboard";
    [ObservableProperty] private string _activePage = "dashboard";

    public string UserName => _auth.Current?.NomComplet ?? _auth.Current?.NomUtilisateur ?? "Utilisateur";
    public string UserRole => _auth.Current?.Role.ToString() ?? "";
    public string UserInitials
    {
        get
        {
            var name = UserName;
            if (string.IsNullOrEmpty(name)) return "U";
            var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1) return parts[0][0].ToString().ToUpper();
            return ($"{parts[0][0]}{parts[^1][0]}").ToUpper();
        }
    }

    public MainWindowViewModel(IServiceProvider sp, AuthService auth)
    {
        _sp = sp;
        _auth = auth;
        NavigateDashboard();
    }

    [RelayCommand]
    private void NavigateDashboard()
    {
        CurrentPage = _sp.GetRequiredService<DashboardViewModel>();
        CurrentPageTitle = "Tableau de bord";
        ActivePage = "dashboard";
    }

    [RelayCommand]
    private void NavigateEmployes()
    {
        CurrentPage = _sp.GetRequiredService<EmployesViewModel>();
        CurrentPageTitle = "Salariés";
        ActivePage = "employes";
    }

    [RelayCommand]
    private void NavigateDepartements()
    {
        CurrentPage = _sp.GetRequiredService<DepartementsViewModel>();
        CurrentPageTitle = "Départements";
        ActivePage = "departements";
    }

    [RelayCommand]
    private void NavigatePostes()
    {
        CurrentPage = _sp.GetRequiredService<PostesViewModel>();
        CurrentPageTitle = "Postes";
        ActivePage = "postes";
    }

    [RelayCommand]
    private void NavigateHistorique()
    {
        CurrentPage = _sp.GetRequiredService<HistoriqueViewModel>();
        CurrentPageTitle = "Historique des salaires";
        ActivePage = "historique";
    }

    [RelayCommand]
    private void Logout()
    {
        _auth.Logout();
        if (Avalonia.Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var login = new LoginWindow
            {
                DataContext = _sp.GetRequiredService<LoginViewModel>()
            };
            var old = desktop.MainWindow;
            desktop.MainWindow = login;
            login.Show();
            old?.Close();
        }
    }
}
