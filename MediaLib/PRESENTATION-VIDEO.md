# Oxford Library — Scénario de démonstration vidéo

**Durée cible :** 5 à 6 minutes · **Format :** 1920×1080, 30 fps · **Voix off :** français

Application : **http://localhost:5236** — API : **http://localhost:5195**

---

## 1. Comptes de démonstration

| Rôle | Nom affiché | E-mail | Mot de passe |
|---|---|---|---|
| **Membre (utilisateur)** | Ahmed | `ahmed@gmail.com` | `Ahmed.123` |
| **Administrateur** | Wael | `wael@gmail.com` | `Wael.123` |
| Bibliothécaire (secours) | Louis Bernard | `bibliothecaire@medialib.fr` | `Biblio123!` |
| Membre (secours) | Camille Martin | `membre@medialib.fr` | `Membre123!` |
| Admin (secours) | Alice Durand | `admin@medialib.fr` | `Admin123!` |

> Les deux comptes principaux sont **Ahmed** (membre) et **Wael** (administrateur). Ils sont recréés automatiquement par le seeder, même après une réinitialisation de la base.
> Les comptes de secours utilisent le domaine technique `medialib.fr` ; le nom affiché de l'application est **Oxford Library**.
> Respectez les majuscules et le `!` final des mots de passe.

---

## 2. Avant d'enregistrer (5 minutes de préparation)

