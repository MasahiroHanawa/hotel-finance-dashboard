using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HotelFinanceDashboard.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Hotels",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    City = table.Column<string>(type: "text", nullable: false),
                    Country = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hotels", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FinancialRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    HotelId = table.Column<Guid>(type: "uuid", nullable: false),
                    Month = table.Column<DateOnly>(type: "date", nullable: false),
                    BudgetRevenue = table.Column<decimal>(type: "numeric", nullable: false),
                    ActualRevenue = table.Column<decimal>(type: "numeric", nullable: false),
                    OccupancyRate = table.Column<decimal>(type: "numeric", nullable: false),
                    Adr = table.Column<decimal>(type: "numeric", nullable: false),
                    RevPar = table.Column<decimal>(type: "numeric", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinancialRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FinancialRecords_Hotels_HotelId",
                        column: x => x.HotelId,
                        principalTable: "Hotels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Hotels",
                columns: new[] { "Id", "City", "Country", "CreatedAt", "Name" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "New York", "United States", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Grand Plaza Hotel" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "Barcelona", "Spain", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Ocean View Resort" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "Zurich", "Switzerland", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Mountain Lodge" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_FinancialRecords_HotelId",
                table: "FinancialRecords",
                column: "HotelId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FinancialRecords");

            migrationBuilder.DropTable(
                name: "Hotels");
        }
    }
}
