# MediaLib — Gestion de bibliothèque

Application complète de gestion de médiathèque : **API Web ASP.NET Core 10**, **interface Blazor Web App (WebAssembly)** et **bibliothèque de contrats partagée**. Le projet répond au cahier des charges « Web API + Blazor » : catalogue, auteurs, catégories, emprunts, authentification Identity/JWT, rôles et administration.

---

## Architecture

| Projet | Type | Rôle |
|---|---|---|
| `MediaLib.Shared` | Bibliothèque .NET | DTO, validateurs, constantes de rôles et de politiques. Aucune dépendance EF. |
| `MediaLib.Api` | ASP.NET Core Web API | EF Core + SQLite, Identity, JWT, services métier, contrôleurs REST, OpenAPI/Scalar. |
| `MediaLib.Web` | Blazor Web App (hôte) | Coquille serveur, rendu WebAssembly sans prérendu, ressources statiques. |
| `MediaLib.Web.Client` | Blazor WebAssembly | Pages, composants, client HTTP, authentification côté navigateur. |

Le client Blazor ne manipule **que les DTO de `MediaLib.Shared`** : aucune entité EF n’est exposée ni référencée par l’interface.

```
Navigateur ──(JWT Bearer)──> MediaLib.Api ──EF Core──> SQLite (medialib.db)
     │
     └── Blazor WebAssembly (MediaLib.Web.Client)
```

---

## Prérequis

