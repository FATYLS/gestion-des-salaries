using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GestionSalaries.Data;
using GestionSalaries.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionSalaries.Services;

public class HistoriqueService
{
    private readonly AppDbContext _ctx;
    public HistoriqueService(AppDbContext ctx) => _ctx = ctx;

    public Task<List<HistoriqueSalaire>> GetAllAsync(int? employeId = null)
    {
        IQueryable<HistoriqueSalaire> q = _ctx.HistoriqueSalaires
            .Include(h => h.Employe)
            .AsNoTracking();

        if (employeId.HasValue) q = q.Where(h => h.EmployeId == employeId);

        return q.OrderByDescending(h => h.DateChangement).ToListAsync();
    }
}
