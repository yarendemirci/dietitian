using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dietitian.Data.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Paketlers",
                columns: table => new
                {
                    PaketId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tur = table.Column<int>(type: "int", nullable: false),
                    Ay = table.Column<int>(type: "int", nullable: false),
                    Fiyat = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EskiFiyat = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Paketlers", x => x.PaketId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false),
                    CurrentWeightKg = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TargetWeightKg = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ResetToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResetTokenExpiration = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    HeightCm = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "SatinAlims",
                columns: table => new
                {
                    SatinAlimId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PaketId = table.Column<int>(type: "int", nullable: false),
                    PriceAtPurchase = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    UserId1 = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SatinAlims", x => x.SatinAlimId);
                    table.ForeignKey(
                        name: "FK_SatinAlims_Paketlers_PaketId",
                        column: x => x.PaketId,
                        principalTable: "Paketlers",
                        principalColumn: "PaketId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SatinAlims_Users_UserId1",
                        column: x => x.UserId1,
                        principalTable: "Users",
                        principalColumn: "UserId");
                });

            migrationBuilder.InsertData(
                table: "Paketlers",
                columns: new[] { "PaketId", "Ad", "Ay", "EskiFiyat", "Fiyat", "Tur", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "Online Diyet 1 Ay", 1, null, 1800m, 0, new DateTime(2025, 8, 19, 6, 19, 43, 64, DateTimeKind.Utc).AddTicks(9500) },
                    { 2, "Yüz Yüze Diyet 1 Ay", 1, null, 3000m, 1, new DateTime(2025, 8, 19, 6, 19, 43, 64, DateTimeKind.Utc).AddTicks(9500) },
                    { 3, "Online Diyet 3 Ay", 3, null, 4500m, 0, new DateTime(2025, 8, 19, 6, 19, 43, 64, DateTimeKind.Utc).AddTicks(9500) },
                    { 4, "Yüz Yüze Diyet 3 Ay", 3, null, 7500m, 1, new DateTime(2025, 8, 19, 6, 19, 43, 64, DateTimeKind.Utc).AddTicks(9500) },
                    { 5, "Online Diyet 6 Ay", 6, null, 8000m, 0, new DateTime(2025, 8, 19, 6, 19, 43, 64, DateTimeKind.Utc).AddTicks(9500) },
                    { 6, "Yüz Yüze Diyet 6 Ay", 6, null, 13000m, 1, new DateTime(2025, 8, 19, 6, 19, 43, 64, DateTimeKind.Utc).AddTicks(9510) },
                    { 7, "Online Diyet 12 Ay", 12, null, 14000m, 0, new DateTime(2025, 8, 19, 6, 19, 43, 64, DateTimeKind.Utc).AddTicks(9510) },
                    { 8, "Yüz Yüze Diyet 12 Ay", 12, null, 22000m, 1, new DateTime(2025, 8, 19, 6, 19, 43, 64, DateTimeKind.Utc).AddTicks(9510) },
                    { 9, "Detoks Kampı 1 Ay", 1, null, 4000m, 2, new DateTime(2025, 8, 19, 6, 19, 43, 64, DateTimeKind.Utc).AddTicks(9510) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_SatinAlims_PaketId",
                table: "SatinAlims",
                column: "PaketId");

            migrationBuilder.CreateIndex(
                name: "IX_SatinAlims_UserId1",
                table: "SatinAlims",
                column: "UserId1");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SatinAlims");

            migrationBuilder.DropTable(
                name: "Paketlers");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
