using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGLN_Tamagotchi.Migrations
{
    /// <inheritdoc />
    public partial class cletusMaximusCeDe : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "asciiArt",
                table: "Tamagotchi",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "asciiArt",
                table: "Tamagotchi");
        }
    }
}
