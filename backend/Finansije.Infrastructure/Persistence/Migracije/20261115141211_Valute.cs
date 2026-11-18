using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finansije.Infrastructure.Persistence.Migracije
{
    /// <inheritdoc />
    public partial class Valute : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "kurs_rsd",
                table: "transakcija",
                type: "numeric(18,6)",
                precision: 18,
                scale: 6,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "valuta",
                table: "transakcija",
                type: "character(3)",
                fixedLength: true,
                maxLength: 3,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "iznos_rsd",
                table: "transakcija",
                type: "numeric(14,2)",
                precision: 14,
                scale: 2,
                nullable: false,
                computedColumnSql: "round(iznos * kurs_rsd, 2)",
                stored: true);

            migrationBuilder.CreateTable(
                name: "kurs",
                columns: table => new
                {
                    datum = table.Column<DateOnly>(type: "date", nullable: false),
                    valuta = table.Column<string>(type: "character(3)", fixedLength: true, maxLength: 3, nullable: false),
                    rsd_za_jedinicu = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_kurs", x => new { x.datum, x.valuta });
                    table.CheckConstraint("ck_kurs_pozitivan", "rsd_za_jedinicu > 0");
                });

            migrationBuilder.AddCheckConstraint(
                name: "ck_transakcija_kurs_pozitivan",
                table: "transakcija",
                sql: "kurs_rsd > 0");

            migrationBuilder.AddCheckConstraint(
                name: "ck_transakcija_valuta_format",
                table: "transakcija",
                sql: "valuta ~ '^[A-Z]{3}$'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "kurs");

            migrationBuilder.DropCheckConstraint(
                name: "ck_transakcija_kurs_pozitivan",
                table: "transakcija");

            migrationBuilder.DropCheckConstraint(
                name: "ck_transakcija_valuta_format",
                table: "transakcija");

            migrationBuilder.DropColumn(
                name: "iznos_rsd",
                table: "transakcija");

            migrationBuilder.DropColumn(
                name: "kurs_rsd",
                table: "transakcija");

            migrationBuilder.DropColumn(
                name: "valuta",
                table: "transakcija");
        }
    }
}
