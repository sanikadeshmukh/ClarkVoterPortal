# ClarkVoterPortal

An ASP.NET Core MVC web app built on Clark County, Nevada's public voter file (Boulder City, 13,716 voters, 20 elections from 2017 to 2026). Built by Sanika Prashant Deshmukh as hands-on practice with the county's own data and stack.

## What it does
- **Precincts:** voter totals, active voters and % active for each precinct
- **Turnout report:** votes per election split into mail, early and in person, with a stacked Chart.js chart and CSV export
- **REST API:** turnout data as JSON, documented with Swagger/OpenAPI (Development only)
- **Roles:** login with ASP.NET Identity; Analysts see reports, only Admins see the data-load history
- **Audit logging:** every CSV export is logged with the user and time
- **Health check:** `/health` reports whether the app and its database are up

## Tech stack
C#, .NET 10, ASP.NET Core MVC, Entity Framework Core, SQL Server, T-SQL stored procedures, ASP.NET Identity, Bootstrap,
