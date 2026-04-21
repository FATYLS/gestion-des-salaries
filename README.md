# Gestion des Salariés

Application **desktop moderne** de gestion des salariés (CRUD, auth, dashboard, exports).

> Note : la stack initialement demandée **VB.NET / C# WinForms + Bunifu** ne tourne **que sur Windows**.
> Comme le développement cible macOS, l'équivalent **cross-platform et moderne** a été utilisé : **C# / .NET 8 / Avalonia UI 11 / Material Design**.
> Le code C# et la base **SQL Server** restent identiques. Il est possible de recompiler tel quel pour Windows (`dotnet publish -r win-x64`).

---

## Stack technique

| Composant | Technologie |
|---|---|
| Langage | C# 12 / .NET 8 |
| UI | Avalonia UI 11.2 + Material.Avalonia (thème Material Design) |
| Icônes | Material.Icons.Avalonia |
| Architecture | MVVM (CommunityToolkit.Mvvm) |
| ORM | Entity Framework Core 8 (SQL Server provider) |
| Base de données | SQL Server 2022 (Windows) / Azure SQL Edge (Docker - Mac/Linux) |
| Authentification | BCrypt.Net (hash des mots de passe) |
| Graphiques | LiveChartsCore |
| Export | ClosedXML (Excel) + QuestPDF (PDF) |
| DI | Microsoft.Extensions.DependencyInjection |

---

## Fonctionnalités

- **Authentification** sécurisée (hash BCrypt) + rôles Admin / Utilisateur
- **Dashboard** avec indicateurs clés, graphique en colonnes (salariés/département) et camembert (statuts)
- **CRUD Salariés** complet : ajout, modification, suppression, photo, tri
- **Recherche** multi-critères (nom, prénom, matricule, email) + **filtres** (département, poste)
- **Gestion des Départements** (CRUD)
- **Gestion des Postes** avec salaire de base (CRUD)
- **Historique des salaires** : toute modification de salaire est automatiquement tracée
- **Export Excel** (formaté, avec en-têtes colorés)
- **Export PDF** (mise en page professionnelle, tableaux zébrés, pagination)
- Interface moderne avec sidebar, gradient, cards et thème Material Design

---

## Prérequis

