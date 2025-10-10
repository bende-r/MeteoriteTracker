using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MeteoriteTracker.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialModelWithIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS pg_trgm;");

            migrationBuilder.CreateTable(
                name: "Meteorites",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    NameType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    RecClass = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Mass = table.Column<decimal>(type: "numeric(18,4)", nullable: true),
                    Fall = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Year = table.Column<int>(type: "integer", nullable: true),
                    Reclat = table.Column<decimal>(type: "numeric(10,6)", nullable: true),
                    Reclong = table.Column<decimal>(type: "numeric(10,6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Meteorites", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Meteorites_Mass",
                table: "Meteorites",
                column: "Mass");

            migrationBuilder.CreateIndex(
                name: "IX_Meteorites_Name",
                table: "Meteorites",
                column: "Name")
                .Annotation("Npgsql:IndexMethod", "gin")
                .Annotation("Npgsql:IndexOperators", new[] { "gin_trgm_ops" });

            migrationBuilder.CreateIndex(
                name: "IX_Meteorites_RecClass",
                table: "Meteorites",
                column: "RecClass");

            migrationBuilder.CreateIndex(
                name: "IX_Meteorites_RecClass_Year",
                table: "Meteorites",
                columns: new[] { "RecClass", "Year" });

            migrationBuilder.CreateIndex(
                name: "IX_Meteorites_Year",
                table: "Meteorites",
                column: "Year");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Meteorites");
        }
    }
}