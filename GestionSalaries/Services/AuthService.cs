using System;
using System.Threading.Tasks;
using GestionSalaries.Data;
using GestionSalaries.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionSalaries.Services;

public class AuthService
{
    private readonly AppDbContext _ctx;
    public Utilisateur? Current { get; private set; }

    public bool IsAuthenticated => Current != null;
    public bool IsAdmin => Current?.Role == RoleUtilisateur.Admin;

    public AuthService(AppDbContext ctx) => _ctx = ctx;

    public async Task<bool> LoginAsync(string username, string password)
    {
        var user = await _ctx.Utilisateurs
            .FirstOrDefaultAsync(u => u.NomUtilisateur == username && u.EstActif);

        if (user == null) return false;
        if (!BCrypt.Net.BCrypt.Verify(password, user.MotDePasseHash)) return false;

        user.DerniereConnexion = DateTime.Now;
        await _ctx.SaveChangesAsync();
        Current = user;
        return true;
    }

    public void Logout() => Current = null;
}
