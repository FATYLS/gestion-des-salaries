using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GestionSalaries.Models;

public class Departement
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Nom { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public ICollection<Employe> Employes { get; set; } = new List<Employe>();
}
