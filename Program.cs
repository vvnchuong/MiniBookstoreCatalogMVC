using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Serilog;
using BookstoreCatalog.Mvc.Data;
using BookstoreCatalog.Mvc.Options;
using BookstoreCatalog.Mvc.Services;
using System.Text.Json;

// Serilog setup
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("logs/bookstore-.txt", rollingInterval: RollingInterval.Day)
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Serilog
    builder.Host.UseSerilog((context, services, config) => config
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File("logs/bookstore-.txt", rollingInterval: RollingInterval.Day));

    // MVC
    builder.Services.AddControllersWithViews();

    // Options Pattern
    builder.Services.Configure<AppSettings>(
        builder.Configuration.GetSection("AppSettings"));

    // EF Core — SQLite, Scoped
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlite(
            builder.Configuration.GetConnectionString("DefaultConnection")));

    // Services
    builder.Services.AddScoped<IBookService, BookService>();

    // ProblemDetails
    builder.Services.AddProblemDetails(options =>
    {
        options.CustomizeProblemDetails = context =>
        {
            context.ProblemDetails.Extensions["traceId"] =
                context.HttpContext.TraceIdentifier;
            context.ProblemDetails.Extensions["timestamp"] =
                DateTimeOffset.UtcNow;
        };
    });

    // Health Checks
    builder.Services.AddHealthChecks()
        .AddCheck("self",
            () => HealthCheckResult.Healthy("Application is running."),
            tags: new[] { "live" })
        .AddDbContextCheck<AppDbContext>("database",
            tags: new[] { "ready" });

    var app = builder.Build();

    // Exception Handling
    if (app.Environment.IsDevelopment())
    {
        app.UseDeveloperExceptionPage();
    }
    else
    {
        app.UseExceptionHandler("/Home/Error");
        app.UseHsts();
    }

    app.UseStatusCodePagesWithReExecute("/Home/StatusCode", "?code={0}");
    app.UseHttpsRedirection();
    app.UseStaticFiles();
    app.UseRouting();
    app.UseAuthorization();

    // Health Check endpoints
    app.MapHealthChecks("/health/live", new HealthCheckOptions
    {
        Predicate = check => check.Tags.Contains("live")
    });

    // /health/ready
    app.MapHealthChecks("/health/ready", new HealthCheckOptions
    {
        Predicate = check => check.Tags.Contains("ready"),
        ResponseWriter = async (context, report) =>
        {
            context.Response.ContentType = "application/json";
            var result = new
            {
                status = report.Status.ToString(),
                checks = report.Entries.Select(e => new
                {
                    name = e.Key,
                    status = e.Value.Status.ToString(),
                    description = e.Value.Description ?? "OK",
                    duration = e.Value.Duration.TotalMilliseconds + "ms"
                }),
                totalDuration = report.TotalDuration.TotalMilliseconds + "ms"
            };
            await context.Response.WriteAsync(JsonSerializer.Serialize(result,
                new JsonSerializerOptions { WriteIndented = true }));
        }
    });

    // API endpoint
    app.MapGet("/api/books/{id:int}", async (int id, AppDbContext db, HttpContext http) =>
    {
        var book = await db.Books
            .Include(b => b.Genre)
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book == null)
        {
            return Results.Problem(
                type: "https://bookstore.edu.vn/problems/book-not-found",
                title: "Book not found",
                detail: $"Không tìm thấy sách có Id = {id}.",
                statusCode: StatusCodes.Status404NotFound,
                instance: http.Request.Path,
                extensions: new Dictionary<string, object?>
                {
                    ["errorCode"] = "BOOK_NOT_FOUND",
                    ["traceId"] = http.TraceIdentifier
                });
        }

        return Results.Ok(new
        {
            book.Id,
            book.BookCode,
            book.Title,
            book.Author,
            book.Publisher,
            GenreName = book.Genre?.Name,
            book.Price,
            book.Stock
        });
    });

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application failed to start.");
}
finally
{
    Log.CloseAndFlush();
}
