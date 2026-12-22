using EmployeeManagement.Web.Data;
using EmployeeManagement.Web.Payroll;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// --- Payroll configuration -------------------------------------------------
builder.Services
    .AddOptions<PayrollOptions>()
    .Bind(builder.Configuration.GetSection(PayrollOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddSingleton<IPayrollCalculator, PayrollCalculator>();
builder.Services.AddScoped<IPayrollReportService, PayrollReportService>();

// --- Database --------------------------------------------------------------
// Microsoft SQL Server only, as required by the brief. The connection string is
// never committed: locally it comes from user-secrets, and in Azure from the app
// service's Connection strings / Application settings
// (ConnectionStrings__DefaultConnection).
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "No connection string found. Set ConnectionStrings__DefaultConnection in the app " +
        "service configuration, or run 'dotnet user-secrets set \"ConnectionStrings:DefaultConnection\" " +
        "\"<connection string>\"' locally. It is deliberately not committed to source control.");
}

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString, sql =>
    {
        // Azure SQL drops idle connections and throttles; without this a
        // transient fault surfaces to the user as a 500.
        sql.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: TimeSpan.FromSeconds(10), errorNumbersToAdd: null);
        sql.CommandTimeout(30);
    }));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Lightweight readiness probe: confirms the app can actually reach its database,
// which is the failure everyone hits first after deploying to Azure.
app.MapGet("/health", async (AppDbContext db, CancellationToken ct) =>
    await db.Database.CanConnectAsync(ct)
        ? Results.Ok(new { status = "healthy", database = "reachable" })
        : Results.Json(new { status = "unhealthy", database = "unreachable" }, statusCode: 503));

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");
    var seed = app.Configuration.GetValue("Database:SeedSampleData", true);

    try
    {
        await DatabaseInitializer.InitialiseAsync(db, seed, logger);
    }
    catch (Exception ex)
    {
        // Log and continue: a database outage should surface on /health and on
        // the pages that need data, not stop the site from starting at all.
        logger.LogError(ex, "Database initialisation failed. The application will start, but data pages will fail.");
    }
}

app.Run();

// Exposed so the integration tests can boot the real application host.
public partial class Program { }
