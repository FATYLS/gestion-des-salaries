using System;
using System.Threading.Tasks;
using Avalonia.Controls.ApplicationLifetimes;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GestionSalaries.Data;
using GestionSalaries.Services;
using GestionSalaries.Views;
using Microsoft.Extensions.DependencyInjection;

namespace GestionSalaries.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    private readonly AuthService _auth;
    private readonly AppDbContext _ctx;

    [ObservableProperty] private string _username = "admin";
    [ObservableProperty] private string _password = "admin123";
    [ObservableProperty] private string? _errorMessage;
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private string _statusMessage = "";

    public LoginViewModel(AuthService auth, AppDbContext ctx)
    {
        _auth = auth;
        _ctx = ctx;
        _ = InitDbAsync();
    }

    private async Task InitDbAsync()
    {
        try
        {
            StatusMessage = "Initialisation de la base de données...";
            await DatabaseInitializer.InitializeAsync(_ctx);
            StatusMessage = "Prêt";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Erreur DB: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        ErrorMessage = null;
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Veuillez remplir tous les champs.";
            return;
        }

        IsLoading = true;
        try
        {
            var ok = await _auth.LoginAsync(Username.Trim(), Password);
            if (!ok)
            {
                ErrorMessage = "Identifiants invalides.";
                return;
            }

            if (Avalonia.Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                var main = new MainWindow
                {
                    DataContext = App.Services.GetRequiredService<MainWindowViewModel>()
                };
                var oldWindow = desktop.MainWindow;
                desktop.MainWindow = main;
                main.Show();
                oldWindow?.Close();
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erreur connexion : {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
