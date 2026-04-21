using GestionSalaries.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionSalaries.Data;

public class AppDbContext : DbContext
{
    public DbSet<Employe> Employes => Set<Employe>();
    public DbSet<Departement> Departements => Set<Departement>();
    public DbSet<Poste> Postes => Set<Poste>();
    public DbSet<HistoriqueSalaire> HistoriqueSalaires => Set<HistoriqueSalaire>();
    public DbSet<Utilisateur> Utilisateurs => Set<Utilisateur>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Employe>(b =>
        {
            b.HasIndex(e => e.Matricule).IsUnique();
            b.Property(e => e.Salaire).HasColumnType("decimal(18,2)");
            b.HasOne(e => e.Departement)
                .WithMany(d => d.Employes)
                .HasForeignKey(e => e.DepartementId)
                .OnDelete(DeleteBehavior.SetNull);
            b.HasOne(e => e.Poste)
                .WithMany(p => p.Employes)
                .HasForeignKey(e => e.PosteId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Poste>(b =>
            b.Property(p => p.SalaireBase).HasColumnType("decimal(18,2)"));

        modelBuilder.Entity<HistoriqueSalaire>(b =>
        {
            b.Property(h => h.AncienSalaire).HasColumnType("decimal(18,2)");
            b.Property(h => h.NouveauSalaire).HasColumnType("decimal(18,2)");
            b.HasOne(h => h.Employe)
                .WithMany(e => e.HistoriqueSalaires)
                .HasForeignKey(h => h.EmployeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Utilisateur>()
            .HasIndex(u => u.NomUtilisateur).IsUnique();
    }
}
