using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BookstoreCatalog.Mvc.Models;

namespace BookstoreCatalog.Mvc.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ===== Genre =====
        modelBuilder.Entity<Genre>(entity =>
        {
            entity.ToTable("Genres");
            entity.HasKey(g => g.Id);
            entity.Property(g => g.Name).IsRequired().HasMaxLength(100);
            entity.Property(g => g.Description).HasMaxLength(300);
        });

        // ===== Book =====
        modelBuilder.Entity<Book>(entity =>
        {
            entity.ToTable("Books");
            entity.HasKey(b => b.Id);
            entity.HasIndex(b => b.BookCode).IsUnique();
            entity.Property(b => b.BookCode).IsRequired().HasMaxLength(20);
            entity.Property(b => b.Isbn).HasMaxLength(30);
            entity.Property(b => b.Title).IsRequired().HasMaxLength(200);
            entity.Property(b => b.Author).IsRequired().HasMaxLength(100);
            entity.Property(b => b.Publisher).HasMaxLength(150);
            entity.Property(b => b.Price).HasColumnType("decimal(18,2)");
            entity.Property(b => b.Description).HasMaxLength(500);
            entity.Property(b => b.ImageUrl).HasMaxLength(300);

            entity.HasQueryFilter(b => !b.IsDeleted);

            entity.HasOne(b => b.Genre)
                  .WithMany(g => g.Books)
                  .HasForeignKey(b => b.GenreId);
        });

        // ===== Sale =====
        modelBuilder.Entity<Sale>(entity =>
        {
            entity.ToTable("Sales");
            entity.HasKey(s => s.Id);
            entity.Property(s => s.SaleCode).IsRequired().HasMaxLength(20);
            entity.Property(s => s.CustomerName).HasMaxLength(100);
            entity.Property(s => s.TotalAmount).HasColumnType("decimal(18,2)");
            entity.Property(s => s.Note).HasMaxLength(300);
        });

        // ===== SaleItem =====
        modelBuilder.Entity<SaleItem>(entity =>
        {
            entity.ToTable("SaleItems");
            entity.HasKey(si => si.Id);
            entity.Property(si => si.UnitPrice).HasColumnType("decimal(18,2)");
            entity.HasOne(si => si.Sale).WithMany(s => s.SaleItems).HasForeignKey(si => si.SaleId);
            entity.HasOne(si => si.Book).WithMany(b => b.SaleItems).HasForeignKey(si => si.BookId);
        });

        // ===== AuditLog =====
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("AuditLogs");
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Action).IsRequired().HasMaxLength(50);
            entity.Property(a => a.EntityName).HasMaxLength(50);
            entity.Property(a => a.UserName).HasMaxLength(100);
            entity.Property(a => a.IpAddress).HasMaxLength(50);
            entity.Property(a => a.Result).HasMaxLength(20);
        });

        // ===== SEED DATA =====
        modelBuilder.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "Kỹ năng sống", Description = "Phát triển bản thân, tư duy" },
            new Genre { Id = 2, Name = "Văn học nước ngoài", Description = "Tác phẩm dịch từ văn học thế giới" },
            new Genre { Id = 3, Name = "Công nghệ thông tin", Description = "Lập trình, kiến trúc phần mềm" },
            new Genre { Id = 4, Name = "Lịch sử", Description = "Lịch sử thế giới và Việt Nam" },
            new Genre { Id = 5, Name = "Văn học thiếu nhi", Description = "Sách dành cho trẻ em" }
        );

        var now = new DateTime(2025, 1, 1);
        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, BookCode = "BOOK-001", Isbn = "978-604-01-0001-1", Title = "Đắc Nhân Tâm", Author = "Dale Carnegie", Publisher = "NXB Tổng Hợp TP.HCM", Price = 86000, Stock = 45, MinStock = 10, GenreId = 1, PublishedDate = new DateTime(2020, 3, 15), CreatedAt = now, IsDeleted = false },
            new Book { Id = 2, BookCode = "BOOK-002", Isbn = "978-604-01-0002-2", Title = "Nhà Giả Kim", Author = "Paulo Coelho", Publisher = "NXB Hội Nhà Văn", Price = 79000, Stock = 8, MinStock = 10, GenreId = 2, PublishedDate = new DateTime(2019, 6, 1), CreatedAt = now, IsDeleted = false },
            new Book { Id = 3, BookCode = "BOOK-003", Isbn = "978-604-01-0003-3", Title = "Tôi Tài Giỏi, Bạn Cũng Thế!", Author = "Adam Khoo", Publisher = "NXB Phụ Nữ", Price = 118000, Stock = 0, MinStock = 5, GenreId = 1, PublishedDate = new DateTime(2018, 9, 20), CreatedAt = now, IsDeleted = false },
            new Book { Id = 4, BookCode = "BOOK-004", Isbn = "978-604-01-0004-4", Title = "Harry Potter và Hòn Đá Phù Thủy", Author = "J.K. Rowling", Publisher = "NXB Trẻ", Price = 145000, Stock = 32, MinStock = 8, GenreId = 5, PublishedDate = new DateTime(2017, 1, 5), CreatedAt = now, IsDeleted = false },
            new Book { Id = 5, BookCode = "BOOK-005", Isbn = "978-604-01-0005-5", Title = "Clean Code", Author = "Robert C. Martin", Publisher = "NXB Khoa Học Kỹ Thuật", Price = 230000, Stock = 3, MinStock = 5, GenreId = 3, PublishedDate = new DateTime(2021, 4, 10), CreatedAt = now, IsDeleted = false },
            new Book { Id = 6, BookCode = "BOOK-006", Isbn = "978-604-01-0006-6", Title = "Sapiens: Lược Sử Loài Người", Author = "Yuval Noah Harari", Publisher = "NXB Tri Thức", Price = 189000, Stock = 17, MinStock = 6, GenreId = 4, PublishedDate = new DateTime(2019, 11, 22), CreatedAt = now, IsDeleted = false },
            new Book { Id = 7, BookCode = "BOOK-007", Isbn = "978-604-01-0007-7", Title = "Dám Nghĩ Lớn", Author = "David J. Schwartz", Publisher = "NXB Lao Động", Price = 95000, Stock = 0, MinStock = 5, GenreId = 1, PublishedDate = new DateTime(2020, 7, 3), CreatedAt = now, IsDeleted = false },
            new Book { Id = 8, BookCode = "BOOK-008", Isbn = "978-604-01-0008-8", Title = "Design Patterns", Author = "Gang of Four", Publisher = "NXB Khoa Học Kỹ Thuật", Price = 275000, Stock = 12, MinStock = 4, GenreId = 3, PublishedDate = new DateTime(2022, 2, 14), CreatedAt = now, IsDeleted = false }
        );
    }
}
