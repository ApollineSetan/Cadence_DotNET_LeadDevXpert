using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MusicoSaaS.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTypeImprovisationEtTonalite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Tonalite",
                table: "Pieces",
                type: "TEXT",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Tonalite",
                table: "Pieces");
        }
    }
}
