# FormaPro — Backend API

API REST du projet **FormaPro**, plateforme de formation en ligne. Développée avec ASP.NET Core 8, Dapper et SQL Server.

---

## Aperçu

L'API fournit tous les endpoints nécessaires à la gestion des formations, modules, utilisateurs, QCM, progressions et attestations. Elle expose une documentation interactive via Swagger.

---

## Stack technique

| Technologie | Version | Rôle |
|---|---|---|
| ASP.NET Core | 8.0 | Framework Web API |
| Dapper | 2.x | Micro-ORM (requêtes SQL manuelles) |
| SQL Server | 2019+ | Base de données relationnelle |
| JWT Bearer | 8.x | Authentification stateless |
| BCrypt.Net | 4.x | Hachage des mots de passe |
| QuestPDF | Community | Génération des attestations PDF |
| Resend | 0.2.x | Envoi d'emails via API (formulaire contact) |
| Swashbuckle | 10.x | Documentation Swagger / OpenAPI |

---

## Prérequis

- **.NET SDK 8.0** — [télécharger](https://dotnet.microsoft.com/download/dotnet/8)
- **SQL Server** (LocalDB ou instance complète)
- **Visual Studio 2022+** ou **VS Code** avec l'extension C#

---

## Installation

### 1. Cloner le dépôt

```bash
git clone https://github.com/votre-utilisateur/PlateformeFormation.git
cd PlateformeFormation
```

### 2. Créer la base de données

Ouvrir **SQL Server Management Studio (SSMS)** et exécuter le script :

```
PlateformeFormation.Infrastructure/Scripts/CreateDatabase.sql
```

Ce script crée la base `PlateformeFormation` avec toutes les tables, contraintes, index et données de démonstration.

### 3. Configurer la connexion

Modifier `PlateformeFormation.API/appsettings.json` :

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=VOTRE_SERVEUR;Database=PlateformeFormation;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 4. Configurer les secrets (ne pas committer)

Utiliser les **User Secrets** de Visual Studio *(clic droit sur le projet API → Gérer les secrets utilisateur)* :

```json
{
  "Resend": {
    "ApiKey": "re_votre_cle_api_resend"
  }
}
```

Ou via CLI :

```bash
cd PlateformeFormation.API
dotnet user-secrets set "Resend:ApiKey" "re_xxxxxxxxxxxx"
```

### 5. Lancer l'API

```bash
cd PlateformeFormation.API
dotnet run
```

L'API est accessible sur :
- **https://localhost:7277** (HTTPS)
- **http://localhost:5152** (HTTP)
- **https://localhost:7277/swagger** (Documentation interactive)

---

## Structure du projet

```
PlateformeFormation/
├── PlateformeFormation.Domain/
│   ├── Entities/          # Entités métier (Formation, Module, Utilisateur, Question...)
│   └── Interfaces/        # Contrats des repositories (IFormationRepository, IQcmRepository...)
│
├── PlateformeFormation.Infrastructure/
│   ├── Database/          # DbConnectionFactory (Dapper)
│   ├── Repositories/      # Implémentations Dapper de tous les repositories
│   ├── Services/          # AttestationService, JwtService, PasswordService
│   └── Scripts/           # CreateDatabase.sql
│
└── PlateformeFormation.API/
    ├── Controllers/       # Tous les contrôleurs REST
    ├── Dtos/              # DTOs (Create, Update, Read) pour chaque entité
    ├── Middleware/        # ErrorHandlingMiddleware
    └── Program.cs         # Configuration du pipeline ASP.NET Core
```

---

## Endpoints principaux

### Authentification
| Méthode | Endpoint | Description |
|---|---|---|
| POST | `/api/Auth/login` | Connexion → retourne un token JWT |
| POST | `/api/Auth/register` | Inscription (rôle Apprenant par défaut) |

### Formations
| Méthode | Endpoint | Description | Accès |
|---|---|---|---|
| GET | `/api/Formation` | Liste des formations (filtres: ?q= ?niveau= ?langue=) | Public |
| GET | `/api/Formation/{id}` | Détail d'une formation | Public |
| POST | `/api/Formation` | Créer une formation | Formateur / Admin |
| PUT | `/api/Formation/{id}` | Modifier une formation | Formateur / Admin |
| DELETE | `/api/Formation/{id}` | Supprimer une formation | Formateur / Admin |

### Modules
| Méthode | Endpoint | Description | Accès |
|---|---|---|---|
| GET | `/api/Formation/{id}/modules` | Modules d'une formation (avec supports) | Public |
| POST | `/api/Formation/{id}/modules` | Créer un module | Formateur / Admin |
| PUT | `/api/Formation/module/{id}` | Modifier un module | Formateur / Admin |
| DELETE | `/api/Formation/module/{id}` | Supprimer un module | Formateur / Admin |

### QCM
| Méthode | Endpoint | Description | Accès |
|---|---|---|---|
| GET | `/api/Qcm/{moduleId}/questions` | Questions sans bonnes réponses | Authentifié |
| GET | `/api/Qcm/{moduleId}/questions/admin` | Questions **avec** bonnes réponses | Formateur / Admin |
| POST | `/api/Qcm/{moduleId}/questions` | Créer une question | Formateur / Admin |
| DELETE | `/api/Qcm/questions/{id}` | Supprimer une question | Formateur / Admin |
| POST | `/api/Qcm/{moduleId}/valider` | Soumettre le QCM (correction serveur) | Apprenant |
| GET | `/api/Qcm/{moduleId}/tentatives` | Historique des tentatives | Authentifié |

### Contact
| Méthode | Endpoint | Description |
|---|---|---|
| POST | `/api/Contact` | Envoi du formulaire de contact via Resend |

---

## Architecture

### Couche Domain
Contient uniquement les entités et les interfaces — aucune dépendance externe.

### Couche Infrastructure
Implémente les interfaces avec Dapper. Chaque repository fait des requêtes SQL explicites (pas d'ORM auto). Avantage : contrôle total des requêtes, performances optimales.

### Couche API
Contrôleurs ASP.NET Core. Reçoivent les DTOs, appellent les repositories via injection de dépendances, retournent des `ActionResult`.

### Middleware d'erreurs
`ErrorHandlingMiddleware` intercepte toutes les exceptions non gérées et retourne une réponse JSON cohérente avec le bon code HTTP.

---

## Sécurité

### JWT
- Algorithme : **HMAC-SHA256**
- Durée de validité : **4 heures**
- Clé stockée dans `appsettings.json` (à remplacer par User Secrets en production)

Générer une clé sécurisée :

```powershell
# PowerShell
[System.Convert]::ToBase64String([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(64))
```

```bash
# Linux/macOS
openssl rand -base64 64
```

### Rôles
| ID | Nom | Droits |
|---|---|---|
| 1 | Admin | Accès complet |
| 2 | Formateur | Gestion de ses formations et modules |
| 3 | Apprenant | Inscription, QCM, progression |

### Mots de passe
Hachés avec **BCrypt** (facteur de coût 10). Le hash est stocké en base — le mot de passe en clair n'est jamais conservé.

### Formulaire de contact
L'adresse destinataire est stockée **uniquement** dans `appsettings.json` côté serveur :

```json
"Contact": {
  "Destinataire": "votre-email@domaine.com"
}
```

Elle n'est jamais exposée au frontend React.

---

## Base de données

### Tables principales

| Table | Description |
|---|---|
| `Utilisateur` | Comptes utilisateurs avec rôle |
| `Role` | Rôles (Admin, Formateur, Apprenant) |
| `Formation` | Formations avec métadonnées |
| `Module` | Modules d'une formation (VideoUrl, PdfUrl, LienWeb) |
| `Inscription` | Inscriptions apprenant ↔ formation |
| `ModuleProgression` | Complétion d'un module par un utilisateur |
| `Question` | Questions des QCM |
| `Reponse` | Réponses possibles (EstCorrecte masqué au frontend) |
| `TentativeQcm` | Historique des tentatives de QCM |
| `Attestation` | Attestations de réussite générées en PDF |
| `Commentaire` | Commentaires sur formations et formateurs |
| `Signalement` | Signalements de contenus inappropriés |

### Modifier le schéma

Pour ajouter des colonnes à une table existante sans perdre les données :

```sql
-- Exemple : colonnes supports de cours
ALTER TABLE [dbo].[Module]
ADD
    [VideoUrl]  NVARCHAR(500) NULL,
    [PdfUrl]    NVARCHAR(500) NULL,
    [VideoType] NVARCHAR(20)  NULL,
    [LienWeb]   NVARCHAR(500) NULL;
```

---

## Configuration Resend (formulaire de contact)

1. Créer un compte sur [resend.com](https://resend.com) (3 000 emails/mois gratuits)
2. Générer une clé API
3. Stocker la clé dans les **User Secrets** (jamais dans le code) :

```bash
dotnet user-secrets set "Resend:ApiKey" "re_xxxxxxxxxxxx"
```

4. Configurer le destinataire dans `appsettings.json` :

```json
"Contact": {
  "Destinataire": "votre-email@domaine.com"
}
```

---

## Swagger

La documentation interactive est disponible en développement sur :

```
https://localhost:7277/swagger
```

Pour tester les endpoints protégés :
1. Appeler `POST /api/Auth/login` pour obtenir un token JWT
2. Cliquer sur **Authorize** en haut à droite
3. Saisir `Bearer {votre_token}`

---

## Comptes de démonstration

Créés automatiquement par `CreateDatabase.sql` :

| Rôle | Email | Mot de passe |
|---|---|---|
| Admin | admin@formapro.be | `fake - formapro2026` |
| Formateur | sophie.martin@formapro.be | `fake formapro2026` |
| Formateur | thomas.dubois@formapro.be | `fake formapro2026` |
| Apprenant | lucas.petit@student.formapro.be | `fake formapro2026` |

---

## Licence

Projet éducatif — tous droits réservés.
