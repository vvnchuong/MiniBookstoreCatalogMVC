using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BookstoreCatalog.Mvc.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Genres",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genres", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sales",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SaleCode = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CustomerName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Note = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sales", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    BookCode = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Isbn = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Author = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Publisher = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Stock = table.Column<int>(type: "INTEGER", nullable: false),
                    MinStock = table.Column<int>(type: "INTEGER", nullable: false),
                    PublishedDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    LastUpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    GenreId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Books_Genres_GenreId",
                        column: x => x.GenreId,
                        principalTable: "Genres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SaleItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SaleId = table.Column<int>(type: "INTEGER", nullable: false),
                    BookId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaleItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SaleItems_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SaleItems_Sales_SaleId",
                        column: x => x.SaleId,
                        principalTable: "Sales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Genres",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Sách phát triển bản thân, tư duy, kỹ năng mềm", "Kỹ năng sống" },
                    { 2, "Tác phẩm dịch từ văn học thế giới", "Văn học nước ngoài" },
                    { 3, "Lập trình, kiến trúc phần mềm, công nghệ", "Công nghệ thông tin" },
                    { 4, "Lịch sử thế giới và Việt Nam", "Lịch sử" },
                    { 5, "Sách dành cho trẻ em và thiếu niên", "Văn học thiếu nhi" }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "BookCode", "GenreId", "Isbn", "LastUpdatedAt", "MinStock", "Price", "PublishedDate", "Publisher", "Stock", "Title" },
                values: new object[,]
                {
                    { 1, "Dale Carnegie", "BOOK-001", 1, "978-604-01-0001-1", new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 86000m, new DateTime(2020, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "NXB Tổng Hợp TP.HCM", 45, "Đắc Nhân Tâm" },
                    { 2, "Paulo Coelho", "BOOK-002", 2, "978-604-01-0002-2", new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, 79000m, new DateTime(2019, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "NXB Hội Nhà Văn", 8, "Nhà Giả Kim" },
                    { 3, "Adam Khoo", "BOOK-003", 1, "978-604-01-0003-3", new DateTime(2025, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 118000m, new DateTime(2018, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "NXB Phụ Nữ", 0, "Tôi Tài Giỏi, Bạn Cũng Thế!" },
                    { 4, "J.K. Rowling", "BOOK-004", 5, "978-604-01-0004-4", new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, 145000m, new DateTime(2017, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "NXB Trẻ", 32, "Harry Potter và Hòn Đá Phù Thủy" },
                    { 5, "Robert C. Martin", "BOOK-005", 3, "978-604-01-0005-5", new DateTime(2025, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 230000m, new DateTime(2021, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "NXB Khoa Học Kỹ Thuật", 3, "Clean Code" },
                    { 6, "Yuval Noah Harari", "BOOK-006", 4, "978-604-01-0006-6", new DateTime(2025, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, 189000m, new DateTime(2019, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "NXB Tri Thức", 17, "Sapiens: Lược Sử Loài Người" },
                    { 7, "David J. Schwartz", "BOOK-007", 1, "978-604-01-0007-7", new DateTime(2025, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 95000m, new DateTime(2020, 7, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "NXB Lao Động", 0, "Dám Nghĩ Lớn" },
                    { 8, "Gang of Four", "BOOK-008", 3, "978-604-01-0008-8", new DateTime(2025, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 275000m, new DateTime(2022, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "NXB Khoa Học Kỹ Thuật", 12, "Design Patterns" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Books_GenreId",
                table: "Books",
                column: "GenreId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleItems_BookId",
                table: "SaleItems",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleItems_SaleId",
                table: "SaleItems",
                column: "SaleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SaleItems");

            migrationBuilder.DropTable(
                name: "Books");

            migrationBuilder.DropTable(
                name: "Sales");

            migrationBuilder.DropTable(
                name: "Genres");
        }
    }
}