1. **Démarrer les deux projets** (si ce n'est pas déjà fait) :
   ```powershell
   cd C:\Studies\DotNet\Projects\BooksPlatform\MediaLib\MediaLib.Api
   dotnet run --no-build --launch-profile http

   cd C:\Studies\DotNet\Projects\BooksPlatform\MediaLib\MediaLib.Web
   dotnet run --no-build --launch-profile http
   ```
2. Vérifier que **http://localhost:5236** s'ouvre et que le catalogue affiche bien des livres.
3. **Réinitialiser les données de démo** (recommandé pour une vidéo propre) :
   ```powershell
   # Arrêter l'API (port 5195)
   Get-NetTCPConnection -LocalPort 5195 -State Listen |
     ForEach-Object { Stop-Process -Id $_.OwningProcess -Force }

   # Supprimer la base SQLite (une sauvegarde est possible avant)
   Remove-Item C:\Studies\DotNet\Projects\BooksPlatform\MediaLib\MediaLib.Api\medialib.db*

   # Relancer l'API : elle recrée et re-remplit la base automatiquement
   cd C:\Studies\DotNet\Projects\BooksPlatform\MediaLib\MediaLib.Api
   dotnet run --no-build --launch-profile http
   ```
   La base reseedée contient **30 livres**, **5 comptes** et **1 emprunt en cours** pour Camille Martin (*Les Misérables*).
4. **Navigateur** : Chrome ou Edge en plein écran (`F11`), barre de favoris masquée (`Ctrl+Shift+B`), zoom à **100 %**, un seul onglet, notifications coupées.
5. **OBS** : capture de la fenêtre du navigateur, 1920×1080 / 30 fps, micro testé, curseur visible. Prévoir 1 seconde de pause après chaque clic.
6. **Répétition** : faire un essai complet sans enregistrer, puis enregistrer en une seule prise.

---

## 3. Déroulé minuté

| Temps | Scène | Objectif |
|---|---|---|
| 0:00 – 0:30 | Accueil | Présenter l'application et son but |
| 0:30 – 1:00 | Connexion membre | Montrer l'authentification |
| 1:00 – 1:50 | Catalogue + fiche livre | Recherche, filtres, disponibilité |
| 1:50 – 2:30 | Emprunt + mes emprunts | Enregistrer un prêt |
| 2:30 – 2:55 | Profil + déconnexion | Espace lecteur |
| 2:55 – 3:20 | Connexion admin | Menu adapté au rôle |
| 3:20 – 4:10 | Gestion du catalogue | Ajouter un livre |
| 4:10 – 4:40 | Suivi des emprunts | Enregistrer un retour |
| 4:40 – 5:05 | Administration | Rôles et comptes |
| 5:05 – 5:35 | Clôture | Architecture et conclusion |

---

## 4. Script détaillé

### Scène 1 — Accueil (0:00 – 0:30)

**À l'écran**
1. Ouvrir **http://localhost:5236**.
2. Laisser la page se charger, bouger lentement la souris au-dessus du titre puis des cartes de livres.
3. Survoler une carte de livre pour montrer l'effet de survol.

**Voix off**
> « Bonjour, je vais vous présenter **Oxford Library**, une application de gestion de bibliothèque développée avec ASP.NET Core 10 et Blazor WebAssembly. Nous sommes sur la page d'accueil : elle met en avant les derniers livres ajoutés et donne un accès direct au catalogue. L'interface est entièrement responsive et adopte un design moderne, sobre, avec un accent rouge. »

---

### Scène 2 — Connexion membre (0:30 – 1:00)

**À l'écran**
1. Cliquer sur **Connexion** en haut à droite.
2. Saisir lentement :
   - E-mail : `ahmed@gmail.com`
   - Mot de passe : `Ahmed.123`
3. Cliquer sur **Se connecter**.
4. Attendre l'arrivée sur le profil / accueil connecté.

**Voix off**
> « Je me connecte avec un compte lecteur. L'authentification repose sur ASP.NET Identity et des jetons JWT avec refresh token. Une fois connecté, l'utilisateur accède à son espace personnel : ses emprunts, son profil, et les actions réservées aux membres. »

---

### Scène 3 — Catalogue et fiche livre (1:00 – 1:50)

**À l'écran**
1. Cliquer sur **Catalogue** dans le menu.
2. Dans le champ de recherche, taper `petit prince`, puis valider (`Entrée`).
3. Montrer le filtre **Catégorie** : sélectionner `Jeunesse` puis revenir à `Toutes les catégories`.
4. Cliquer sur la carte **Le Petit Prince**.

**Voix off**
> « Le catalogue permet de rechercher un livre par titre, auteur ou ISBN, de filtrer par catégorie et de trier les résultats. J'ouvre la fiche du Petit Prince : on y trouve le résumé, l'auteur, l'année, l'ISBN, le nombre d'exemplaires et leur disponibilité en temps réel. »

**À l'écran (suite)**
5. Faire défiler la fiche pour montrer les métadonnées et la note sur l'auteur.

---

### Scène 4 — Emprunt et mes emprunts (1:50 – 2:30)

**À l'écran**
1. Cliquer sur **Emprunter** (bouton rouge).
2. Montrer le message de succès.
3. Cliquer sur **Mes emprunts** (menu ou bouton en haut de page).
4. Montrer la liste « En cours », la **date de retour prévue** et l'historique.
5. Ouvrir **Mon profil**, montrer le rôle `Membre`, le statut du compte et le formulaire de modification.

**Voix off**
> « Un clic sur Emprunter enregistre le prêt pour 21 jours et décrémente automatiquement le stock disponible. Dans Mes emprunts, le lecteur retrouve ses lectures en cours, les dates de retour et son historique. Le profil récapitule ses informations, son rôle et l'état de son compte. »

---

### Scène 5 — Déconnexion et connexion admin (2:30 – 3:20)

**À l'écran**
1. Cliquer sur **Déconnexion** en haut à droite.
2. Cliquer sur **Connexion**.
3. Saisir :
   - E-mail : `wael@gmail.com`
   - Mot de passe : `Wael.123`
4. Cliquer sur **Se connecter**.
5. Montrer que le menu affiche maintenant la section **Bibliothèque** : *Gestion du catalogue*, *Suivi des emprunts*, *Administration*.

**Voix off**
> « Je me déconnecte pour passer à l'espace administrateur. Le menu s'adapte automatiquement au rôle de l'utilisateur : les fonctionnalités de gestion n'apparaissent que pour les bibliothécaires et les administrateurs. C'est l'autorisation basée sur les rôles. »

---

### Scène 6 — Gestion du catalogue (3:20 – 4:10)

**À l'écran**
1. Cliquer sur **Gestion du catalogue**.
2. Montrer rapidement les onglets **Livres / Auteurs / Catégories**.
3. Cliquer sur **+ Nouveau livre**.
4. Remplir le formulaire :
   - **Titre** : `Le Secret d'Oxford`
   - **ISBN** : `9780261103573`
   - **Auteur** : `Nothomb Amélie` (liste déroulante)
   - **Catégorie** : `Roman`
   - **Année** : `2025`
   - **Exemplaires** : `2`
   - **Couverture** : `https://covers.openlibrary.org/b/isbn/9780261103573-L.jpg`
   - **Résumé** : `Une intrigue littéraire au cœur des colleges d'Oxford.`
5. Cliquer sur **Enregistrer**.
6. Montrer le message de succès et la nouvelle ligne dans le tableau.

**Voix off**
> « La gestion du catalogue permet d'ajouter, modifier ou supprimer des livres, des auteurs et des catégories. J'ajoute un nouvel ouvrage : je renseigne le titre, l'ISBN, l'auteur, la catégorie, l'année, le nombre d'exemplaires et une couverture. Le formulaire valide les données, notamment la validité de l'ISBN. Après enregistrement, le livre est immédiatement disponible dans le catalogue et empruntable. »

> **Astuce plan B :** si l'URL de couverture ne charge pas (pas d'internet), utiliser `https://picsum.photos/300/450` ou remplacer par la modification d'un livre existant (changer le nombre d'exemplaires).

