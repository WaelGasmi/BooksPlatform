using MediaLib.Api.Data;
using MediaLib.Api.Infrastructure;
using MediaLib.Api.Models;
using MediaLib.Shared.Dto;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Api.Services;

public sealed class LivreService(MediaLibDbContext db) : ILivreService
{
    public async Task<PageResult<LivreDto>> RechercherAsync(string? recherche, int? categorieId, string? tri,
        int page, int pageSize, CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var requete = db.Livres.AsNoTracking()
            .Include(l => l.Auteur)
            .Include(l => l.Categorie)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(recherche))
        {
            var terme = recherche.Trim();
            requete = requete.Where(l =>
                EF.Functions.Like(l.Titre, $"%{terme}%") ||
                EF.Functions.Like(l.Auteur.Nom, $"%{terme}%") ||
                EF.Functions.Like(l.Auteur.Prenom, $"%{terme}%") ||
                EF.Functions.Like(l.ISBN, $"%{terme}%"));
        }

        if (categorieId is > 0)
            requete = requete.Where(l => l.CategorieId == categorieId);

        requete = tri?.ToLowerInvariant() switch
        {
            "titre_desc" => requete.OrderByDescending(l => l.Titre),
            "annee" => requete.OrderBy(l => l.AnneePublication),
            "annee_desc" => requete.OrderByDescending(l => l.AnneePublication),
            "auteur" => requete.OrderBy(l => l.Auteur.Nom).ThenBy(l => l.Auteur.Prenom),
            "recent" => requete.OrderByDescending(l => l.Id),
            _ => requete.OrderBy(l => l.Titre)
        };

        var total = await requete.CountAsync(ct);
        var livres = await requete.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

        return new PageResult<LivreDto>
        {
            Items = livres.Select(l => l.ToDto()).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public async Task<LivreDetailDto> ObtenirAsync(int id, CancellationToken ct = default)
    {
        var livre = await db.Livres.AsNoTracking()
            .Include(l => l.Auteur)
            .Include(l => l.Categorie)
            .FirstOrDefaultAsync(l => l.Id == id, ct)
            ?? throw new RessourceIntrouvableException("Livre introuvable.");

        var enCours = await db.Emprunts.CountAsync(e => e.LivreId == id && e.DateRetourEffective == null, ct);
        return livre.ToDetailDto(enCours);
    }

    public async Task<LivreDto> CreerAsync(LivreUpsertDto dto, CancellationToken ct = default)
    {
        var isbn = NormaliserIsbn(dto.ISBN);
        if (await db.Livres.AnyAsync(l => l.ISBN == isbn, ct))
            throw new ConflitException("Un livre avec cet ISBN existe déjà.");

        var auteur = await db.Auteurs.FindAsync([dto.AuteurId], ct)
            ?? throw new RegleMetierException("Auteur introuvable.");
        var categorie = await db.Categories.FindAsync([dto.CategorieId], ct)
            ?? throw new RegleMetierException("Catégorie introuvable.");

        var livre = new Livre
        {
            Titre = dto.Titre.Trim(),
            ISBN = isbn,
            Resume = string.IsNullOrWhiteSpace(dto.Resume) ? null : dto.Resume.Trim(),
            AnneePublication = dto.AnneePublication,
            NombreExemplaires = dto.NombreExemplaires,
            NombreDisponibles = dto.NombreExemplaires,
            CouvertureUrl = string.IsNullOrWhiteSpace(dto.CouvertureUrl) ? null : dto.CouvertureUrl.Trim(),
            AuteurId = auteur.Id,
            Auteur = auteur,
            CategorieId = categorie.Id,
            Categorie = categorie
        };

        db.Livres.Add(livre);
        await db.SaveChangesAsync(ct);
        return livre.ToDto();
    }

    public async Task<LivreDto> ModifierAsync(int id, LivreUpsertDto dto, CancellationToken ct = default)
    {
        var livre = await db.Livres
            .Include(l => l.Auteur)
            .Include(l => l.Categorie)
            .FirstOrDefaultAsync(l => l.Id == id, ct)
            ?? throw new RessourceIntrouvableException("Livre introuvable.");

        var isbn = NormaliserIsbn(dto.ISBN);
        if (await db.Livres.AnyAsync(l => l.Id != id && l.ISBN == isbn, ct))
            throw new ConflitException("Un livre avec cet ISBN existe déjà.");

        var auteur = await db.Auteurs.FindAsync([dto.AuteurId], ct)
            ?? throw new RegleMetierException("Auteur introuvable.");
        var categorie = await db.Categories.FindAsync([dto.CategorieId], ct)
            ?? throw new RegleMetierException("Catégorie introuvable.");

        var empruntsEnCours = await db.Emprunts.CountAsync(e => e.LivreId == id && e.DateRetourEffective == null, ct);
        if (dto.NombreExemplaires < empruntsEnCours)
            throw new RegleMetierException(
                $"Impossible de descendre sous {empruntsEnCours} exemplaire(s) : {empruntsEnCours} emprunt(s) sont en cours.");

        livre.Titre = dto.Titre.Trim();
        livre.ISBN = isbn;
        livre.Resume = string.IsNullOrWhiteSpace(dto.Resume) ? null : dto.Resume.Trim();
        livre.AnneePublication = dto.AnneePublication;
        livre.NombreExemplaires = dto.NombreExemplaires;
        livre.NombreDisponibles = dto.NombreExemplaires - empruntsEnCours;
        livre.CouvertureUrl = string.IsNullOrWhiteSpace(dto.CouvertureUrl) ? null : dto.CouvertureUrl.Trim();
        livre.AuteurId = auteur.Id;
        livre.Auteur = auteur;
        livre.CategorieId = categorie.Id;
        livre.Categorie = categorie;

        await db.SaveChangesAsync(ct);
        return livre.ToDto();
    }

    public async Task SupprimerAsync(int id, CancellationToken ct = default)
    {
        var livre = await db.Livres.FindAsync([id], ct)
            ?? throw new RessourceIntrouvableException("Livre introuvable.");

        if (await db.Emprunts.AnyAsync(e => e.LivreId == id, ct))
            throw new ConflitException("Impossible de supprimer un livre qui possède un historique d'emprunts.");

        db.Livres.Remove(livre);
        await db.SaveChangesAsync(ct);
    }

    public static string NormaliserIsbn(string isbn) =>
        new string(isbn.Where(c => !char.IsWhiteSpace(c) && c != '-').ToArray()).ToUpperInvariant();
}
