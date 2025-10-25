using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CQRS.Migrations
{
    /// <inheritdoc />
    public partial class m1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedAt", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 10, 22, 15, 21, 10, 155, DateTimeKind.Utc).AddTicks(1051), "Electronics", new DateTime(2025, 10, 22, 15, 21, 10, 155, DateTimeKind.Utc).AddTicks(1048) },
                    { 2, new DateTime(2025, 10, 22, 15, 21, 10, 155, DateTimeKind.Utc).AddTicks(1053), "Books", new DateTime(2025, 10, 22, 15, 21, 10, 155, DateTimeKind.Utc).AddTicks(1053) },
                    { 3, new DateTime(2025, 10, 22, 15, 21, 10, 155, DateTimeKind.Utc).AddTicks(1054), "Clothes", new DateTime(2025, 10, 22, 15, 21, 10, 155, DateTimeKind.Utc).AddTicks(1054) }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "Name", "Price", "Stock", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 10, 22, 15, 21, 10, 155, DateTimeKind.Utc).AddTicks(1226), "Laptop", 15000m, 10, new DateTime(2025, 10, 22, 15, 21, 10, 155, DateTimeKind.Utc).AddTicks(1226) },
                    { 2, 2, new DateTime(2025, 10, 22, 15, 21, 10, 155, DateTimeKind.Utc).AddTicks(1230), "C# Book", 300m, 50, new DateTime(2025, 10, 22, 15, 21, 10, 155, DateTimeKind.Utc).AddTicks(1230) },
                    { 3, 3, new DateTime(2025, 10, 22, 15, 21, 10, 155, DateTimeKind.Utc).AddTicks(1232), "T-Shirt", 200m, 30, new DateTime(2025, 10, 22, 15, 21, 10, 155, DateTimeKind.Utc).AddTicks(1232) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
