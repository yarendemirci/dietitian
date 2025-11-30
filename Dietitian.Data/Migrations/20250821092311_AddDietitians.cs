using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dietitian.Data.Migrations
{
    public partial class AddDietitians : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "Users",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Paketlers",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "Ad",
                table: "Paketlers",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "Paketlers",
                keyColumn: "PaketId",
                keyValue: 1,
                column: "UpdatedAt",
                value: new DateTime(2025, 8, 21, 9, 23, 10, 944, DateTimeKind.Utc).AddTicks(4410));

            migrationBuilder.UpdateData(
                table: "Paketlers",
                keyColumn: "PaketId",
                keyValue: 2,
                column: "UpdatedAt",
                value: new DateTime(2025, 8, 21, 9, 23, 10, 944, DateTimeKind.Utc).AddTicks(4410));

            migrationBuilder.UpdateData(
                table: "Paketlers",
                keyColumn: "PaketId",
                keyValue: 3,
                column: "UpdatedAt",
                value: new DateTime(2025, 8, 21, 9, 23, 10, 944, DateTimeKind.Utc).AddTicks(4410));

            migrationBuilder.UpdateData(
                table: "Paketlers",
                keyColumn: "PaketId",
                keyValue: 4,
                column: "UpdatedAt",
                value: new DateTime(2025, 8, 21, 9, 23, 10, 944, DateTimeKind.Utc).AddTicks(4410));

            migrationBuilder.UpdateData(
                table: "Paketlers",
                keyColumn: "PaketId",
                keyValue: 5,
                column: "UpdatedAt",
                value: new DateTime(2025, 8, 21, 9, 23, 10, 944, DateTimeKind.Utc).AddTicks(4420));

            migrationBuilder.UpdateData(
                table: "Paketlers",
                keyColumn: "PaketId",
                keyValue: 6,
                column: "UpdatedAt",
                value: new DateTime(2025, 8, 21, 9, 23, 10, 944, DateTimeKind.Utc).AddTicks(4420));

            migrationBuilder.UpdateData(
                table: "Paketlers",
                keyColumn: "PaketId",
                keyValue: 7,
                column: "UpdatedAt",
                value: new DateTime(2025, 8, 21, 9, 23, 10, 944, DateTimeKind.Utc).AddTicks(4420));

            migrationBuilder.UpdateData(
                table: "Paketlers",
                keyColumn: "PaketId",
                keyValue: 8,
                column: "UpdatedAt",
                value: new DateTime(2025, 8, 21, 9, 23, 10, 944, DateTimeKind.Utc).AddTicks(4420));

            migrationBuilder.UpdateData(
                table: "Paketlers",
                keyColumn: "PaketId",
                keyValue: 9,
                column: "UpdatedAt",
                value: new DateTime(2025, 8, 21, 9, 23, 10, 944, DateTimeKind.Utc).AddTicks(4420));

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Paketlers_Tur_Ay",
                table: "Paketlers",
                columns: new[] { "Tur", "Ay" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_Email",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Paketlers_Tur_Ay",
                table: "Paketlers");

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256);

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Paketlers",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETUTCDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "Ad",
                table: "Paketlers",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.UpdateData(
                table: "Paketlers",
                keyColumn: "PaketId",
                keyValue: 1,
                column: "UpdatedAt",
                value: new DateTime(2025, 8, 19, 6, 19, 43, 64, DateTimeKind.Utc).AddTicks(9500));

            migrationBuilder.UpdateData(
                table: "Paketlers",
                keyColumn: "PaketId",
                keyValue: 2,
                column: "UpdatedAt",
                value: new DateTime(2025, 8, 19, 6, 19, 43, 64, DateTimeKind.Utc).AddTicks(9500));

            migrationBuilder.UpdateData(
                table: "Paketlers",
                keyColumn: "PaketId",
                keyValue: 3,
                column: "UpdatedAt",
                value: new DateTime(2025, 8, 19, 6, 19, 43, 64, DateTimeKind.Utc).AddTicks(9500));

            migrationBuilder.UpdateData(
                table: "Paketlers",
                keyColumn: "PaketId",
                keyValue: 4,
                column: "UpdatedAt",
                value: new DateTime(2025, 8, 19, 6, 19, 43, 64, DateTimeKind.Utc).AddTicks(9500));

            migrationBuilder.UpdateData(
                table: "Paketlers",
                keyColumn: "PaketId",
                keyValue: 5,
                column: "UpdatedAt",
                value: new DateTime(2025, 8, 19, 6, 19, 43, 64, DateTimeKind.Utc).AddTicks(9500));

            migrationBuilder.UpdateData(
                table: "Paketlers",
                keyColumn: "PaketId",
                keyValue: 6,
                column: "UpdatedAt",
                value: new DateTime(2025, 8, 19, 6, 19, 43, 64, DateTimeKind.Utc).AddTicks(9510));

            migrationBuilder.UpdateData(
                table: "Paketlers",
                keyColumn: "PaketId",
                keyValue: 7,
                column: "UpdatedAt",
                value: new DateTime(2025, 8, 19, 6, 19, 43, 64, DateTimeKind.Utc).AddTicks(9510));

            migrationBuilder.UpdateData(
                table: "Paketlers",
                keyColumn: "PaketId",
                keyValue: 8,
                column: "UpdatedAt",
                value: new DateTime(2025, 8, 19, 6, 19, 43, 64, DateTimeKind.Utc).AddTicks(9510));

            migrationBuilder.UpdateData(
                table: "Paketlers",
                keyColumn: "PaketId",
                keyValue: 9,
                column: "UpdatedAt",
                value: new DateTime(2025, 8, 19, 6, 19, 43, 64, DateTimeKind.Utc).AddTicks(9510));
        }
    }
}
