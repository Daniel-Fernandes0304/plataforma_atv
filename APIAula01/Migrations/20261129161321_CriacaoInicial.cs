using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace APIAula01.Migrations
{
    /// <inheritdoc />
    public partial class CriacaoInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Series",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Titulo = table.Column<string>(type: "TEXT", nullable: false),
                    Genero = table.Column<string>(type: "TEXT", nullable: false),
                    Plataforma = table.Column<string>(type: "TEXT", nullable: false),
                    AnoLancamento = table.Column<int>(type: "INTEGER", nullable: false),
                    Assistida = table.Column<bool>(type: "INTEGER", nullable: false),
                    Nota = table.Column<double>(type: "REAL", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Series", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Episodios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Titulo = table.Column<string>(type: "TEXT", nullable: false),
                    Temporada = table.Column<int>(type: "INTEGER", nullable: false),
                    Numero = table.Column<int>(type: "INTEGER", nullable: false),
                    DuracaoMinutos = table.Column<int>(type: "INTEGER", nullable: false),
                    SerieId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Episodios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Episodios_Series_SerieId",
                        column: x => x.SerieId,
                        principalTable: "Series",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Series",
                columns: new[] { "Id", "AnoLancamento", "Assistida", "Genero", "Nota", "Plataforma", "Titulo" },
                values: new object[,]
                {
                    { 1, 2016, true, "Ficção científica", 9.0, "Netflix", "Stranger Things" },
                    { 2, 2023, false, "Drama", null, "HBO Max", "The Last of Us" },
                    { 3, 2019, false, "Ação", null, "Prime Video", "The Boys" }
                });

            migrationBuilder.InsertData(
                table: "Episodios",
                columns: new[] { "Id", "DuracaoMinutos", "Numero", "SerieId", "Temporada", "Titulo" },
                values: new object[,]
                {
                    { 1, 49, 1, 1, 1, "Chapter One: The Vanishing of Will Byers" },
                    { 2, 56, 2, 1, 1, "Chapter Two: The Weirdo on Maple Street" },
                    { 3, 81, 1, 2, 1, "When You're Lost in the Darkness" },
                    { 4, 60, 1, 3, 1, "The Name of the Game" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Episodios_SerieId",
                table: "Episodios",
                column: "SerieId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Episodios");

            migrationBuilder.DropTable(
                name: "Series");
        }
    }
}
