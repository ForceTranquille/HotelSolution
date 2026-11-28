# 🏨 HotelSolution — API de gestion hôtelière

API REST en **ASP.NET Core (.NET 10)** pour gérer un hôtel de bout en bout : chambres, clients, réservations, factures, paiements et services. Construite en **Clean Architecture**, sécurisée par **JWT**, et couverte par des tests unitaires sur les règles métier.

Le frontend Angular qui consomme cette API : **[Hotel-FrontEnd](https://github.com/ForceTranquille/Hotel-FrontEnd)**.

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-14-239120?logo=csharp&logoColor=white)
![EF Core](https://img.shields.io/badge/EF_Core-10-512BD4)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![JWT](https://img.shields.io/badge/Auth-JWT-000000?logo=jsonwebtokens)

---

## Fonctionnalités

- **Réservations** : attribution automatique d'une chambre libre, ou d'une chambre précise si elle est disponible ; détection des chevauchements de dates ; annulation.
- **Chambres** : types, prix par nuit, statut (disponible, occupée…).
- **Clients**, **factures** avec lignes, **paiements**, **services** et **commandes de services**.
- **Authentification** : inscription et connexion, mots de passe hachés, jeton JWT ; toutes les routes métier exigent un jeton.
- **Documentation interactive** avec Swagger, en développement.

## Architecture

```text
Hotel.Domain          Entités et règles métier pures (aucune dépendance)
Hotel.Application     Cas d'usage : services, DTOs, interfaces des dépôts
Hotel.Infrastructure  EF Core, SQL Server, implémentation des dépôts, migrations
Hotel.Api             Contrôleurs REST, JWT, CORS, Swagger
Hotel.Tests           Tests unitaires (MSTest) de la logique de réservation
```

Les dépendances vont toujours vers l'intérieur : le **Domain** ne connaît ni la base de données ni le web. Par exemple, la règle « deux séjours dans la même chambre ne peuvent pas se chevaucher » vit dans `Reservation.Overlaps()` et se teste sans base de données.

## Démarrage

**Prérequis :** .NET 10 SDK, SQL Server LocalDB (installé avec Visual Studio).

```bash
git clone https://github.com/ForceTranquille/HotelSolution.git
cd HotelSolution

# 1. Clé de signature JWT (32 caractères minimum), stockée hors du code
dotnet user-secrets set "JwtSettings:Secret" "remplacez-par-une-cle-longue-et-aleatoire" --project Hotel.Api

# 2. Créer la base de données
dotnet ef database update --project Hotel.Infrastructure --startup-project Hotel.Api

# 3. Lancer l'API
dotnet run --project Hotel.Api
```

Swagger s'ouvre sur `http://localhost:5204`.

> Aucune clé n'est versionnée. En production, la clé se fournit par la variable d'environnement `JwtSettings__Secret`.

## Points d'entrée principaux

| Méthode | Route | Accès |
|---|---|---|
| `POST` | `/api/Auth/signup` | Public |
| `POST` | `/api/Auth/login` | Public, renvoie `{ token }` |
| CRUD | `/api/Rooms`, `/api/Clients`, `/api/Reservations` | JWT |
| CRUD | `/api/Invoices`, `/api/Payments` | JWT |
| CRUD | `/api/Services`, `/api/ServiceOrders` | JWT |

## Tests

```bash
dotnet test
```

Les tests couvrent la logique de réservation : mêmes dates, arrivée pendant un séjour, arrivée le jour d'un départ (autorisée), réservation annulée qui libère la chambre, hôtel complet, client inconnu, nombre de nuits invalide.

## Auteur

**Rabi Marhoum**, développeur Full Stack .NET / Angular
[LinkedIn](https://www.linkedin.com/in/rabimarhoum/) · rabi.marhoum@outlook.com
