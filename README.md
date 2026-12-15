# ClarkVoterPortal

An ASP.NET Core MVC web app built on Clark County, Nevada's public voter file (Boulder City: 13,716 voters, 20 elections from 2017 to 2026). Built by Sanika Prashant Deshmukh as hands-on practice with the county's own data and technology stack.

## Features
- **Precincts:** total voters, active voters and % active per precinct, with a totals row
- **Turnout report:** votes per election split into mail, early and in person, with a stacked Chart.js chart and CSV export
- **Party breakdown:** party share with a precinct filter and a doughnut chart
- **Voter browse:** server-side filter, sort and paging over non-confidential voters, showing no names, addresses or registration numbers
- **Live turnout (Blazor):** a Blazor Server component inside an MVC page that updates instantly
- **Precinct notes (Admin):** a form with validation, an anti-forgery token and a table created by an EF Core migration
- **Data quality (Admin):** checks for missing, out-of-range and orphan records
- **Import log (Admin):** history of every data load
- **REST API:** turnout data as JSON, documented with Swagger/OpenAPI (Development only)
- **SSRS paginated report:** turnout by precinct and party with an election parameter, drilldown and PDF export (`Reports/TurnoutByPrecinct.rdl`)
- **Audit logging:** every CSV export is logged with the user and time
- **Health check:** `/health` reports whether the app and its database are up

## Tech stack
C#, .NET 10, ASP.NET Core MVC, Blazor Server, Entity Framework Core, SQL Server, T-SQL stored procedures, ASP.NET Identity, Bootstrap, jQuery validation, Chart.js, Swagger, SSRS / Power BI Report Builder, xUnit, IIS, Git, GitHub Actions

## Architecture
- **Database (SQL Server):** the raw file is bulk-loaded into a staging table, then a stored procedure cleans it into normalized tables (Voter, VoteHistory, Precinct, Election, Party, VoteType). It runs in one transaction with TRY/CATCH, an error table for rejected rows and an import log.
- **Data layer:** EF Core, scaffolded database-first for the voter tables; migrations for the Identity and notes tables
- **Service layer:** `IReportService` holds the query logic and is injected with dependency injection, so the web pages, the API, the Blazor component, the CSV export and the unit tests all share one query
- **Web layer:** thin MVC controllers, view models and Razor views, plus an API controller

## Security and privacy
- The voter file is public record but contains names and addresses. The app shows **totals only**, and the browse page selects only non-identifying columns.
- Confidential voters are excluded from the browse page.
- Role-based access with ASP.NET Identity: Analysts view reports, and only Admins see the import log, data quality and notes pages. Enforced on the
## Demo walkthrough

<!-- Drag clarkvoterportal_demo.mp4 into the GitHub README editor here; GitHub turns it into a playable video link. -->

A 2.5-minute screen recording of the app, signed in first as an **Admin** and then as an **Analyst**.

> Privacy: the app never shows voter names, addresses, phone numbers or registration numbers. Confidential voters are excluded from the browse page, and reports show totals only.

### Roles at a glance

| Page | Analyst | Admin |
|---|:---:|:---:|
| Home, Privacy | ✓ | ✓ |
| Precincts, Turnout, Voters, Party | ✓ | ✓ |
| Live turnout (Blazor), Precinct notes | | ✓ |
| Import, Import log, Data quality | | ✓ |

The navigation bar only shows the pages your role can use, and the controllers enforce the same rules with `[Authorize(Roles = "...")]`.

---

### 1. Home (0:00)
The landing page after sign-in. The top bar shows who is signed in (for example `admin@test.local`) and the pages that role can open.

### 2. Precincts (0:04)
**What it shows:** the 4 Boulder City precincts with their Assembly and Senate districts, total voters, active voters and percent active, plus a total row (13,716 voters, 12,114 active).
**How to use it:** open it from the top bar; it's read-only.
**How it works:** `PrecinctsController` asks `IReportService`, which groups voters by precinct with EF Core (`GROUP BY` in SQL) using `AsNoTracking` for fast reads.

