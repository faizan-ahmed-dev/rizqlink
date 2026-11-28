# RizqLink

A time-aware surplus food redistribution and claim management system.

University project for **Data Structures and Algorithms** (BS Computer Science).
Teacher: Dr. Samyan Wahla.

**Team:** Faizan Ahmed (194), Muhammad Shahzaib (204)

## The problem

Bakeries and restaurants throw away unsold or soon-to-expire food, while charities
struggle to get enough food. Food stays usable only for a short time and the
coordination happens informally through calls and messages, so the two sides rarely
meet in time.

## What RizqLink does

- Donors list surplus food (item, quantity, expiry time, pickup time).
- Verified charities search, rank and claim listings.
- Claiming a listing reserves it. Other charities join a waitlist and are promoted
  if the claim is cancelled.
- Food that nobody claims in time is marked as expired automatically.
- Charities can see road distance to donors on a small simplified city map.

## SDG alignment

- **SDG 2: Zero Hunger** (primary)
- **SDG 12: Responsible Consumption and Production**, food waste target (secondary)

## Tech stack

| Part | Choice |
|---|---|
| Backend | C# / ASP.NET Core Web API (.NET 10) |
| Core library | `RizqLink.Core` (all data structures and algorithms, written by us) |
| Database | SQLite (source of truth; in-memory structures are rebuilt from it at startup) |
| Tests | xUnit |
| UI | Plain HTML, CSS, JavaScript |

## Data structures and algorithms (all implemented by us)

**Linear:** dynamic array, queue (claim waitlist), stack (undo), hash table with
chaining (fast lookup), min-heap (soonest-expiring food, ranking)

**Non-linear:** AVL tree (expiry time range queries) with a plain BST as comparison
baseline, graph as adjacency list (road map)

**Algorithms:** merge sort, binary search, BFS, DFS, Dijkstra (using our own min-heap),
BST vs AVL benchmark

Library collections (`List<T>`, `Dictionary`, `Queue<T>`, etc.) are used only as
test oracles to compare our results against, never inside the core structures.

## Folder structure

```
src/RizqLink.Api/    ASP.NET Core API (Controllers, Services, Repositories, Models, DTOs, Data)
src/RizqLink.Core/   Our data structures and algorithms (no web or database code)
tests/RizqLink.Tests/ xUnit tests
web/                 HTML, CSS, JavaScript front end
docs/                Report and diagrams
```

## How to run

```powershell
dotnet build
dotnet test
dotnet run --project src/RizqLink.Api
```

Then open the URL printed in the terminal and visit `/health`.

## Assumptions

Single city, simplified road map, no payments, no delivery logistics (charities
collect food themselves). This is a prototype.

## Team workflow

One short branch per task (`faizan/heap`, `shahzaib/stack`), merged through pull
requests reviewed by the other person. We never commit directly to `main`.
