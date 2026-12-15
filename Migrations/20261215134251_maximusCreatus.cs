using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGLN_Tamagotchi.Migrations
{
    /// <inheritdoc />
    public partial class maximusCreatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Attack",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    name = table.Column<string>(type: "TEXT", nullable: false),
                    usage = table.Column<int>(type: "INTEGER", nullable: false),
                    elementType = table.Column<int>(type: "INTEGER", nullable: false),
                    damage = table.Column<float>(type: "REAL", nullable: false),
                    TamagotchiId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attack", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Attack_Tamagotchi_TamagotchiId",
                        column: x => x.TamagotchiId,
                        principalTable: "Tamagotchi",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Attack_TamagotchiId",
                table: "Attack",
                column: "TamagotchiId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Attack");
        }
    }
}