### 3. Turnout by election (0:08)
**What it shows:** every election in the file (2017 to 2026) with total voters and the split by mail, early and in person, followed by a stacked bar chart.
**How to use it:** scroll for the chart, or click **Download CSV** to get the same table as a spreadsheet.
**How it works:** the table and chart (Chart.js) come from the same service query; `TurnoutCsv` streams the CSV and writes an audit log entry for the export.

### 4. Voters (0:24)
**What it shows:** a browse page of non-confidential voters with precinct, party, status, birth year and registration date. No names, addresses or registration numbers.
**How to use it:**
- Pick a precinct and/or party and click **Filter** (for example precinct 7545 + DEM = 478 voters). **Clear** resets it.
- Click the **Birth year** or **Registered** headers to sort.
- Use **Previous / Next** to page through results (for example "Page 1 of 33").

**How it works:** filtering, sorting and paging all run in SQL Server. `Skip/Take` becomes `OFFSET/FETCH`, so only one page of rows is ever sent to the browser.

### 5. Party breakdown (0:48)
**What it shows:** registered voters by party (REP, NP, DEM, IAP, OTH, LPN, GRN) with counts, percentages and a donut chart.
**How to use it:** choose **All precincts** or one precinct and click **Show**.

### 6. Import log (Admin, 1:00)
**What it shows:** the history of every voter file load: file name, time, rows loaded, rows rejected, and the result note (for example `usp_LoadVoters succeeded`).
**Why it matters:** it is the audit trail for data loads, so an admin can confirm every run loaded cleanly (13,716 rows, 0 rejected).

### 7. Data quality (Admin, 1:04)
**What it shows:** automatic checks on the loaded data: total voters, missing birth year, birth year out of range, missing registration date, missing party, voters who never voted, and confidential records hidden from browsing (244).
**How to use it:** check it after every import. Any non-zero number in the "missing" or "out of range" rows needs a look.

### 8. Live turnout, Blazor (Admin, 1:08)
**What it shows:** pick an election and the voted, mail, early and in-person numbers (with percentages) update instantly, without reloading the page.
**How it works:** a Blazor Server component (`TurnoutPicker.razor`) embedded in an MVC view, talking to the server over SignalR.

### 9. Precinct notes (Admin, 1:24)
**What it shows:** short notes staff leave about a precinct, with who wrote each one and when.
**How to use it:** choose a precinct, type a note, click **Save note**. A green "Note saved." message confirms it and the note appears at the top of the list.
**How it works:** data annotations validate the input, an anti-forgery token protects the form, and POST/Redirect/GET prevents a double save on refresh. The `PrecinctNotes` table was added with an EF Core migration.

### 10. Import voter file (Admin, 1:44)
**What it shows:** an upload form for the county voter file (.txt or .csv).

https://github.com/user-attachments/assets/17b23a7e-5a3c-4522-b82b-e341639c7d76


**How to use it:** click **Choose File**, pick the file, click **Upload and load**. You land on the Import log with "Import finished" and the new row at the top.
**How it works:**
1. The app saves the upload under a server-chosen name in the approved imports folder.
2. `usp_ImportVoterFile` checks the path, empties the staging table and runs `BULK INSERT`.
3. It then calls `usp_LoadVoters`, which validates every row inside one transaction (TRY/CATCH, rollback on error), sends bad rows to `VoterLoadErrors`, and writes the run to `ImportLog`.

### 11. Signing in as an Analyst (2:08)
**What it shows:** after logging out, the top bar shows only public pages. Signing in as `analyst@test.local` gives Home, Privacy, Precincts, Turnout, Voters and Party, with no admin pages.
**Why it matters:** it demonstrates role-based access with ASP.NET Core Identity.

---

*Test accounts (`admin@test.local`, `analyst@test.local`) exist only in the local development database.*
