using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finansije.Infrastructure.Persistence.Migracije
{
    /// <inheritdoc />
    public partial class SkriveneKategorije : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "skrivena_kategorija",
                columns: table => new
                {
                    korisnik_id = table.Column<Guid>(type: "uuid", nullable: false),
                    kategorija_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_skrivena_kategorija", x => new { x.korisnik_id, x.kategorija_id });
                    table.ForeignKey(
                        name: "fk_skrivena_kategorija_kategorija_kategorija_id",
                        column: x => x.kategorija_id,
                        principalTable: "kategorija",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_skrivena_kategorija_korisnik_korisnik_id",
                        column: x => x.korisnik_id,
                        principalTable: "korisnik",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_skrivena_kategorija_kategorija_id",
                table: "skrivena_kategorija",
                column: "kategorija_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "skrivena_kategorija");
        }
    }
}
