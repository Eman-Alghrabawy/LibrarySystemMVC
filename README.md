# Library System — MVC (same style as DEPI MVC Demo)

3 projects, .NET 10 / EF Core 10 / SQL Server:
- `LibrarySystem.PL` — MVC (Controllers, Views, ViewModels, AutoMapper profiles)
- `LibrarySystem.BLL` — Generic Repository + UnitOfWork + Services (`Result<T>` / `PaginatedList<T>`)
- `LibrarySystem.DAL` — Entities + `ApplicationDbContext` (IdentityDbContext, like the Demo)

Relationships:
- Author One-to-Many Book
- Book Many-to-Many Borrower through Loan — Loan has a **composite key (BookId + BorrowerId)**,
  so it does not inherit from `BaseEntity` and its Details/Edit/Delete take both ids.

## Before you run (in order)

### 1) Check the connection string
Open `LibrarySystem.PL/appsettings.json` and make sure `DefaultConnection` matches your SQL Server.
Database name used: `DEPI_Library_MVC`.

### 2) Create the migration — there is only ONE DbContext this time
Open **Package Manager Console** in Visual Studio and run:

```
Add-Migration InitialCreate -Project LibrarySystem.DAL -StartupProject LibrarySystem.PL -Context ApplicationDbContext
Update-Database -Project LibrarySystem.DAL -StartupProject LibrarySystem.PL -Context ApplicationDbContext
```

Notes from last time:
- Do NOT rename the generated `Migrations` folder to the singular `Migration` —
  that was the CS0118 error in the Web API project.
- There is no second (Authentication) context here: the Demo's DbContext is an
  IdentityDbContext but Identity is never actually registered/used, and this
  project keeps that same style.

### 3) Run
Set `LibrarySystem.PL` as the startup project and run. Home page opens;
use the navbar: Authors / Books / Borrowers / Loans.

## Suggested test order
1. Authors → Create an author.
2. Books → Create a book and pick the author (check the Author column shows in Index,
   and that Search by title also works).
3. Borrowers → Create a borrower.
4. Loans → Create a loan (pick Book + Borrower).
5. Loans → Try creating the SAME Book+Borrower loan again → you should get
   "This Book is already loaned to this Borrower."
6. Loans → Edit the loan and set a ReturnDate; try a ReturnDate before the LoanDate → rejected.
7. Test Details / Edit / Delete on each page, and the Previous/Next pagination.

## Bug fixes applied vs the Demo (style unchanged)
- Book Index without search now Includes the Author (Demo's Employees Index was empty without search).
- Book Edit/Create POST reloads the Author dropdown when ModelState is invalid.
- Details/Delete partial fields are `readonly`.
- No hard-coded `ViewData["name"]`, and page headings match their pages.
- Departments-style validation spans are active (they were commented out in the Demo).
- No image upload in this project: none of the entities has an image, so
  `DocumentSettings` / `wwwroot/Files/Images` from the Demo are not included.

## Not verified by Luna
This code was NOT build-verified (dotnet is not available in Luna's environment).
You run restore / migration / run yourself; if any error appears, send a screenshot.
