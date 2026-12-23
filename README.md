# 3-Tier Architecture Projects

A curated collection of C# / .NET Windows Forms desktop applications built with **SQL Server** and **ADO.NET**, organized around a layered **3-Tier Architecture** to separate presentation, business rules, and data access.

> **Engineering Focus:** Clean layer boundaries, parameterized SQL queries, maintainable code organization, and disciplined Git/GitHub workflows.

---

## Architecture Standard

Every project in this repository follows the same three-layer separation:

```text
[ Presentation Layer (UI) ] ──► [ Business Logic Layer (BLL / BAL) ] ──► [ Data Access Layer (DAL) ] ──► [ SQL Server ]
```

- **Presentation Layer (UI):** Windows Forms screens, user input validation, navigation, and state display.
- **Business Logic Layer (BLL / BAL):** Domain rules, entity orchestration, and mediation between UI and database operations.
- **Data Access Layer (DAL):** SQL Server connectivity via ADO.NET, CRUD operations, and query execution.

---

## Projects in This Repository

### 1. MyDVLD (Driving & Vehicle License Department System)
- **Solution:** `MyDVLD.sln` (`DVLD`, `DVLD_BAL`, `DVLD_DAL`)
- **Status:** Core **People Management** module and UI implemented independently (~40% complete).
- **Highlights:** Decoupled 3-tier project structure, Windows Forms interface, and SQL Server integration.

### 2. Upcoming 3-Tier Projects
- Additional desktop management systems and scoped modules will be added here as separate folders/solutions with their own setup notes and schema details.

---

## Local Setup & Conventions

1. Clone the repository:
   ```bash
   git clone https://github.com/konafayassin-byte/3-Tier-Architecture-Projects.git
   ```
2. Open the target `.sln` file in **Visual Studio**.
3. Configure your local **SQL Server** connection string in the project's DAL/config files (never commit real credentials or secrets).
4. Set the UI project as the Startup Project, then build and run.
5. Keep build artifacts (`bin/`, `obj/`, `.vs/`, `*.user`, `*.suo`) ignored via `.gitignore`.

---

## Author

- **Yassin Konafa** — [GitHub](https://github.com/konafayassin-byte) • [LinkedIn](https://www.linkedin.com/in/yassin-konafa-30896737b) • [Codeforces](https://codeforces.com/profile/YASSIN_KONAFA)