# TP6 – ASP.NET Core Web API / DTO / Repositories

**Étudiante :** Haifa Karoui  
**Module :** Développement d'applications d'entreprises ASP.NET  
**Classe :** ENISo – IA2

---

## Description

Ce TP implémente une API Web ASP.NET Core complète avec :
- **Partie I** : API Web avec contrôleur CRUD (SchoolsController)
- **Partie II** : Application cliente MVC consommant l'API
- **Partie III** : DTO + AutoMapper
- **Partie IV** : Repository Pattern

---

## Structure du projet

```
TP6-Haifa/
├── SchoolAPI/
│   ├── Controllers/
│   │   ├── SchoolsController.cs        ← API CRUD + DTO
│   │   └── SchoolsRepoController.cs    ← API avec Repository
│   ├── DTOs/
│   │   └── SchoolDto.cs                ← DTO (Name, City, Rating)
│   ├── Models/
│   │   ├── School.cs                   ← Modèle entité
│   │   └── SchoolDbContext.cs          ← Contexte EF + Seed data
│   ├── Profiles/
│   │   └── SchoolsAutoMapperProfile.cs ← Mapping School ↔ SchoolDto
│   ├── Repositories/
│   │   ├── IUniversityRepository.cs    ← Interface repository
│   │   └── SchoolRepository.cs        ← Implémentation
│   ├── Program.cs
│   └── appsettings.json
│
└── SchoolWebAppClient/
    ├── Controllers/
    │   └── SchoolClientController.cs   ← Client MVC
    ├── Models/
    │   └── SchoolClient.cs
    └── Views/SchoolClient/
        ├── GetAllSchools.cshtml
        ├── GetSchoolById.cshtml
        ├── GetSchoolByName.cshtml
        ├── CreateSchool.cshtml
        ├── EditSchool.cshtml
        └── DeleteSchool.cshtml
```

---

## Endpoints de l'API

### SchoolsController (`/api/Schools/`)

| Méthode | Endpoint | Description |
|---------|----------|-------------|
| GET | `get-all-schools` | Liste toutes les écoles |
| GET | `get-school-by-id/{id}` | Récupère une école par Id |
| POST | `create-school` | Crée une nouvelle école |
| PUT | `edit-school/{id}` | Modifie une école |
| DELETE | `delete-school/{id}` | Supprime une école |
| GET | `search-by-name?name=...` | Recherche par nom |
| GET | `list-schools` | Liste avec DTO (AutoMapper) |
| POST | `add-new-school` | Crée avec DTO (AutoMapper) |

### SchoolsRepoController (`/api/SchoolsRepo/`)
Mêmes endpoints mais utilisant le **Repository Pattern**.

---

## Comment lancer le projet

1. Ouvrir `TP6-Haifa.sln` dans Visual Studio 2022
2. Installer les packages NuGet (EF Core, AutoMapper)
3. Lancer les migrations :
   ```
   Add-Migration InitialCreate
   Update-Database
   ```
4. Configurer les deux projets de démarrage :
   - Clic-droit sur la solution → Définir les projets de démarrage
   - SchoolAPI → Démarrer
   - SchoolWebAppClient → Démarrer
5. Lancer (F5)

---

## Technologies utilisées

- ASP.NET Core 8.0
- Entity Framework Core (Code First)
- AutoMapper
- Swagger / OpenAPI
- SQL Server (LocalDB)
