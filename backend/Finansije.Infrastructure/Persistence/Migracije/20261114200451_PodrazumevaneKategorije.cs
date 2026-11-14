using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Finansije.Infrastructure.Persistence.Migracije
{
    /// <inheritdoc />
    public partial class PodrazumevaneKategorije : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "kategorija",
                columns: new[] { "id", "arhivirana", "boja", "ikonica", "korisnik_id", "naziv", "tajna", "tip" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), false, "#E57373", "shopping_cart", null, "Namirnice", false, "Rashod" },
                    { new Guid("00000000-0000-0000-0000-000000000002"), false, "#64B5F6", "home", null, "Stanovanje", false, "Rashod" },
                    { new Guid("00000000-0000-0000-0000-000000000003"), false, "#FFB74D", "bolt", null, "Režije", false, "Rashod" },
                    { new Guid("00000000-0000-0000-0000-000000000004"), false, "#4DB6AC", "directions_bus", null, "Prevoz", false, "Rashod" },
                    { new Guid("00000000-0000-0000-0000-000000000005"), false, "#F06292", "local_hospital", null, "Zdravlje", false, "Rashod" },
                    { new Guid("00000000-0000-0000-0000-000000000006"), false, "#BA68C8", "checkroom", null, "Odeća i obuća", false, "Rashod" },
                    { new Guid("00000000-0000-0000-0000-000000000007"), false, "#FF8A65", "celebration", null, "Zabava i izlasci", false, "Rashod" },
                    { new Guid("00000000-0000-0000-0000-000000000008"), false, "#7986CB", "school", null, "Obrazovanje", false, "Rashod" },
                    { new Guid("00000000-0000-0000-0000-000000000009"), false, "#A1887F", "subscriptions", null, "Pretplate", false, "Rashod" },
                    { new Guid("00000000-0000-0000-0000-000000000010"), false, "#F48FB1", "redeem", null, "Pokloni", false, "Rashod" },
                    { new Guid("00000000-0000-0000-0000-000000000011"), false, "#90A4AE", "more_horiz", null, "Ostali rashodi", false, "Rashod" },
                    { new Guid("00000000-0000-0000-0000-000000000101"), false, "#81C784", "payments", null, "Plata", false, "Prihod" },
                    { new Guid("00000000-0000-0000-0000-000000000102"), false, "#AED581", "workspace_premium", null, "Stipendija", false, "Prihod" },
                    { new Guid("00000000-0000-0000-0000-000000000103"), false, "#4DD0E1", "work", null, "Honorari", false, "Prihod" },
                    { new Guid("00000000-0000-0000-0000-000000000104"), false, "#FFD54F", "card_giftcard", null, "Primljeni pokloni", false, "Prihod" },
                    { new Guid("00000000-0000-0000-0000-000000000105"), false, "#A5D6A7", "attach_money", null, "Ostali prihodi", false, "Prihod" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "kategorija",
                keyColumn: "id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "kategorija",
                keyColumn: "id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "kategorija",
                keyColumn: "id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "kategorija",
                keyColumn: "id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "kategorija",
                keyColumn: "id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "kategorija",
                keyColumn: "id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "kategorija",
                keyColumn: "id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000007"));

            migrationBuilder.DeleteData(
                table: "kategorija",
                keyColumn: "id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000008"));

            migrationBuilder.DeleteData(
                table: "kategorija",
                keyColumn: "id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000009"));

            migrationBuilder.DeleteData(
                table: "kategorija",
                keyColumn: "id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000010"));

            migrationBuilder.DeleteData(
                table: "kategorija",
                keyColumn: "id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000011"));

            migrationBuilder.DeleteData(
                table: "kategorija",
                keyColumn: "id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000101"));

            migrationBuilder.DeleteData(
                table: "kategorija",
                keyColumn: "id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000102"));

            migrationBuilder.DeleteData(
                table: "kategorija",
                keyColumn: "id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000103"));

            migrationBuilder.DeleteData(
                table: "kategorija",
                keyColumn: "id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000104"));

            migrationBuilder.DeleteData(
                table: "kategorija",
                keyColumn: "id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000105"));
        }
    }
}
