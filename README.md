# Examen C# - Gestion des Inscriptions

Une application console C# pour gérer les inscriptions d'étudiants aux classes, réalisée selon les principes SOLID et une architecture en couches.

## 📋 Architecture

Le projet est organisé en trois couches principales :

### 1. **Domain** (Couche métier)
Contient les entités du modèle :
- `Etudiant` : Matricule, Nom, Prénom
- `AnneeScolaire` : Code, Libellé, Statut (EnCours/Cloturé)
- `Inscription` : Date, Montant + relations
- `Classe` : Code, Libellé
- `Statut` (Enum) : EnCours, Cloturé

### 2. **Data** (Couche accès aux données)
- `AppDbContext` : DbContext Entity Framework Core (SQLite)
- `SeedData` : Initialisation des données de test

### 3. **Services** (Couche métier applicative)
- `InscriptionService` : Logique métier pour :
  - Ajouter une inscription
  - Lister les inscriptions par classe
  - Récupérer étudiants, années, classes

## 🔗 Relations

```
Etudiant ─── (1 à N) ─── Inscription ─── (N à 1) ─── Classe
                               │
                               └─ AnneeScolaire (N à 1)
```

- Un étudiant peut faire plusieurs inscriptions
- Une année scolaire peut avoir plusieurs inscriptions
- Une classe peut avoir plusieurs inscriptions

## 🚀 Installation et Exécution

### Prérequis
- .NET 8.0 ou supérieur

### Étapes

1. **Restaurer les dépendances**
```bash
cd "c:\Users\HP\Desktop\ExamenC#"
dotnet restore
```

2. **Compiler le projet**
```bash
dotnet build
```

3. **Lancer l'application**
```bash
dotnet run
```

## 📱 Menu de l'Application

```
--- MENU EXAMEN C# ---
1. Faire une inscription
2. Lister les inscriptions d'une classe
0. Quitter
```

### Fonctionnalités

#### 1️⃣ Faire une inscription
1. Sélectionner une classe (A1, B1, ...)
2. Sélectionner un étudiant (E001, E002, E003, ...)
3. Sélectionner une année scolaire
4. Entrer la date (format: yyyy-MM-dd) ou Entrée pour aujourd'hui
5. Entrer le montant

#### 2️⃣ Lister les inscriptions d'une classe
1. Sélectionner une classe
2. Affiche la liste formatée de toutes les inscriptions pour cette classe

## 💾 Base de Données

L'application utilise SQLite avec le fichier `examen.db` créé automatiquement.

### Données initiales

**Étudiants** :
- E001 - BA Yacine
- E002 - Diop Sophie
- E003 - Mbaye Khady

**Années Scolaires** :
- 2024/2025 (En cours)
- 2023/2024 (Clôturé)

**Classes** :
- A1 - Classe A1
- B1 - Classe B1

## 🏗️ Principes SOLID Appliqués

- **S** (Single Responsibility) : Chaque classe a une seule responsabilité
- **O** (Open/Closed) : Extensible pour de nouveaux services
- **L** (Liskov Substitution) : Interfaces cohérentes
- **I** (Interface Segregation) : Services métier ciblés
- **D** (Dependency Inversion) : Injection du DbContext

## 📦 Dépendances

```xml
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="8.0.0" />
```

## 📝 Notes

- Les données sont persistées dans la base SQLite
- Chaque inscription est unique avec un ID auto-généré
- Les dates de formatage : `dd/MM/yyyy` (format français)
- Les montants s'affichent au format devise : `{Montant:C}`

Bon travail ! 🎓
