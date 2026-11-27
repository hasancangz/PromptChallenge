using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class NullableChosenTech : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "SQL",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true,
                defaultValue: "MsSQL",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldDefaultValue: "MsSQL");

            migrationBuilder.AlterColumn<string>(
                name: "ProgramingLanguage",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true,
                defaultValue: "CSharp",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldDefaultValue: "CSharp");

            migrationBuilder.AlterColumn<string>(
                name: "ORM",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true,
                defaultValue: "EF",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldDefaultValue: "EF");

            migrationBuilder.AlterColumn<string>(
                name: "Backend",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true,
                defaultValue: "AspNetCore",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldDefaultValue: "AspNetCore");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "SQL",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "MsSQL",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldDefaultValue: "MsSQL");

            migrationBuilder.AlterColumn<string>(
                name: "ProgramingLanguage",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "CSharp",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldDefaultValue: "CSharp");

            migrationBuilder.AlterColumn<string>(
                name: "ORM",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "EF",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldDefaultValue: "EF");

            migrationBuilder.AlterColumn<string>(
                name: "Backend",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "AspNetCore",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true,
                oldDefaultValue: "AspNetCore");
        }
    }
}
