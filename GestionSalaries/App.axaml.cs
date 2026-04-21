using System;
using System.IO;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using GestionSalaries.Data;
using GestionSalaries.Services;
using GestionSalaries.ViewModels;
using GestionSalaries.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GestionSalaries;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        ConfigureServices();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var loginWindow = new LoginWindow
            {
                DataContext = Services.GetRequiredService<LoginViewModel>()
            };
            desktop.MainWindow = loginWindow;
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static void ConfigureServices()
    {
        var basePath = AppContext.BaseDirectory;
        var config = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(config);

        var connString = config.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' manquante dans appsettings.json");

        services.AddDbContext<AppDbContext>(opt =>
            opt.UseSqlServer(connString), ServiceLifetime.Singleton);

        services.AddSingleton<AuthService>();
        services.AddSingleton<EmployeService>();
        services.AddSingleton<DepartementService>();
        services.AddSingleton<PosteService>();
        services.AddSingleton<HistoriqueService>();
        services.AddSingleton<ExportService>();

        services.AddTransient<LoginViewModel>();
        services.AddTransient<MainWindowViewModel>();
        services.AddTransient<DashboardViewModel>();
        services.AddTransient<EmployesViewModel>();
        services.AddTransient<DepartementsViewModel>();
        services.AddTransient<PostesViewModel>();
        services.AddTransient<HistoriqueViewModel>();

        Services = services.BuildServiceProvider();
    }
}
