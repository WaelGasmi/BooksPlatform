using MediaLib.Api.Data;
using MediaLib.Api.Infrastructure;
using MediaLib.Api.Models;
using MediaLib.Shared.Dto;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Api.Services;

public sealed class EmpruntService(MediaLibDbContext db) : IEmpruntService
{
    private const int DureeEmpruntJours = 21;
    private const int MaximumEmpruntsEnCours = 5;

    public async Task<EmpruntDto> EmprunterAsync(string utilisateurId, int livreId, CancellationToken ct = default)
    {
        var utilisateur = await db.Users.FirstOrDefaultAsync(u => u.Id == utilisateurId, ct)
            ?? throw new RessourceIntrouvableException("Utilisateur introuvable.");
        if (!utilisateur.EstActif)
            throw new AccesRefuseException("Ce compte est désactivé.");

        var enCours = await db.Emprunts.CountAsync(e => e.UtilisateurId == utilisateurId && e.DateRetourEffective == null, ct);
        if (enCours >= MaximumEmpruntsEnCours)
            throw new RegleMetierException($"Un utilisateur ne peut pas avoir plus de {MaximumEmpruntsEnCours} emprunts en cours.");

        var livre = await db.Livres.FirstOrDefaultAsync(l => l.Id == livreId, ct)
            ?? throw new RessourceIntrouvableException("Livre introuvable.");
        if (livre.NombreDisponibles <= 0)
            throw new ConflitException("Aucun exemplaire de ce livre n'est disponible.");

        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        try
        {
            livre.NombreDisponibles--;
            var emprunt = new Emprunt
            {
                LivreId = livre.Id,
                Livre = livre,
                UtilisateurId = utilisateur.Id,
                Utilisateur = utilisateur,
                DateEmprunt = DateTime.UtcNow,
                DateRetourPrevue = DateTime.UtcNow.AddDays(DureeEmpruntJours)
            };
            db.Emprunts.Add(emprunt);
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return emprunt.ToDto();
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            throw;
        }
    }

    public async Task<IReadOnlyList<EmpruntDto>> ObtenirMesEmpruntsAsync(string utilisateurId, CancellationToken ct = default)
    {
        var emprunts = await RequeteEmprunts()
            .Where(e => e.UtilisateurId == utilisateurId)
            .OrderBy(e => e.DateRetourEffective != null)
            .ThenByDescending(e => e.DateEmprunt)
            .ToListAsync(ct);
        return emprunts.Select(e => e.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<EmpruntDto>> ObtenirTousAsync(bool? enRetard, string? utilisateurId, CancellationToken ct = default)
    {
        var requete = RequeteEmprunts();
        if (enRetard == true)
        {
            var maintenant = DateTime.UtcNow;
            requete = requete.Where(e => e.DateRetourEffective == null && e.DateRetourPrevue < maintenant);
        }
        if (!string.IsNullOrWhiteSpace(utilisateurId))
            requete = requete.Where(e => e.UtilisateurId == utilisateurId);

        var emprunts = await requete
            .OrderBy(e => e.DateRetourEffective != null)
            .ThenBy(e => e.DateRetourPrevue)
            .ToListAsync(ct);
        return emprunts.Select(e => e.ToDto()).ToList();
    }

    public async Task<EmpruntDto> EnregistrerRetourAsync(int empruntId, string utilisateurId, bool estStaff, CancellationToken ct = default)
    {
        var emprunt = await RequeteEmprunts().FirstOrDefaultAsync(e => e.Id == empruntId, ct)
            ?? throw new RessourceIntrouvableException("Emprunt introuvable.");

        if (emprunt.DateRetourEffective is not null)
            throw new ConflitException("Ce livre a déjà été retourné.");
        if (!estStaff && emprunt.UtilisateurId != utilisateurId)
            throw new AccesRefuseException("Vous ne pouvez pas enregistrer le retour d'un emprunt qui ne vous appartient pas.");

        emprunt.DateRetourEffective = DateTime.UtcNow;
        emprunt.Livre.NombreDisponibles = Math.Min(emprunt.Livre.NombreExemplaires, emprunt.Livre.NombreDisponibles + 1);
        await db.SaveChangesAsync(ct);
        return emprunt.ToDto();
    }

    private IQueryable<Emprunt> RequeteEmprunts() => db.Emprunts
        .Include(e => e.Livre)
        .Include(e => e.Utilisateur);
}
