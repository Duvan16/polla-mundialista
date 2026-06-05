# Polla Mundialista

## Stack

- Backend: ASP.NET Core 8 Web API
- Frontend: Angular 17+
- Database: SQL Server + EF Core (code-first)
- Auth: JWT, roles User + Admin

## Architecture

- Clean Architecture: Domain / Application / Infrastructure / API
- CQRS with MediatR
- Repository pattern behind interfaces

## Rules

- Controllers are THIN - delegate to MediatR handlers
- NEVER reference EF Core from the Domain layer
- All business logic in Application layer handlers
- DTOs for all API responses - never expose entities directly
- AsNoTracking on all read-only queries
- Input validation via FluentValidation in MediatR pipeline
- Async all the way: ToListAsync, FirstOrDefaultAsync, SaveChangesAsync

## Business Rules

- Scoring: 3 pts exact score, 1 pt correct winner/draw, 0 pts miss
- Scores calculated on WRITE (when Admin saves result), stored in a Score table
- Seeder injects 12 matches (2 groups, group stage) on startup

## Parallel Agent Boundaries (for later phases)

- Domain entities (Match, Prediction, User, Score) are LOCKED once built
- Each feature owns its folder: Predictions/, Admin/, Leaderboard/
- No agent edits another feature's folder