---

### Scène 7 — Suivi des emprunts et retour (4:10 – 4:40)

**À l'écran**
1. Cliquer sur **Suivi des emprunts**.
2. Montrer les cartes de statistiques : *Emprunts en cours*, *En retard*, *Retours enregistrés*.
3. Cocher **Uniquement les retards** puis décocher.
4. Dans la ligne du **Petit Prince** emprunté par Ahmed, cliquer sur **Retour**.
5. Montrer le message : « Retour enregistré. L'exemplaire est de nouveau disponible. »

**Voix off**
> « Le suivi des emprunts donne une vue globale à la bibliothèque : emprunts en cours, retards et retours enregistrés. J'enregistre le retour du livre emprunté tout à l'heure : l'exemplaire redevient automatiquement disponible dans le catalogue. »

---

### Scène 8 — Administration des utilisateurs (4:40 – 5:05)

**À l'écran**
1. Cliquer sur **Administration**.
2. Montrer le tableau des comptes : nom, e-mail, date d'inscription, rôle, statut.
3. Survoler le sélecteur de rôle (ne pas modifier le compte admin).
4. Montrer les boutons **Désactiver / Activer** (sans cliquer, ou sur un compte de test uniquement).

**Voix off**
> « Enfin, l'administration des utilisateurs permet de gérer les rôles — membre, bibliothécaire, administrateur — et d'activer ou de désactiver un compte. Les comptes désactivés ne peuvent plus se connecter. »

---

### Scène 9 — Clôture et architecture (5:05 – 5:35)

**À l'écran**
1. Revenir à l'accueil via le logo **Oxford Library**.
2. Optionnel : afficher une diapositive avec le schéma d'architecture.

**Voix off**
> « Pour conclure, Oxford Library repose sur une architecture claire : une API REST en ASP.NET Core 10, une interface Blazor WebAssembly, une base de données SQLite avec Entity Framework Core, et une sécurité basée sur ASP.NET Identity, JWT et la gestion des rôles. L'application couvre le parcours complet : consultation du catalogue, emprunt, retour, gestion du catalogue et administration des utilisateurs. Merci de votre attention. »

**Diapositive / points à montrer (si utilisée)**
- `MediaLib.Api` — API REST, EF Core, SQLite, Identity, JWT + refresh tokens
- `MediaLib.Web` + `MediaLib.Web.Client` — Blazor Web App, rendu interactif WebAssembly
- `MediaLib.Shared` — DTO et validation partagés
- Rôles : `Membre`, `Bibliothecaire`, `Admin`
- Sécurité : mots de passe hachés, autorisation par rôle, jetons à durée limitée

---

## 5. Plan B et pièges à éviter

- **Le bouton Emprunter est gris** : le livre n'a plus d'exemplaire. Enregistrer un retour via le compte admin, ou réinitialiser la base.
- **« 5 emprunts maximum »** : Ahmed a déjà 5 prêts. Choisir l'autre compte ou réinitialiser la base.
- **Connexion refusée** : vérifier les majuscules et le `!` ; après plusieurs essais, attendre une minute (limitation de débit sur l'authentification).
- **ISBN refusé** : utiliser un ISBN-13 valide, par exemple `9780261103573` ou `9782070368228`.
- **URL de couverture refusée** : elle doit commencer par `https://`.
- **Page blanche après modification** : faire `Ctrl+F5` (le navigateur garde parfois l'ancien CSS/JS en cache).
- **Ne pas montrer** : terminal avec chemins personnels, gestionnaire de mots de passe, autres onglets.
- **Rythme** : cliquer lentement, attendre la fin des chargements, garder le curseur immobile pendant les explications.

---

## 6. Check-list finale avant l'enregistrement

- [ ] API (5195) et application (5236) démarrées et testées
- [ ] Base reseedée (30 livres, 1 emprunt de démonstration)
- [ ] Les comptes testés : Ahmed (membre), Wael (admin), bibliothécaire
- [ ] `Le Petit Prince` disponible (ou autre livre choisi)
- [ ] Navigateur en plein écran, zoom 100 %, favoris masqués
- [ ] OBS configuré, micro testé, notification « Ne pas déranger » activée
- [ ] Scénario répété une fois
- [ ] Enregistrement lancé, puis une seule prise
