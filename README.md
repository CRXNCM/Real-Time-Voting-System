# Real-Time Voting System

A **.NET 8 Razor Pages** app that lets voters cast votes and watch **live results update instantly** via **SignalR**.  
It uses **EF Core + MySQL (Pomelo)** for persistence and includes an **admin control panel** for candidate management and maintenance actions.

## Features

- **Live voting + live results** (SignalR hub at `/votingHub`)
- **Voter registration & login**
- **Admin login (cookie auth) + role-based authorization**
- **Admin control panel**
  - Add / rename / remove candidates
  - View live results + simple analytics charts
  - Reset votes, recalculate vote counts, view audit log
- **Seed data** for candidates, voters, votes, and a default admin user

## Tech stack

- **ASP.NET Core** Razor Pages
- **SignalR** for real-time updates
- **Entity Framework Core 8**
- **MySQL** (commonly run locally via XAMPP) using `Pomelo.EntityFrameworkCore.MySql`

## Project location

- App project: `RealTimeVotingSystem/RealTimeVotingSystem.csproj`

## Prerequisites

- **.NET SDK 8.x**
- **MySQL server** running locally (for example via **XAMPP**)
- (Optional) **EF Core tooling** (usually available via `dotnet ef` when the tools package is referenced)

## Configuration

Connection string and admin defaults are in `appsettings.json`:

- **MySQL connection string**: `ConnectionStrings:DefaultConnection`
- **Default admin username/password**: `Admin:Username`, `Admin:Password`

Default values in this repo:

- **DB**: `Server=localhost;Port=3306;Database=RealTimeVotingSystemDb;User=root;Password=;`
- **Admin user (seeded in DB)**:
  - **Username**: `admin@voting.local`
  - **Password**: `ChangeThisStrongPassword!`
- **Seeded voters** share a default password in the seed:
  - **Password**: `Voter123!`

> Note: the app authenticates the admin against the **seeded `AdminUsers` table** (hash comparison), not the `Admin` section in `appsettings.json`. Keep `appsettings.json` updated if you use it for reference, but the DB seed is what the login checks.

## Setup (local)

### 1) Start MySQL

Start your MySQL server (for XAMPP: start **MySQL** in the XAMPP control panel).

### 2) Create/update the database schema

From the `RealTimeVotingSystem` directory:

```bash
dotnet ef database update
```

This applies the migrations under `RealTimeVotingSystem/Migrations/` and creates/updates the DB.

### 3) Run the app

```bash
dotnet restore
dotnet run
```

Then open the printed URL (typically `http://localhost:xxxx` or `https://localhost:xxxx`).

## How to use

### Voter flow

- **Home / voting page**: `/` (or `/Index`)
- **Register**: `/Voter/Register`
- **Login**: `/Voter/Login`

After login/registration, the app stores `VoterId` and `VoterName` in cookies.

### Admin flow

- **Admin login**: `/AdminLogin`
- **Admin dashboard**: `/Admin`
- **Manage candidates**: `/Admin/Manage`
- **Live results**: `/Admin/Results`
- **Maintenance**: `/Admin/Maintenance`
- **Audit log / activity**: `/Admin/Activity`
- **Admin logout**: `/AdminLogout`

## Real-time updates (SignalR)

- Hub endpoint: `/votingHub`
- Client events you’ll see in the UI:
  - `ReceiveVoteUpdate` (candidate vote count changed)
  - `CandidateRemoved`
  - `CandidateRenamed`

## Notes / common issues

- **Can’t connect to MySQL**: confirm MySQL is running, port `3306` is correct, and the connection string matches your local setup.
- **Migrations fail**: ensure you run commands from the folder that contains `RealTimeVotingSystem.csproj`, or pass `--project` explicitly.
- **Seed data**: candidates, voters, votes, and a default admin are seeded in `Data/ApplicationDbContext.cs` via `OnModelCreating`.

## Development tips

- This repo currently contains `bin/` and `obj/` changes in git status. In most projects these are ignored. Consider adding them to `.gitignore` if you don’t want build outputs committed.

