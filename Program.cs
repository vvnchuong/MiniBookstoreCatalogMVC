using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Serilog;
using BookstoreCatalog.Mvc.Data;
using BookstoreCatalog.Mvc.Models;
using BookstoreCatalog.Mvc.Options;
using BookstoreCatalog.Mvc.Services;
using System.Text.Json;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("logs/bookstore-.txt", rollingInterval: RollingInterval.Day)
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, config) => config
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File("logs/bookstore-.txt", rollingInterval: RollingInterval.Day));

    builder.Services.AddControllersWithViews();

    builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

    // ===== Identity =====
    builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

    builder.Services.ConfigureApplicationCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

    // ===== Authorization Policies =====
    builder.Services.AddAuthorization(options =>
    {
        options.AddPolicy("CanViewBook", p => p.RequireRole("Admin", "Staff"));
        options.AddPolicy("CanManageBook", p => p.RequireRole("Admin"));
        options.AddPolicy("CanViewAuditLog", p => p.RequireRole("Admin"));
        options.AddPolicy("CanUploadBookImage", p => p.RequireRole("Admin"));
        options.AddPolicy("CanAdjustStock", p => p.RequireRole("Admin", "Staff"));
    });

    builder.Services.AddHttpContextAccessor();

    // ===== Application Services =====
    builder.Services.AddScoped<IBookService, BookService>();
    builder.Services.AddScoped<IGenreService, GenreService>();
    builder.Services.AddScoped<ISaleService, SaleService>();
    builder.Services.AddScoped<IFileUploadService, FileUploadService>();
    builder.Services.AddScoped<IAuditLogService, AuditLogService>();

    // ===== ProblemDetails =====
    builder.Services.AddProblemDetails(options =>
    {
        options.CustomizeProblemDetails = context =>
        {
            context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
            context.ProblemDetails.Extensions["timestamp"] = DateTimeOffset.UtcNow;
        };
    });

    // ===== Health Checks =====
    builder.Services.AddHealthChecks()
        .AddCheck("self", () => HealthCheckResult.Healthy("Application is running."), tags: new[] { "live" })
        .AddDbContextCheck<AppDbContext>("database", tags: new[] { "ready" });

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

    app.UseStatusCodePagesWithReExecute("/Home/StatusCode", "?code={0}");
    app.UseHttpsRedirection();
    app.UseStaticFiles();
    app.UseRouting();

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapHealthChecks("/health/live", new HealthCheckOptions
    {
        Predicate = check => check.Tags.Contains("live")
    });

    app.MapHealthChecks("/health/ready", new HealthCheckOptions
    {
        Predicate = check => check.Tags.Contains("ready"),
        ResponseWriter = async (context, report) =>
        {
            context.Response.ContentType = "text/html; charset=utf-8";
            var status = report.Status.ToString();
            var color = report.Status == HealthStatus.Healthy ? "#16a34a" : "#dc2626";
            var bg = report.Status == HealthStatus.Healthy ? "#dcfce7" : "#fee2e2";

            var rows = string.Join("", report.Entries.Select(e =>
                $"<tr><td>{e.Key}</td>" +
                $"<td><span style='background:{(e.Value.Status == HealthStatus.Healthy ? "#dcfce7" : "#fee2e2")};color:{(e.Value.Status == HealthStatus.Healthy ? "#16a34a" : "#dc2626")};padding:4px 10px;border-radius:20px;font-weight:700'>{e.Value.Status}</span></td>" +
                $"<td>{e.Value.Description ?? "OK"}</td>" +
                $"<td>{e.Value.Duration.TotalMilliseconds:F1}ms</td></tr>"));

            await context.Response.WriteAsync($@"
<!DOCTYPE html><html lang='vi'><head><meta charset='utf-8'/>
<title>Health Check</title>
<style>
  body{{font-family:'Segoe UI',Arial,sans-serif;background:#f8fafc;padding:40px;color:#0f172a}}
  h2{{margin-bottom:8px}}p{{color:#64748b;margin-bottom:24px}}
  table{{width:100%;border-collapse:collapse;background:white;border-radius:10px;overflow:hidden;box-shadow:0 2px 8px rgba(0,0,0,0.07)}}
  th{{background:#1e293b;color:white;padding:12px 16px;text-align:left}}
  td{{padding:12px 16px;border-bottom:1px solid #e2e8f0}}
  .overall{{margin-top:20px;padding:16px 20px;border-radius:10px;background:{bg};color:{color};font-weight:700;font-size:1.1rem}}
  .btn-back{{
    display:inline-block;padding:9px 16px;border-radius:8px;
    background:white;color:#2563eb;border:1px solid #cbd5e1;
    text-decoration:none;font-size:0.88rem;font-weight:500;
    margin-bottom:20px;
  }}
  .btn-back:hover{{background:#f8fafc;text-decoration:none}}
</style></head><body>
<a href='/' class='btn-back'>← Về trang chủ</a>
<h2>Health Check — /health/ready</h2>
<p>Trạng thái ứng dụng và database.</p>
<table>
  <thead><tr><th>Check</th><th>Status</th><th>Description</th><th>Duration</th></tr></thead>
  <tbody>{rows}</tbody>
</table>
<div class='overall'>Overall Status: {status} — {report.TotalDuration.TotalMilliseconds:F1}ms</div>
</body></html>");
        }
    });

    // ===== API endpoint — ProblemDetails =====
    app.MapGet("/api/books/{id:int}", async (int id, AppDbContext db, HttpContext http) =>
    {
        var book = await db.Books.Include(b => b.Genre).AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);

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

    using (var scope = app.Services.CreateScope())
    {
        await DbInitializer.SeedIdentityAsync(scope.ServiceProvider);
    }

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
