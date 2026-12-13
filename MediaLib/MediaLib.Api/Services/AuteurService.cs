using MediaLib.Api.Data;
using MediaLib.Api.Infrastructure;
using MediaLib.Api.Models;
using MediaLib.Shared.Dto;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Api.Services;

public sealed class AuteurService(MediaLibDbContext db) : IAuteurService
{
    public async Task<IReadOnlyList<AuteurDto>> ListerAsync(CancellationToken ct = default)
    {
        var auteurs = await db.Auteurs.AsNoTracking().Include(a => a.Livres)
            .OrderBy(a => a.Nom).ThenBy(a => a.Prenom).ToListAsync(ct);
        return auteurs.Select(a => a.ToDto()).ToList();
    }

    public async Task<AuteurDto> ObtenirAsync(int id, CancellationToken ct = default)
    {
        var auteur = await db.Auteurs.AsNoTracking().Include(a => a.Livres)
            .FirstOrDefaultAsync(a => a.Id == id, ct)
            ?? throw new RessourceIntrouvableException("Auteur introuvable.");
        return auteur.ToDto();
    }

    public async Task<AuteurDto> CreerAsync(AuteurUpsertDto dto, CancellationToken ct = default)
    {
        var auteur = new Auteur
        {
            Nom = dto.Nom.Trim(),
            Prenom = dto.Prenom.Trim(),
            Biographie = string.IsNullOrWhiteSpace(dto.Biographie) ? null : dto.Biographie.Trim()
        };
        db.Auteurs.Add(auteur);
        await db.SaveChangesAsync(ct);
        return auteur.ToDto();
    }

    public async Task<AuteurDto> ModifierAsync(int id, AuteurUpsertDto dto, CancellationToken ct = default)
    {
        var auteur = await db.Auteurs.Include(a => a.Livres).FirstOrDefaultAsync(a => a.Id == id, ct)
            ?? throw new RessourceIntrouvableException("Auteur introuvable.");

        auteur.Nom = dto.Nom.Trim();
        auteur.Prenom = dto.Prenom.Trim();
        auteur.Biographie = string.IsNullOrWhiteSpace(dto.Biographie) ? null : dto.Biographie.Trim();
        await db.SaveChangesAsync(ct);
        return auteur.ToDto();
    }

    public async Task SupprimerAsync(int id, CancellationToken ct = default)
    {
        var auteur = await db.Auteurs.FindAsync([id], ct)
            ?? throw new RessourceIntrouvableException("Auteur introuvable.");

        if (await db.Livres.AnyAsync(l => l.AuteurId == id, ct))
            throw new ConflitException("Impossible de supprimer un auteur lié à au moins un livre.");

        db.Auteurs.Remove(auteur);
        await db.SaveChangesAsync(ct);
    }
}

public sealed class CategorieService(MediaLibDbContext db) : ICategorieService
{
    public async Task<IReadOnlyList<CategorieDto>> ListerAsync(CancellationToken ct = default)
    {
        var categories = await db.Categories.AsNoTracking().Include(c => c.Livres)
            .OrderBy(c => c.Libelle).ToListAsync(ct);
        return categories.Select(c => c.ToDto()).ToList();
    }

    public async Task<CategorieDto> ObtenirAsync(int id, CancellationToken ct = default)
    {
        var categorie = await db.Categories.AsNoTracking().Include(c => c.Livres)
            .FirstOrDefaultAsync(c => c.Id == id, ct)
            ?? throw new RessourceIntrouvableException("Catégorie introuvable.");
        return categorie.ToDto();
    }

    public async Task<CategorieDto> CreerAsync(CategorieUpsertDto dto, CancellationToken ct = default)
    {
        var libelle = dto.Libelle.Trim();
        if (await db.Categories.AnyAsync(c => c.Libelle == libelle, ct))
            throw new ConflitException("Cette catégorie existe déjà.");

        var categorie = new Categorie { Libelle = libelle };
        db.Categories.Add(categorie);
        await db.SaveChangesAsync(ct);
        return categorie.ToDto();
    }

    public async Task<CategorieDto> ModifierAsync(int id, CategorieUpsertDto dto, CancellationToken ct = default)
    {
        var categorie = await db.Categories.Include(c => c.Livres).FirstOrDefaultAsync(c => c.Id == id, ct)
            ?? throw new RessourceIntrouvableException("Catégorie introuvable.");

        var libelle = dto.Libelle.Trim();
        if (await db.Categories.AnyAsync(c => c.Id != id && c.Libelle == libelle, ct))
            throw new ConflitException("Cette catégorie existe déjà.");

        categorie.Libelle = libelle;
        await db.SaveChangesAsync(ct);
        return categorie.ToDto();
    }

    public async Task SupprimerAsync(int id, CancellationToken ct = default)
    {
        var categorie = await db.Categories.FindAsync([id], ct)
            ?? throw new RessourceIntrouvableException("Catégorie introuvable.");

        if (await db.Livres.AnyAsync(l => l.CategorieId == id, ct))
            throw new ConflitException("Impossible de supprimer une catégorie liée à au moins un livre.");

        db.Categories.Remove(categorie);
        await db.SaveChangesAsync(ct);
    }
}
