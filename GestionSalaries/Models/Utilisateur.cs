using System;
using System.ComponentModel.DataAnnotations;

namespace GestionSalaries.Models;

public enum RoleUtilisateur
{
    Admin = 0,
    Utilisateur = 1
}

public class Utilisateur
{
    public int Id { get; set; }

    [Required, MaxLength(80)]
    public string NomUtilisateur { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string MotDePasseHash { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? NomComplet { get; set; }

    [MaxLength(150)]
    public string? Email { get; set; }

    public RoleUtilisateur Role { get; set; } = RoleUtilisateur.Utilisateur;

    public bool EstActif { get; set; } = true;

    public DateTime DateCreation { get; set; } = DateTime.Now;
    public DateTime? DerniereConnexion { get; set; }
}
