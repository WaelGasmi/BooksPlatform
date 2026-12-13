using MediaLib.Api.Data;
using MediaLib.Api.Models;
using MediaLib.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MediaLib.Api.Data;

/// <summary>Applique les migrations et insère les données de démonstration.</summary>
public static class DbSeeder
{
    public static async Task InitialiserAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<MediaLibDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Utilisateur>>();

        await db.Database.MigrateAsync();

        foreach (var role in Roles.Tous)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        if (!await db.Auteurs.AnyAsync())
        {
            db.Auteurs.AddRange(
                Auteur("Hugo", "Victor", "Écrivain romantique français, auteur des Misérables et de Notre-Dame de Paris."),
                Auteur("Nothomb", "Amélie", "Romancière belge contemporaine, connue pour son style ironique et incisif."),
                Auteur("Camus", "Albert", "Écrivain et philosophe français, prix Nobel de littérature en 1957."),
                Auteur("Orwell", "George", "Écrivain britannique, auteur de 1984 et de La Ferme des animaux."),
                Auteur("de Beauvoir", "Simone", "Philosophe et écrivaine française, figure majeure du féminisme."),
                Auteur("Dumas", "Alexandre", "Romancier et dramaturge français, maître du roman de cape et d'épée."),
                Auteur("Christie", "Agatha", "Reine du roman policier, créatrice d'Hercule Poirot et de Miss Marple."),
                Auteur("de Saint-Exupéry", "Antoine", "Aviateur et écrivain français, auteur du Petit Prince."),
                Auteur("Verne", "Jules", "Pionnier français de la science-fiction et du roman d'aventures."),
                Auteur("Condé", "Maryse", "Écrivaine guadeloupéenne, voix majeure de la littérature francophone."));
            await db.SaveChangesAsync();
        }

        if (!await db.Categories.AnyAsync())
        {
            db.Categories.AddRange(
                new Categorie { Libelle = "Roman" },
                new Categorie { Libelle = "Science-fiction" },
                new Categorie { Libelle = "Policier" },
                new Categorie { Libelle = "Histoire" },
                new Categorie { Libelle = "Jeunesse" });
            await db.SaveChangesAsync();
        }

        if (!await db.Livres.AnyAsync())
        {
            var auteurs = await db.Auteurs.OrderBy(a => a.Id).ToListAsync();
            var categories = await db.Categories.OrderBy(c => c.Id).ToListAsync();
            var livres = new (string Titre, int Auteur, int Categorie, int Annee, string Resume)[]
            {
                ("Les Misérables", 0, 0, 1862, "Le destin de Jean Valjean, ancien bagnard, dans la France du XIXe siècle."),
                ("Notre-Dame de Paris", 0, 0, 1831, "Quasimodo, Esmeralda et la cathédrale au cœur du Paris médiéval."),
                ("Quatrevingt-treize", 0, 3, 1874, "Roman historique sur la Révolution française et la Vendée."),
                ("Stupeur et Tremblements", 1, 0, 1999, "Le récit drôle et cruel d'une expérience professionnelle au Japon."),
                ("Hygiène de l'assassin", 1, 0, 1992, "Un entretien littéraire qui tourne au règlement de comptes."),
                ("Robert des noms propres", 1, 0, 2002, "Portrait d'une jeune fille en quête d'identité."),
                ("L'Étranger", 2, 0, 1942, "Meursault, l'absurde et le soleil d'Alger."),
                ("La Peste", 2, 0, 1947, "Oran touchée par l'épidémie, entre révolte et solidarité."),
                ("L'Homme révolté", 2, 3, 1951, "Essai sur la révolte métaphysique et politique."),
                ("La Chute", 2, 0, 1956, "Un monologue confessionnel au cœur d'Amsterdam."),
                ("1984", 3, 1, 1949, "Une dystopie totalitaire où Big Brother surveille tout."),
                ("La Ferme des animaux", 3, 0, 1945, "Fable politique sur la trahison des idéaux révolutionnaires."),
                ("Hommage à la Catalogne", 3, 3, 1938, "Témoignage de la guerre d'Espagne."),
                ("Le Deuxième Sexe", 4, 3, 1949, "Essai fondateur sur la condition féminine."),
                ("Les Mandarins", 4, 0, 1954, "Roman sur les intellectuels de l'après-guerre."),
                ("Les Trois Mousquetaires", 5, 0, 1844, "D'Artagnan et ses compagnons au service du roi."),
                ("Le Comte de Monte-Cristo", 5, 0, 1844, "Une immense histoire de trahison et de vengeance."),
                ("Vingt ans après", 5, 0, 1845, "La suite des Trois Mousquetaires, entre guerre et politique."),
                ("Mort sur le Nil", 6, 2, 1937, "Hercule Poirot enquête sur un meurtre en croisière."),
                ("Le Meurtre de Roger Ackroyd", 6, 2, 1926, "Un crime de village et un dénouement célèbre."),
                ("Ils étaient dix", 6, 2, 1939, "Dix personnes isolées sur une île, accusées par une voix."),
                ("Le Crime de l'Orient-Express", 6, 2, 1934, "Un meurtre dans un train bloqué par la neige."),
                ("Le Petit Prince", 7, 4, 1943, "Un conte poétique sur l'amitié, l'amour et le sens de la vie."),
                ("Vol de nuit", 7, 0, 1931, "L'épopée des pilotes de l'Aéropostale."),
                ("Terre des hommes", 7, 3, 1939, "Réflexions sur l'aviation, la fraternité et la condition humaine."),
                ("Vingt Mille Lieues sous les mers", 8, 1, 1870, "Le capitaine Nemo et le Nautilus à travers les océans."),
                ("Le Tour du monde en quatre-vingts jours", 8, 4, 1872, "Phileas Fogg parie qu'il peut faire le tour du monde."),
                ("De la Terre à la Lune", 8, 1, 1865, "Un projet audacieux pour envoyer des hommes vers la Lune."),
                ("Ségou", 9, 3, 1984, "Saga familiale entre Afrique et Amériques."),
                ("Moi, Tituba sorcière...", 9, 0, 1986, "Le destin d'une esclave accusée de sorcellerie.")
            };

            for (var i = 0; i < livres.Length; i++)
            {
                var (titre, auteur, categorie, annee, resume) = livres[i];
                var exemplaires = 1 + (i % 5);
                db.Livres.Add(new Livre
                {
                    Titre = titre,
                    ISBN = GenererIsbn(i + 1),
                    Resume = resume,
                    AnneePublication = annee,
                    NombreExemplaires = exemplaires,
                    NombreDisponibles = exemplaires,
                    AuteurId = auteurs[auteur % auteurs.Count].Id,
                    CategorieId = categories[categorie % categories.Count].Id
                });
            }

            await db.SaveChangesAsync();
        }

