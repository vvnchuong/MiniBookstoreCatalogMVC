using Microsoft.EntityFrameworkCore;
using BookstoreCatalog.Mvc.Data;
using BookstoreCatalog.Mvc.Options;
using BookstoreCatalog.Mvc.Repositories;
using BookstoreCatalog.Mvc.Services;

var builder = WebApplication.CreateBuilder(args);

// ===== MVC =====
builder.Services.AddControllersWithViews();

// ===== Options Pattern: bind AppSettings strongly-typed =====
builder.Services.Configure<AppSettings>(
    builder.Configuration.GetSection("AppSettings"));

// ===== EF Core — SQLite, Scoped lifetime (mỗi request 1 DbContext) =====
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// ===== Repository — Scoped (làm việc cùng DbContext trong 1 request) =====
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<ISaleRepository, SaleRepository>();
builder.Services.AddScoped<IGenreRepository, GenreRepository>();

// ===== Service — Scoped (xử lý nghiệp vụ theo request) =====
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<ISaleService, SaleService>();
builder.Services.AddScoped<IGenreService, GenreService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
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

app.Run();