- **.NET 8 SDK** ([télécharger](https://dotnet.microsoft.com/download/dotnet/8.0))
- **Docker Desktop** (pour SQL Server local sur macOS / Linux)
  - Sur Windows, SQL Server LocalDB ou Express suffit
- **dotnet-ef** outil global :
  ```bash
  dotnet tool install --global dotnet-ef --version 8.0.11
  ```

---

## Démarrage rapide

### 1. Cloner / récupérer le projet

```bash
cd "/Users/maroc/ Gestion des Salariés"
```

### 2. Démarrer la base de données

**Sur macOS / Linux (Apple Silicon ou Intel)** :

```bash
docker compose up -d
```

Cela lance Azure SQL Edge (compatible SQL Server) exposé sur le port `1433`.

**Sur Windows** : changez l'image dans `docker-compose.yml` en `mcr.microsoft.com/mssql/server:2022-latest`, ou utilisez simplement SQL Server LocalDB. Adaptez alors la chaîne de connexion dans `GestionSalaries/appsettings.json`.

### 3. Appliquer les migrations

```bash
cd GestionSalaries
dotnet ef database update
```

> Alternative : utiliser directement le script `scripts/schema.sql` dans SSMS ou Azure Data Studio.

### 4. Lancer l'application

```bash
dotnet run
```

### 5. Connexion

- **Identifiant** : `admin`
- **Mot de passe** : `admin123`

Le compte administrateur est créé automatiquement au premier lancement, ainsi que des départements et postes d'exemple.

---

## Structure du projet

```
Gestion des Salariés/
├── docker-compose.yml              # SQL Server / Azure SQL Edge
├── scripts/
│   └── schema.sql                  # Script SQL brut (alternative aux migrations)
├── README.md
└── GestionSalaries/
    ├── GestionSalaries.csproj
    ├── Program.cs
    ├── App.axaml / App.axaml.cs    # Point d'entrée + DI
    ├── appsettings.json            # Connection string
    ├── ViewLocator.cs
    ├── Styles/
    │   └── AppStyles.axaml         # Styles globaux (boutons, cards, sidebar)
    ├── Converters/
    │   └── EqualsToBoolConverter.cs
    ├── Models/                     # Entités EF
    │   ├── Employe.cs
    │   ├── Departement.cs
    │   ├── Poste.cs
    │   ├── HistoriqueSalaire.cs
    │   └── Utilisateur.cs
    ├── Data/
    │   ├── AppDbContext.cs
    │   ├── DatabaseInitializer.cs  # Seed admin, départements, postes
    │   ├── DesignTimeDbContextFactory.cs
    │   └── Migrations/
    ├── Services/                   # Logique métier
    │   ├── AuthService.cs
    │   ├── EmployeService.cs
    │   ├── DepartementService.cs
    │   ├── PosteService.cs
    │   ├── HistoriqueService.cs
    │   └── ExportService.cs        # Excel + PDF
    ├── ViewModels/                 # Un ViewModel par vue
    │   ├── ViewModelBase.cs
    │   ├── LoginViewModel.cs
    │   ├── MainWindowViewModel.cs
    │   ├── DashboardViewModel.cs
    │   ├── EmployesViewModel.cs
    │   ├── DepartementsViewModel.cs
    │   ├── PostesViewModel.cs
    │   └── HistoriqueViewModel.cs
    └── Views/                      # XAML
        ├── LoginWindow.axaml       # Écran de login (split gradient)
        ├── MainWindow.axaml        # Sidebar + header + content
        ├── DashboardView.axaml
        ├── EmployesView.axaml      # DataGrid + modal d'édition
        ├── DepartementsView.axaml
        ├── PostesView.axaml
        └── HistoriqueView.axaml
```

---

## Schéma de la base de données

### Tables

| Table | Description |
|---|---|
| `Utilisateurs` | Comptes de l'application (Admin, Utilisateur) — mot de passe hashé BCrypt |
| `Departements` | Liste des départements (Nom, Description) |
| `Postes` | Liste des postes (Titre, SalaireBase, Description) |
| `Employes` | Salariés — FK vers Departement et Poste |
| `HistoriqueSalaires` | Traçabilité des modifications de salaire (automatique) |

### Relations

- `Employe.DepartementId` → `Departements.Id` (SetNull on delete)
- `Employe.PosteId` → `Postes.Id` (SetNull on delete)
- `HistoriqueSalaire.EmployeId` → `Employes.Id` (Cascade on delete)

### Contraintes

- `Matricule` unique par salarié
- `NomUtilisateur` unique
- `Salaire`, `SalaireBase` → `decimal(18,2)`

---

## Commandes utiles

```bash
# Lancer Docker SQL
docker compose up -d

# Arrêter Docker SQL
docker compose down

# Regarder les logs SQL
docker logs -f gestion_salaries_sql

# Nouvelle migration après modif d'entité
dotnet ef migrations add NomDeLaMigration --output-dir Data/Migrations

# Appliquer les migrations
dotnet ef database update

# Générer le script SQL depuis les migrations
dotnet ef migrations script -o ../scripts/schema.sql

# Build release
dotnet build -c Release

# Publier pour Windows (depuis macOS)
dotnet publish -c Release -r win-x64 --self-contained
```

---

## Portage vers Windows + Bunifu

Si vous voulez reprendre la stack **WinForms + Bunifu** sur Windows :

1. Les modèles (`Models/*.cs`), le DbContext, les services (`Services/*.cs`) et la logique métier sont **réutilisables tels quels** dans un projet WinForms.
2. Remplacer les Views XAML par des `.Designer.cs` WinForms avec les composants Bunifu (BunifuDataGridView, BunifuTextBox, BunifuGradientPanel, BunifuDock…).
3. Garder EF Core, BCrypt, ClosedXML, QuestPDF — tout fonctionne aussi en WinForms.
4. La chaîne de connexion peut pointer vers une instance `SQLEXPRESS` ou `(localdb)\MSSQLLocalDB`.

Environ **60% du code est déjà réutilisable** (models, services, data, exports).

---

## Captures / démo

1. **Login** : écran split gradient bleu / formulaire blanc, avec compte par défaut affiché.
2. **Dashboard** : 4 cards de stats (Total salariés, Masse salariale, Départements, Postes) + 2 graphiques.
3. **Salariés** : DataGrid + recherche + filtres + modal d'édition avec photo circulaire.
4. **Départements / Postes** : DataGrid + modal.
5. **Historique** : DataGrid avec ancien/nouveau salaire, motif, date.

---

## Licence

Projet pédagogique — libre d'utilisation.
