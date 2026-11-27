using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class mig_2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ChosenTechnologies_SQLTechnology",
                table: "AspNetUsers",
                newName: "SQL");

            migrationBuilder.RenameColumn(
                name: "ChosenTechnologies_ProgramingTechnology",
                table: "AspNetUsers",
                newName: "ProgramingLanguage");

            migrationBuilder.RenameColumn(
                name: "ChosenTechnologies_ORMTechnology",
                table: "AspNetUsers",
                newName: "ORM");

            migrationBuilder.RenameColumn(
                name: "ChosenTechnologies_BackendTechonolgy",
                table: "AspNetUsers",
                newName: "Backend");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SQL",
                table: "AspNetUsers",
                newName: "ChosenTechnologies_SQLTechnology");

            migrationBuilder.RenameColumn(
                name: "ProgramingLanguage",
                table: "AspNetUsers",
                newName: "ChosenTechnologies_ProgramingTechnology");

            migrationBuilder.RenameColumn(
                name: "ORM",
                table: "AspNetUsers",
                newName: "ChosenTechnologies_ORMTechnology");

            migrationBuilder.RenameColumn(
                name: "Backend",
                table: "AspNetUsers",
                newName: "ChosenTechnologies_BackendTechonolgy");
        }
    }
}
