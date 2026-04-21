using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GestionSalaries.Data;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer("Server=localhost,1433;Database=GestionSalaries;User Id=sa;Password=Admin@2024!;TrustServerCertificate=True;Encrypt=False")
            .Options;
        return new AppDbContext(options);
    }
}
