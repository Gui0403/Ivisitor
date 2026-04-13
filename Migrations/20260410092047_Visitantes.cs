using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IVisitor.Migrations
{
    /// <inheritdoc />
    public partial class Visitantes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Visitante",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    VisitEntry = table.Column<DateTime>(type: "TEXT", nullable: false),
                    posto = table.Column<string>(type: "TEXT", nullable: false),
                    Nome = table.Column<string>(type: "TEXT", nullable: false),
                    om = table.Column<string>(type: "TEXT", nullable: false),
                    Idt = table.Column<int>(type: "INTEGER", nullable: false),
                    visitado = table.Column<string>(type: "TEXT", nullable: false),
                    VisitExit = table.Column<DateTime>(type: "TEXT", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Visitante", x => x.Id);
                }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Visitante");
        }
    }
}
