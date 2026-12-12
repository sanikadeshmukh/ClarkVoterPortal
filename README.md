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
