using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finansije.Infrastructure.Persistence.Migracije
{
    /// <inheritdoc />
    public partial class Inicijalna : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "korisnik",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    lozinka_hash = table.Column<string>(type: "text", nullable: false),
                    ime = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    valuta = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    uloga = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    kreiran = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_korisnik", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "kategorija",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    korisnik_id = table.Column<Guid>(type: "uuid", nullable: true),
                    naziv = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    tip = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    ikonica = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    boja = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: true),
                    tajna = table.Column<bool>(type: "boolean", nullable: false),
                    arhivirana = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_kategorija", x => x.id);
                    table.CheckConstraint("ck_kategorija_tajna_samo_korisnicka", "NOT tajna OR korisnik_id IS NOT NULL");
                    table.ForeignKey(
                        name: "fk_kategorija_korisnik_korisnik_id",
                        column: x => x.korisnik_id,
                        principalTable: "korisnik",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "sef",
                columns: table => new
                {
                    korisnik_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pin_hash = table.Column<string>(type: "text", nullable: false),
                    neuspeli_pokusaji = table.Column<int>(type: "integer", nullable: false),
                    zakljucan_do = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sef", x => x.korisnik_id);
                    table.ForeignKey(
                        name: "fk_sef_korisnik_korisnik_id",
                        column: x => x.korisnik_id,
                        principalTable: "korisnik",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "transakcija",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    korisnik_id = table.Column<Guid>(type: "uuid", nullable: false),
                    kategorija_id = table.Column<Guid>(type: "uuid", nullable: false),
                    iznos = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    datum = table.Column<DateOnly>(type: "date", nullable: false),
                    opis = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    kreirana = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_transakcija", x => x.id);
                    table.CheckConstraint("ck_transakcija_iznos_pozitivan", "iznos > 0");
                    table.ForeignKey(
                        name: "fk_transakcija_kategorija_kategorija_id",
                        column: x => x.kategorija_id,
                        principalTable: "kategorija",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_transakcija_korisnik_korisnik_id",
                        column: x => x.korisnik_id,
                        principalTable: "korisnik",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_kategorija_korisnik_id_naziv",
                table: "kategorija",
                columns: new[] { "korisnik_id", "naziv" },
                unique: true)
                .Annotation("Npgsql:NullsDistinct", false);

            migrationBuilder.CreateIndex(
                name: "ix_korisnik_email",
                table: "korisnik",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_transakcija_kategorija_id",
                table: "transakcija",
                column: "kategorija_id");

            migrationBuilder.CreateIndex(
                name: "ix_transakcija_korisnik_id_datum",
                table: "transakcija",
                columns: new[] { "korisnik_id", "datum" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sef");

            migrationBuilder.DropTable(
                name: "transakcija");

            migrationBuilder.DropTable(
                name: "kategorija");

            migrationBuilder.DropTable(
                name: "korisnik");
        }
    }
}
