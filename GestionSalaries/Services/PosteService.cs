using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GestionSalaries.Data;
using GestionSalaries.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionSalaries.Services;

public class PosteService
{
    private readonly AppDbContext _ctx;
    public PosteService(AppDbContext ctx) => _ctx = ctx;

    public Task<List<Poste>> GetAllAsync() =>
        _ctx.Postes.AsNoTracking().OrderBy(p => p.Titre).ToListAsync();

    public async Task<Poste> AddAsync(Poste p)
    {
        _ctx.Postes.Add(p);
        await _ctx.SaveChangesAsync();
        return p;
    }

    public async Task UpdateAsync(Poste p)
    {
        _ctx.Postes.Update(p);
        await _ctx.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var p = await _ctx.Postes.FindAsync(id);
        if (p != null)
        {
            _ctx.Postes.Remove(p);
            await _ctx.SaveChangesAsync();
        }
    }
}
