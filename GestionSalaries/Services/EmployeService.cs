using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GestionSalaries.Data;
using GestionSalaries.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionSalaries.Services;

public class EmployeService
{
    private readonly AppDbContext _ctx;
    public EmployeService(AppDbContext ctx) => _ctx = ctx;

    public async Task<List<Employe>> GetAllAsync(string? search = null, int? departementId = null, int? posteId = null)
    {
        IQueryable<Employe> q = _ctx.Employes
            .Include(e => e.Departement)
            .Include(e => e.Poste)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            q = q.Where(e =>
                e.Nom.ToLower().Contains(s) ||
                e.Prenom.ToLower().Contains(s) ||
                e.Matricule.ToLower().Contains(s) ||
                (e.Email != null && e.Email.ToLower().Contains(s)));
        }

        if (departementId.HasValue) q = q.Where(e => e.DepartementId == departementId);
        if (posteId.HasValue) q = q.Where(e => e.PosteId == posteId);

        return await q.OrderBy(e => e.Nom).ToListAsync();
    }

    public Task<Employe?> GetByIdAsync(int id) =>
        _ctx.Employes.Include(e => e.Departement).Include(e => e.Poste)
            .FirstOrDefaultAsync(e => e.Id == id);

    public async Task<Employe> AddAsync(Employe e)
    {
        _ctx.Employes.Add(e);
        await _ctx.SaveChangesAsync();
        return e;
    }

    public async Task UpdateAsync(Employe e)
    {
        var existing = await _ctx.Employes.FindAsync(e.Id)
            ?? throw new KeyNotFoundException($"Employé {e.Id} introuvable");

        if (existing.Salaire != e.Salaire)
        {
            _ctx.HistoriqueSalaires.Add(new HistoriqueSalaire
            {
                EmployeId = e.Id,
                AncienSalaire = existing.Salaire,
                NouveauSalaire = e.Salaire,
                Motif = "Modification manuelle"
            });
        }

        _ctx.Entry(existing).CurrentValues.SetValues(e);
        await _ctx.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var e = await _ctx.Employes.FindAsync(id);
        if (e != null)
        {
            _ctx.Employes.Remove(e);
            await _ctx.SaveChangesAsync();
        }
    }

    public async Task<string> GenerateMatriculeAsync()
    {
        var year = System.DateTime.Now.Year;
        var count = await _ctx.Employes.CountAsync() + 1;
        return $"EMP{year}-{count:D4}";
    }
}
