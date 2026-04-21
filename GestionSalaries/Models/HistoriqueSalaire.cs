using System;
using System.ComponentModel.DataAnnotations;

namespace GestionSalaries.Models;

public class HistoriqueSalaire
{
    public int Id { get; set; }

    public int EmployeId { get; set; }
    public Employe? Employe { get; set; }

    public decimal AncienSalaire { get; set; }
    public decimal NouveauSalaire { get; set; }

    public DateTime DateChangement { get; set; } = DateTime.Now;

    [MaxLength(500)]
    public string? Motif { get; set; }
}
