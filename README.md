<div align="center">

# 🏨 HotelSolution-API

**API REST de gestion hôtelière en ASP.NET Core (.NET 10)**: chambres, clients, réservations, facturation, paiements et services, en **Clean Architecture**, sécurisée par **JWT** et testée sur ses règles métier.

[![CI](https://github.com/ForceTranquille/HotelSolution-API/actions/workflows/ci.yml/badge.svg)](https://github.com/ForceTranquille/HotelSolution-API/actions/workflows/ci.yml)
[![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com)
[![C#](https://img.shields.io/badge/C%23-14-239120?logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![EF Core](https://img.shields.io/badge/EF_Core-10-512BD4)](https://learn.microsoft.com/ef/core/)
[![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![JWT](https://img.shields.io/badge/Auth-JWT-000000?logo=jsonwebtokens)](https://jwt.io)
[![Tests](https://img.shields.io/badge/tests-MSTest-6C3483)](Hotel.Tests)
[![Frontend](https://img.shields.io/badge/Frontend-Angular_21-DD0031?logo=angular&logoColor=white)](https://github.com/ForceTranquille/HotelSolution-Web)

![Interface](https://raw.githubusercontent.com/ForceTranquille/HotelSolution-Web/master/docs/screenshots/dashboard.png)
<sub>Le frontend <a href="https://github.com/ForceTranquille/HotelSolution-Web">HotelSolution-Web</a> qui consomme cette API, avec des données de démonstration.</sub>

</div>

---

## Sommaire

- [Fonctionnalités](#fonctionnalités)
- [Architecture](#architecture)
- [Règle métier : la réservation](#règle-métier--la-réservation)
- [Décisions techniques](#décisions-techniques)
- [Sécurité](#sécurité)
- [Démarrage](#démarrage)
- [Points d'entrée](#points-dentrée)
- [Tests](#tests)
- [Pistes d'amélioration](#pistes-damélioration)

## Fonctionnalités

| Domaine | Ce que fait l'API |
|---|---|
| **Réservations** | Attribution automatique d'une chambre libre, ou vérification de la chambre demandée ; détection des chevauchements ; annulation ; filtres et pagination |
| **Chambres** | Types, prix par nuit, statut (disponible, réservée, occupée, maintenance) |
| **Clients** | Fiches clients : création, consultation, modification, suppression |
| **Facturation** | Factures avec lignes, paiements, statut payé ou en attente |
| **Services** | Catalogue de services et commandes de services rattachées au séjour |
| **Authentification** | Inscription, connexion, mots de passe hachés, jeton JWT |

## Architecture

Quatre couches, avec des dépendances qui vont **toujours vers l'intérieur** : le domaine ne connaît ni la base de données, ni le web, ni les paquets externes.

```mermaid
flowchart TB
    subgraph API["Hotel.Api : présentation"]
        C[Contrôleurs REST] --> M[JWT · CORS · Swagger]
    end
    subgraph APP["Hotel.Application : cas d'usage"]
        S[Services<br/>ReservationService, BillingService…]
        I[Interfaces des dépôts]
        D[DTOs]
    end
    subgraph INF["Hotel.Infrastructure : accès aux données"]
        R[Dépôts EF Core] --> DB[(SQL Server)]
    end
    subgraph DOM["Hotel.Domain : cœur métier"]
        E[Entités et règles<br/>Reservation.Overlaps()]
    end

    C --> S
    S --> I
    S --> E
    R -. implémente .-> I
    R --> E
    T[Hotel.Tests] --> S
    T --> E
```

```text
Hotel.Domain          Entités et règles métier pures, aucune dépendance externe
Hotel.Application     Services (cas d'usage), DTOs, interfaces des dépôts, génération du JWT
Hotel.Infrastructure  DbContext EF Core, implémentation des dépôts, migrations
Hotel.Api             Contrôleurs, authentification, CORS, Swagger, injection de dépendances
Hotel.Tests           Tests unitaires MSTest, avec des dépôts en mémoire
```

**Pourquoi c'est important :** `ReservationService` dépend de `IReservationRepository`, pas d'EF Core. On peut donc le tester avec un dépôt en mémoire, et changer de base de données sans toucher à la logique métier.

## Règle métier : la réservation

La règle « une chambre ne peut pas être réservée deux fois sur la même période » vit dans le domaine, là où elle est la plus simple à tester :

```csharp
public bool Overlaps(DateTime startDate, int nights)
{
    if (Status == ReservationStatus.Cancelled) return false; // une annulation libère la chambre
    var endDate = startDate.AddDays(nights);
    return StartDate < endDate && EndDate > startDate;        // le jour du départ reste libre
}
```

`ReservationService` s'en sert pour vérifier la chambre demandée, ou pour attribuer la première chambre libre. Il refuse aussi un client inconnu, un nombre de nuits nul ou un hôtel complet.

## Décisions techniques

| Choix | Pourquoi |
|---|---|
| **Clean Architecture en 4 projets** | Les frontières entre couches sont imposées par le compilateur, pas seulement par convention. |
| **Pattern Repository + interfaces dans Application** | La logique métier se teste sans base de données ; l'infrastructure est remplaçable. |
| **Règle de chevauchement dans l'entité** | La règle métier la plus critique est écrite une seule fois et testée isolément. |
| **DTOs dédiés pour chaque requête** (`CreateRoomDto`, `UpdateReservationDto`…) | Le client ne peut envoyer que les champs prévus (pas d'affectation de masse) et le contrat de l'API reste stable. |
| **JWT sans état** | Aucune session serveur à partager : l'API peut tourner sur plusieurs instances. |
| **Secrets hors du code** | `user-secrets` en développement, variables d'environnement en production. |
| **Validation de configuration au démarrage** | Si la clé JWT est absente ou trop courte, l'API refuse de démarrer, avec un message qui explique quoi faire. |

## Sécurité

- **Toutes les routes métier exigent un jeton** (`[Authorize]`). Seuls `api/Auth/login` et `api/Auth/signup` sont publics.
- **Mots de passe hachés** avec `PasswordHasher` d'ASP.NET Core Identity, jamais stockés en clair.
- **Message d'erreur générique** à la connexion : l'API ne révèle pas si un email existe.
- **CORS limité** aux origines déclarées dans `Cors:AllowedOrigins`.
- **Aucun secret versionné**, et une clé de 32 caractères minimum (256 bits, requis par HMAC-SHA256).
- **À venir :** des rôles (`[Authorize(Roles = "Admin")]`) pour séparer la réception de l'administration, et une limite de tentatives sur la connexion.

## Démarrage

**Prérequis :** .NET 10 SDK, SQL Server LocalDB (installé avec Visual Studio) et l'outil `dotnet-ef`.

```bash
git clone https://github.com/ForceTranquille/HotelSolution-API.git
cd HotelSolution-API

# 1. Clé de signature JWT (32 caractères minimum), stockée hors du code
dotnet user-secrets set "JwtSettings:Secret" "remplacez-par-une-cle-longue-et-aleatoire" --project Hotel.Api

# 2. Créer la base de données à partir des migrations
dotnet tool update --global dotnet-ef
dotnet ef database update --project Hotel.Infrastructure --startup-project Hotel.Api

# 3. Lancer l'API
dotnet run --project Hotel.Api
```

Swagger s'ouvre sur **http://localhost:5204**. Pour l'interface, lancez ensuite [HotelSolution-Web](https://github.com/ForceTranquille/HotelSolution-Web).

**En production**, la clé se fournit par la variable d'environnement `JwtSettings__Secret`, et la base par `ConnectionStrings__DefaultConnection`.

## Points d'entrée

| Méthode | Route | Accès |
|---|---|---|
| `POST` | `/api/Auth/signup` | Public |
| `POST` | `/api/Auth/login` | Public, renvoie `{ token }` |
| CRUD | `/api/Rooms` · `/api/Clients` · `/api/Reservations` | JWT |
| CRUD | `/api/Invoices` · `/api/Payments` | JWT |
| CRUD | `/api/Services` · `/api/ServiceOrders` | JWT |
| `GET` | `/api/Users`, `/api/Users/{id}` | JWT |

La documentation complète et interactive est dans Swagger.

## Tests

```bash
dotnet test
```

**13 tests unitaires** sur la logique de réservation, sans base de données grâce à des dépôts en mémoire :

| Cas testé | Attendu |
|---|---|
| Mêmes dates, arrivée pendant un séjour, séjour qui en englobe un autre | Chevauchement détecté |
| Arrivée le jour d'un départ, départ le jour d'une arrivée | Autorisé |
| Réservation annulée | La chambre est libérée |
| Chambre déjà prise | Erreur |
| Aucune préférence de chambre | Une autre chambre libre est attribuée |
| Hôtel complet, client inconnu, nombre de nuits ≤ 0 | Erreur |

## Pistes d'amélioration

- [ ] Rôles et autorisations par profil (administrateur, réception)
- [ ] Tests d'intégration des contrôleurs avec `WebApplicationFactory`
- [ ] Gestion centralisée des erreurs avec `ProblemDetails`
- [ ] Jeton de rafraîchissement et révocation
- [ ] Conteneurisation (Dockerfile) et pipeline CI GitHub Actions

## Auteur

**Rabi Marhoum**, développeur Full Stack .NET / Angular, Lanaudière (Québec)
[LinkedIn](https://www.linkedin.com/in/rabimarhoum/) · [rabi.marhoum@outlook.com](mailto:rabi.marhoum@outlook.com) · [GitHub](https://github.com/ForceTranquille)