- [.NET SDK 10](https://dotnet.microsoft.com/) (`dotnet --version` ≥ 10)
- Un navigateur récent
- Facultatif : `dotnet-ef` pour régénérer les migrations

---

## Démarrage rapide

Depuis le dossier `MediaLib` :

```powershell
# 1. Restaurer et compiler
dotnet build MediaLib.sln

# 2. Lancer l'API (migre et initialise la base au démarrage)
dotnet run --project MediaLib.Api

# 3. Dans un second terminal, lancer l'interface Blazor
dotnet run --project MediaLib.Web
```

| Service | URL |
|---|---|
| Interface Blazor | http://localhost:5236 |
| API | http://localhost:5195 |
| Documentation OpenAPI (Scalar) | http://localhost:5195/scalar/v1 |
| Schéma OpenAPI JSON | http://localhost:5195/openapi/v1.json |

La base SQLite `MediaLib.Api/medialib.db` est créée et migrée automatiquement au premier lancement, puis peuplée avec un jeu de démonstration (10 auteurs, 5 catégories, 30 livres, 3 comptes, 3 emprunts). Pour repartir de zéro, arrêter l’API puis supprimer `medialib.db` (et les fichiers `-wal`/`-shm` associés).

### Comptes de démonstration

| Rôle | E-mail | Mot de passe |
|---|---|---|
| Membre | `membre@medialib.fr` | `Membre123!` |
| Bibliothécaire | `bibliothecaire@medialib.fr` | `Biblio123!` |
| Admin | `admin@medialib.fr` | `Admin123!` |

---

## Fonctionnalités

### Catalogue
- Liste paginée avec recherche (titre, auteur, ISBN), filtre par catégorie et tri (`titre`, `titre_desc`, `annee`, `annee_desc`, `auteur`, `recent`).
- Fiche détaillée d’un livre : résumé, auteur, catégorie, exemplaires disponibles, emprunts en cours.
- CRUD livres, auteurs et catégories réservé aux rôles `Bibliothecaire` et `Admin`.

### Emprunts
- Emprunt d’un livre par un utilisateur authentifié (`Membre`, `Bibliothecaire`, `Admin`).
- Durée fixe de **21 jours**, date de retour prévue calculée côté serveur.
- Maximum **5 emprunts actifs** par utilisateur.
- Refus si **aucun exemplaire disponible**.
- Retour enregistré par le personnel (`Bibliothecaire`/`Admin`), avec remise à disposition de l’exemplaire.
- Suivi de tous les emprunts avec filtre « en retard ».

### Authentification et rôles
- ASP.NET Core Identity (`Utilisateur : IdentityUser` avec `Nom`, `Prenom`, `DateInscription`).
- Rôles : `Anonyme`, `Membre`, `Bibliothecaire`, `Admin`.
- Access token JWT **15 minutes** + **refresh token** à rotation (l’ancien est révoqué à chaque renouvellement).
- Politique de mot de passe : 8 caractères minimum, une majuscule, un chiffre.
- Verrouillage du compte après **5 échecs** (15 minutes).
- Limitation de débit sur `/api/auth/*` (10 requêtes/minute par fenêtre).
- Politiques nommées : `PeutGererCatalogue`, `PeutEmprunter`, `EstAdmin`.
- Vérification de propriété : un membre ne voit et ne gère que ses propres emprunts.

### Administration
- Liste des utilisateurs, rôle et statut d’activation.
- Changement de rôle, activation/désactivation d’un compte.
- Protection contre la désactivation ou le retrait du rôle de son propre compte Admin.

### Règles métier appliquées côté service
| Règle | Comportement |
|---|---|
| 5 emprunts actifs maximum | `400 Bad Request` |
| Aucun exemplaire disponible | `409 Conflict` |
| ISBN-10/ISBN-13 valide et unique | `400` (format) / `409` (doublon) |
| Suppression d’un auteur/catégorie lié à des livres | `409 Conflict` |
| Suppression d’un livre avec historique d’emprunts | `409 Conflict` |
| Date de retour automatique | +21 jours |

---

## API REST

Tous les endpoints renvoient du JSON. Les erreurs suivent le format `ProblemDetails` (`detail`, `title`, `status`).

### Authentification
| Méthode | Route | Accès | Description |
|---|---|---|---|
| `POST` | `/api/auth/inscription` | Anonyme | Crée un compte `Membre` (201 + `Location`) |
| `POST` | `/api/auth/connexion` | Anonyme | Renvoie access + refresh tokens |
| `POST` | `/api/auth/refresh` | Anonyme | Rotation des jetons |
| `POST` | `/api/auth/deconnexion` | Anonyme | Révoque le refresh token (204) |
| `GET` | `/api/auth/moi` | Authentifié | Profil courant |

### Livres
| Méthode | Route | Accès |
|---|---|---|
| `GET` | `/api/livres?recherche=&categorieId=&tri=&page=&pageSize=` | Anonyme |
| `GET` | `/api/livres/{id}` | Anonyme |
| `POST` | `/api/livres` | `PeutGererCatalogue` |
| `PUT` | `/api/livres/{id}` | `PeutGererCatalogue` |
| `DELETE` | `/api/livres/{id}` | `PeutGererCatalogue` |

### Auteurs et catégories
| Méthode | Route | Accès |
|---|---|---|
| `GET` | `/api/auteurs`, `/api/auteurs/{id}` | Anonyme |
| `POST`/`PUT`/`DELETE` | `/api/auteurs…` | `PeutGererCatalogue` |
| `GET` | `/api/categories` | Anonyme |
| `POST`/`PUT`/`DELETE` | `/api/categories…` | `PeutGererCatalogue` |

### Emprunts
| Méthode | Route | Accès |
|---|---|---|
| `POST` | `/api/emprunts` | `PeutEmprunter` |
| `GET` | `/api/emprunts/moi` | `PeutEmprunter` |
| `POST` | `/api/emprunts/{id}/retour` | `PeutGererCatalogue` |
| `GET` | `/api/emprunts?enRetard=&utilisateurId=` | `PeutGererCatalogue` |

### Utilisateurs
| Méthode | Route | Accès |
|---|---|---|
| `GET` | `/api/utilisateurs` | `EstAdmin` |
| `PUT` | `/api/utilisateurs/moi` | Authentifié |
| `PUT` | `/api/utilisateurs/{id}/role` | `EstAdmin` |
| `PUT` | `/api/utilisateurs/{id}/activation` | `EstAdmin` |

---

## Interface Blazor

| Page | Route | Accès |
|---|---|---|
| Accueil | `/` | Tous |
| Catalogue | `/catalogue` | Tous |
| Détail d’un livre | `/livres/{id}` | Tous |
| Connexion / Inscription | `/connexion`, `/inscription` | Anonyme |
| Mes emprunts | `/mes-emprunts` | Authentifié |
| Mon profil | `/profil` | Authentifié |
| Gestion du catalogue | `/gestion/catalogue` | Bibliothécaire, Admin |
| Suivi des emprunts | `/gestion/emprunts` | Bibliothécaire, Admin |
| Administration | `/administration` | Admin |

- `CascadingAuthenticationState`, `AuthorizeRouteView`, `AuthorizeView` et `[Authorize]` protègent les pages et masquent les menus selon le rôle.
- Redirection vers `/connexion?returnUrl=…` puis retour automatique à la page demandée.
- Le client rafraîchit proactivement un access token expiré et réagit aux réponses `401` en rejouant la requête après rotation du refresh token.

### Stockage des jetons — risques XSS / CSRF

Les jetons sont conservés dans le `localStorage` du navigateur (`medialib.access_token`, `medialib.refresh_token`). Ce choix est simple et adapté à une démonstration, mais il présente des risques à documenter :

- **XSS** : un script injecté peut lire le `localStorage` et exfiltrer les jetons. Mitigations : échappement systématique par Razor, pas d’injection HTML non sûre, CSP stricte en production, audit des dépendances. Une alternative plus robuste est un cookie `HttpOnly` + `Secure` + `SameSite`, au prix d’une protection CSRF explicite.
- **CSRF** : l’API attend un en-tête `Authorization: Bearer`, jamais un cookie de session. Une requête intersite ne peut donc pas joindre automatiquement le jeton ; le risque CSRF est très faible. Si les jetons passaient en cookies, il faudrait ajouter un jeton anti-CSRF.
- En production : HTTPS obligatoire, clé de signature JWT secrète et longue (variable d’environnement), rotation des refresh tokens (déjà implémentée), durée de vie courte de l’access token (15 min).

---

## Structure du dépôt

```
MediaLib/
├─ MediaLib.sln
├─ MediaLib.Api/
│  ├─ Controllers/        # Auth, Livres, Auteurs/Catégories, Emprunts, Utilisateurs
│  ├─ Services/           # Logique métier + TokenService/AuthService
│  ├─ Models/             # Entités EF Core et RefreshToken
│  ├─ Data/               # DbContext, DbSeeder
│  ├─ Infrastructure/     # JWT, exceptions, middleware ProblemDetails, mapping
│  ├─ Migrations/         # Migration InitialCreate
│  └─ Program.cs          # Identity, JWT, policies, CORS, rate limiting, OpenAPI
├─ MediaLib.Shared/
│  ├─ Dto/                # Contrats partagés (livres, emprunts, auth, utilisateurs)
│  ├─ Roles.cs            # Rôles et noms de politiques
│  └─ IsbnAttribute.cs    # Validation ISBN-10/13
├─ MediaLib.Web/          # Hôte Blazor (App.razor, app.css, wwwroot)
└─ MediaLib.Web.Client/
   ├─ Pages/              # Toutes les pages Blazor
   ├─ Layout/             # MainLayout, NavMenu, RedirectToLogin
   ├─ Services/           # TokenStore, ApiClient, JwtAuthenticationStateProvider
   └─ Routes.razor        # Routeur + AuthorizeRouteView
```

---

## Ouvrir la documentation OpenAPI

L’API expose un document OpenAPI complet (résumés, codes de réponse, schémas) et l’interface **Scalar** :

```
http://localhost:5195/scalar/v1
```

Le JSON brut reste accessible sur `http://localhost:5195/openapi/v1.json`.

---

## Vérifications effectuées

- Compilation de la solution : **0 erreur, 0 avertissement**.
- Migration EF Core appliquée et base peuplée au démarrage.
- Parcours API testés : catalogue paginé, connexion des trois rôles, profil, création et retour d’emprunt, refresh token, refus `403`, conflits `409`, validation `400`, verrouillage après 5 échecs.
- Parcours Blazor testés dans un navigateur : redirection anonyme avec `returnUrl`, connexion membre et retour vers « Mes emprunts », accès refusé aux pages staff, déconnexion, connexion admin, pages Administration / Gestion du catalogue / Suivi des emprunts, fiche livre anonyme.

---

## Notes

- Le projet cible `net10.0` (SDK .NET 10 ou supérieur).
- La base est SQLite pour rester autonome ; la couche EF Core est compatible avec SQL Server/PostgreSQL moyennant le provider et la chaîne de connexion.
- Les URLs et origines CORS sont définies dans `MediaLib.Api/appsettings.json` et `MediaLib.Web.Client/wwwroot/appsettings.json`.