        await CreerUtilisateurAsync(userManager, "membre@medialib.fr", "Membre123!", "Martin", "Camille", Roles.Membre);
        await CreerUtilisateurAsync(userManager, "bibliothecaire@medialib.fr", "Biblio123!", "Bernard", "Louis", Roles.Bibliothecaire);
        await CreerUtilisateurAsync(userManager, "admin@medialib.fr", "Admin123!", "Durand", "Alice", Roles.Admin);

        // Comptes personnalisés pour la démonstration
        await CreerUtilisateurAsync(userManager, "ahmed@gmail.com", "Ahmed.123", "", "Ahmed", Roles.Membre);
        await CreerUtilisateurAsync(userManager, "wael@gmail.com", "Wael.123", "", "Wael", Roles.Admin);

        await SeedEmpruntsAsync(db, userManager);
    }

    private static Auteur Auteur(string nom, string prenom, string biographie) =>
        new() { Nom = nom, Prenom = prenom, Biographie = biographie };

    private static async Task CreerUtilisateurAsync(UserManager<Utilisateur> userManager, string email,
        string motDePasse, string nom, string prenom, string role)
    {
        var utilisateur = await userManager.FindByEmailAsync(email);
        if (utilisateur is not null) return;

        utilisateur = new Utilisateur
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            Nom = nom,
            Prenom = prenom,
            DateInscription = DateTime.UtcNow,
            EstActif = true
        };

        var resultat = await userManager.CreateAsync(utilisateur, motDePasse);
        if (resultat.Succeeded)
            await userManager.AddToRoleAsync(utilisateur, role);
    }

    private static async Task SeedEmpruntsAsync(MediaLibDbContext db, UserManager<Utilisateur> userManager)
    {
        if (await db.Emprunts.AnyAsync()) return;

        var membre = await userManager.FindByEmailAsync("membre@medialib.fr");
        var livres = await db.Livres.OrderBy(l => l.Id).Take(3).ToListAsync();
        if (membre is null || livres.Count < 3) return;

        var maintenant = DateTime.UtcNow;

        livres[0].NombreDisponibles = Math.Max(0, livres[0].NombreDisponibles - 1);
        db.Emprunts.Add(new Emprunt
        {
            LivreId = livres[0].Id,
            UtilisateurId = membre.Id,
            DateEmprunt = maintenant.AddDays(-5),
            DateRetourPrevue = maintenant.AddDays(16)
        });

        livres[1].NombreDisponibles = Math.Max(0, livres[1].NombreDisponibles - 1);
        db.Emprunts.Add(new Emprunt
        {
            LivreId = livres[1].Id,
            UtilisateurId = membre.Id,
            DateEmprunt = maintenant.AddDays(-30),
            DateRetourPrevue = maintenant.AddDays(-9)
        });

        db.Emprunts.Add(new Emprunt
        {
            LivreId = livres[2].Id,
            UtilisateurId = membre.Id,
            DateEmprunt = maintenant.AddDays(-60),
            DateRetourPrevue = maintenant.AddDays(-39),
            DateRetourEffective = maintenant.AddDays(-40)
        });

        await db.SaveChangesAsync();
    }

    /// <summary>Construit un ISBN-13 valide et déterministe à partir d'un numéro.</summary>
    private static string GenererIsbn(int numero)
    {
        var base12 = $"978{numero:D9}";
        var somme = 0;
        for (var i = 0; i < 12; i++)
            somme += i % 2 == 0 ? base12[i] - '0' : (base12[i] - '0') * 3;
        var cle = (10 - somme % 10) % 10;
        return $"{base12}{cle}";
    }
}
