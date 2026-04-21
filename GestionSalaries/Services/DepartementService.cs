using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GestionSalaries.Data;
using GestionSalaries.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionSalaries.Services;

public class DepartementService
{
    private readonly AppDbContext _ctx;
    public DepartementService(AppDbContext ctx) => _ctx = ctx;

    public Task<List<Departement>> GetAllAsync() =>
        _ctx.Departements.AsNoTracking().OrderBy(d => d.Nom).ToListAsync();

    public async Task<Departement> AddAsync(Departement d)
    {
        _ctx.Departements.Add(d);
        await _ctx.SaveChangesAsync();
        return d;
    }

    public async Task UpdateAsync(Departement d)
    {
        _ctx.Departements.Update(d);
        await _ctx.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var d = await _ctx.Departements.FindAsync(id);
        if (d != null)
        {
            _ctx.Departements.Remove(d);
            await _ctx.SaveChangesAsync();
        }
    }
}
