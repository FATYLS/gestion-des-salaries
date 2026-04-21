using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GestionSalaries.Models;

public class Poste
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Titre { get; set; } = string.Empty;

    public decimal SalaireBase { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    public ICollection<Employe> Employes { get; set; } = new List<Employe>();
}
