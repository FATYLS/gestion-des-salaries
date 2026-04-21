IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [Departements] (
    [Id] int NOT NULL IDENTITY,
    [Nom] nvarchar(100) NOT NULL,
    [Description] nvarchar(500) NULL,
    CONSTRAINT [PK_Departements] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Postes] (
    [Id] int NOT NULL IDENTITY,
    [Titre] nvarchar(100) NOT NULL,
    [SalaireBase] decimal(18,2) NOT NULL,
    [Description] nvarchar(500) NULL,
    CONSTRAINT [PK_Postes] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Utilisateurs] (
    [Id] int NOT NULL IDENTITY,
    [NomUtilisateur] nvarchar(80) NOT NULL,
    [MotDePasseHash] nvarchar(255) NOT NULL,
    [NomComplet] nvarchar(150) NULL,
    [Email] nvarchar(150) NULL,
    [Role] int NOT NULL,
    [EstActif] bit NOT NULL,
    [DateCreation] datetime2 NOT NULL,
    [DerniereConnexion] datetime2 NULL,
    CONSTRAINT [PK_Utilisateurs] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Employes] (
    [Id] int NOT NULL IDENTITY,
    [Matricule] nvarchar(50) NOT NULL,
    [Nom] nvarchar(100) NOT NULL,
    [Prenom] nvarchar(100) NOT NULL,
    [Email] nvarchar(150) NULL,
    [Telephone] nvarchar(30) NULL,
    [Adresse] nvarchar(255) NULL,
    [DateNaissance] datetime2 NOT NULL,
    [DateEmbauche] datetime2 NOT NULL,
    [Sexe] int NOT NULL,
    [Statut] int NOT NULL,
    [Salaire] decimal(18,2) NOT NULL,
    [PhotoPath] nvarchar(500) NULL,
    [DepartementId] int NULL,
    [PosteId] int NULL,
    CONSTRAINT [PK_Employes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Employes_Departements_DepartementId] FOREIGN KEY ([DepartementId]) REFERENCES [Departements] ([Id]) ON DELETE SET NULL,
    CONSTRAINT [FK_Employes_Postes_PosteId] FOREIGN KEY ([PosteId]) REFERENCES [Postes] ([Id]) ON DELETE SET NULL
);
GO

CREATE TABLE [HistoriqueSalaires] (
    [Id] int NOT NULL IDENTITY,
    [EmployeId] int NOT NULL,
    [AncienSalaire] decimal(18,2) NOT NULL,
    [NouveauSalaire] decimal(18,2) NOT NULL,
    [DateChangement] datetime2 NOT NULL,
    [Motif] nvarchar(500) NULL,
    CONSTRAINT [PK_HistoriqueSalaires] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_HistoriqueSalaires_Employes_EmployeId] FOREIGN KEY ([EmployeId]) REFERENCES [Employes] ([Id]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_Employes_DepartementId] ON [Employes] ([DepartementId]);
GO

CREATE UNIQUE INDEX [IX_Employes_Matricule] ON [Employes] ([Matricule]);
GO

CREATE INDEX [IX_Employes_PosteId] ON [Employes] ([PosteId]);
GO

CREATE INDEX [IX_HistoriqueSalaires_EmployeId] ON [HistoriqueSalaires] ([EmployeId]);
GO

CREATE UNIQUE INDEX [IX_Utilisateurs_NomUtilisateur] ON [Utilisateurs] ([NomUtilisateur]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260421142954_InitialCreate', N'8.0.11');
GO

COMMIT;
GO

