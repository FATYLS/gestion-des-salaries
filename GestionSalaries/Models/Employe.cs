using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GestionSalaries.Models;

public enum Sexe
{
    Homme = 0,
    Femme = 1
}

public enum StatutEmploye
{
    Actif = 0,
    Conge = 1,
    Inactif = 2
}

public class Employe
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Matricule { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Nom { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Prenom { get; set; } = string.Empty;

    [MaxLength(150), EmailAddress]
    public string? Email { get; set; }

    [MaxLength(30)]
    public string? Telephone { get; set; }

    [MaxLength(255)]
    public string? Adresse { get; set; }

    public DateTime DateNaissance { get; set; }
    public DateTime DateEmbauche { get; set; } = DateTime.Today;

    public Sexe Sexe { get; set; } = Sexe.Homme;
    public StatutEmploye Statut { get; set; } = StatutEmploye.Actif;

    public decimal Salaire { get; set; }

    [MaxLength(500)]
    public string? PhotoPath { get; set; }

    public int? DepartementId { get; set; }
    public Departement? Departement { get; set; }

    public int? PosteId { get; set; }
    public Poste? Poste { get; set; }

    public ICollection<HistoriqueSalaire> HistoriqueSalaires { get; set; } = new List<HistoriqueSalaire>();

    public string NomComplet => $"{Prenom} {Nom}";
}
