using System.Linq;
using System.Threading.Tasks;
using GestionSalaries.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionSalaries.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(AppDbContext ctx)
    {
        await ctx.Database.MigrateAsync();

        if (!ctx.Utilisateurs.Any())
        {
            ctx.Utilisateurs.Add(new Utilisateur
            {
                NomUtilisateur = "admin",
                MotDePasseHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                NomComplet = "Administrateur",
                Email = "admin@local",
                Role = RoleUtilisateur.Admin,
                EstActif = true
            });
            await ctx.SaveChangesAsync();
        }

        if (!ctx.Departements.Any())
        {
            ctx.Departements.AddRange(
                new Departement { Nom = "Informatique", Description = "Département IT et développement" },
                new Departement { Nom = "Ressources Humaines", Description = "Gestion du personnel" },
                new Departement { Nom = "Comptabilité", Description = "Finance et comptabilité" },
                new Departement { Nom = "Commercial", Description = "Ventes et marketing" }
            );
            await ctx.SaveChangesAsync();
        }

        if (!ctx.Postes.Any())
        {
            ctx.Postes.AddRange(
                new Poste { Titre = "Développeur", SalaireBase = 8000 },
                new Poste { Titre = "Chef de Projet", SalaireBase = 12000 },
                new Poste { Titre = "Comptable", SalaireBase = 7000 },
                new Poste { Titre = "Commercial", SalaireBase = 6500 },
                new Poste { Titre = "Responsable RH", SalaireBase = 10000 }
            );
            await ctx.SaveChangesAsync();
        }
    }
}
