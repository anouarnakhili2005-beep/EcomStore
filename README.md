# KOVA (EcomStore) — Projet E-Commerce ASP.NET Core MVC

Application web e-commerce de matériel informatique développée dans le cadre du module **Développement .NET** (EMSI) par **Haitam JBILAT** et **Anouar NAKHILI**.

Stack technique : **ASP.NET Core MVC (.NET 10)**, **Entity Framework Core 10**, **SQL Server LocalDB**, **Bootstrap 5** et **Chart.js** (bibliothèques hébergées localement).

---

## Fonctionnalités

### Boutique & Espace Client
- **Accueil (`/Shop/Index`)** : présentation du produit phare, catégories principales, promotions en cours et sélection du catalogue.
- **Catalogue (`/Shop/Catalog`)** : filtres combinés (recherche, catégorie, marque, prix min/max, disponibilité, promotions), 6 critères de tri, pagination et recherche instantanée AJAX (`Ctrl+K`).
- **Fiche produit (`/Shop/Details/{id}`)** : galerie photo multi-angles, référence SKU, ancien prix et remise, stock en temps réel, fiche technique, avis clients (1 à 5 étoiles) et produits similaires.
- **Panier & Favoris AJAX (`/Shop/Cart`, `/Account/Wishlist`)** : tiroir panier latéral + page panier avec suivi de la livraison gratuite dès 1 000 DH, et gestion des favoris en base de données.
- **Checkout & Facturation (`/Shop/Checkout`, `/Shop/OrderConfirmation/{id}`)** : formulaire de livraison au Maroc, validation AJAX des codes promotionnels (`TECH10`, `BIENVENUE15`, `SETUP20`), paiement à la livraison ou simulation CMI, suivi par étapes et facture imprimable.
- **Espace Client (`/Account/...`)** : gestion du profil, changement de mot de passe, historique des commandes et annulation des commandes en attente avec remise en stock automatique.

### Administration (`/Admin/...`)
- **Tableau de bord (`/Admin/Index`)** : 4 indicateurs clés, 3 graphiques Chart.js (chiffre d'affaires 14 jours, ventes par catégorie, répartition des statuts), Top 5 ventes et alertes de stock faible.
- **Gestion complète** : CRUD produits (avec upload d'image), catégories, codes promo, modération des avis, annuaire clients, suivi des commandes (5 statuts + remise en stock transactionnelle) et export CSV UTF-8.

---

## Architecture & Sécurité

- Architecture MVC en couches (`Controllers` -> `Services` -> `AppDbContext`) avec 9 services métier injectés et 8 entités normalisées (`Utilisateur`, `Categorie`, `Produit`, `Commande`, `LigneCommande`, `Avis`, `Favori`, `CodePromo`).
- Hachage PBKDF2 salé (`PasswordHasher<Utilisateur>`), protection CSRF globale (formulaires et requêtes AJAX), cookies `HttpOnly` / `SameSite=Lax`, déconnexion en `POST`, contrôle anti-IDOR sur les factures (HTTP 403), transactions SQL sur les commandes et validation des images téléversées (extension, MIME, taille et octets magiques).

---

## Exécution en local

Prérequis : **.NET 10 SDK** et **SQL Server LocalDB**.

```powershell
git clone https://github.com/anouarnakhili2005-beep/EcomStore.git
cd EcomStore
sqllocaldb start MSSQLLocalDB
dotnet run --project EcomStore\EcomStore.csproj
```

Au premier lancement, les migrations EF Core et les données de démonstration s'appliquent automatiquement. L'application est accessible sur `http://localhost:5167`.

### Comptes et codes promo de test

| Rôle | Email | Mot de passe |
| :--- | :--- | :--- |
| Administrateur | `admin@store.ma` | `Admin123` |
| Client | `client@store.ma` | `Client123` |

Codes promo configurés : `TECH10` (-10 %), `BIENVENUE15` (-15 % dès 1 200 DH), `SETUP20` (-20 % dès 3 000 DH).
