# Employee Management System

A small web application for managing departments and employees, with a payroll report
that separates salary from tax at 10%.

Built for the Solution Developer assignment. Stack is .NET 8, ASP.NET Core MVC,
Entity Framework Core 8 and Microsoft SQL Server.

## Screens

| Path | What it is |
| --- | --- |
| `/` | Overview. Active headcount, departments, gross payroll and tax. |
| `/Employees` | Employee list with search and filters. Add, edit, delete, or mark a leaver. |
| `/Employees/Details/{id}` | One employee, with annual and monthly gross, tax and net. |
| `/Departments` | Departments. A department that still has staff cannot be deleted. |
| `/Reports/Payroll` | The report. Also downloadable as CSV. |

## The report

Payroll cost per department: headcount, gross, tax, net, average salary, salary range,
and each department's share of the total.

I chose this over a list of employees with a tax column, because that list already exists
on the employee screen and repeating it adds nothing. The question this data is actually
asked is what each part of the organisation costs and how much of that is tax.

Leavers are excluded by default, since "what does payroll cost" normally means going
forward. A checkbox puts them back in for a historical view.

## Running it locally

You need the .NET 8 SDK and a SQL Server you can reach: LocalDB, Express, a container,
or the assigned Azure database.

For Azure SQL with Entra ID the string looks like this:

```
Server=tcp:<host>,1433;Initial Catalog=<database>;
Authentication=Active Directory Password;User Id=<account>;Password=<password>;
Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
```

On startup the app applies any outstanding migrations. If the database is empty it also
inserts about a dozen sample employees, so the screens and the report are not blank the
first time you open them. Set `Database:SeedSampleData` to `false` to turn that off.


## Deploying to Azure App Service

1. Publish from Visual Studio or VS Code, or run
   `az webapp up --name <app> --resource-group <rg> --runtime "DOTNET|8.0"`, or
   `dotnet publish -c Release` and upload the output through the portal.

2. Set the connection string in App Service configuration rather than in the repository.
   Either a connection string entry of type SQLAzure named `DefaultConnection`, or an
   application setting named `ConnectionStrings__DefaultConnection`. Both end up at the
   same configuration key.

4. Migrations run on first start. Where a DBA has to apply the schema instead,
   `deploy/schema.sql` does the same job and is safe to run more than once.


## How it is put together

```
src/EmployeeManagement.Web
  Controllers/          Departments, Employees, Reports, Home
  Data/                 DbContext, migrations, startup seeding
  Models/Entities/      Department, Employee
  Models/ViewModels/    Form and display models
  Payroll/              Tax calculation and the report
  Views/
deploy/schema.sql       Idempotent script, for DBA-applied schema changes
```

Controllers stay thin. Anything to do with money lives in `Payroll/`.

## Decisions

### Tax is calculated, never stored

`Employee` has a salary column and nothing else about pay. Tax and net are worked out by
`PayrollCalculator`, which is the only place in the application that knows the rate.

Storing them would mean two sources of truth that come apart the first time a salary is
corrected or the rate moves. The cost of not storing them is that the application cannot
tell you what tax was charged in a past year under an older rate. That needs dated payroll
run records, which is a different data model rather than an extra column, and I left it
out. See below.

### The rate is configuration

`Payroll:TaxRate` is bound and validated at startup. The brief fixes it at 10%, but a tax
rate is a policy input rather than a language constant, and putting it in configuration
means a rate change is a deployment instead of a code change.


### Department totals add up per-employee tax

Tax is calculated for each person and then summed, rather than taking 10% of the
department total. At a flat rate the two agree to within a cent, but per employee is what
payroll actually charges, and the choice still holds if the rate ever becomes banded.

### Employees are deactivated, not deleted

A leaver keeps their row with `IsActive` set to false. Deleting them would quietly change
last month's department totals. Hard delete still exists for genuine data entry mistakes,
behind a confirmation screen that points you at "mark as leaver" first.

### Deleting a department with staff is refused

The foreign key is `Restrict`, not `Cascade`. Deleting a department must never take people
with it. The controller checks first so you get a sentence explaining the problem instead
of a database error.


## What I left out

Deciding what not to build was part of the exercise, so here is the reasoning.

**Authentication.** Salary data would need it in reality. It is the largest single
addition, it was not asked for, and half-finished auth is worse than none. In production
this would sit behind Entra ID with a role check on the report.

**Payroll history and audit.** The application answers what payroll costs now. Historical
runs need dated payroll run and payslip tables, which is a second data model rather than
an extension of this one.

**Pagination.** The employee list loads every matching row. That is fine at this size and
I would rather say so than add paging nobody needs yet. Past a few thousand employees it
has to change.


**Soft delete for departments.** There are few of them and they are rarely removed. The
restrict rule covers the real risk.

# Note on AI assistance

I used Claude to build this.

## What I asked for

It helped me in creating database seeding , Export of Report using CSV helper

**Also**

Tax calculated rather than stored, with the rate in configuration. The rounding rules,
including deriving net by subtraction so the columns reconcile. Restrict rather than
cascade on the department foreign key. View models bound to forms instead of entities. The
test suite.

