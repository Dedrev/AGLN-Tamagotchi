using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGLN_Tamagotchi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Players",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    LastUpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    currentActive = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Players", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Item",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PlayerId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Item", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Item_Players_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "Players",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Tamagotchi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    hunger = table.Column<float>(type: "REAL", nullable: false),
                    health = table.Column<float>(type: "REAL", nullable: false),
                    drunkness = table.Column<float>(type: "REAL", nullable: false),
                    sleepyness = table.Column<float>(type: "REAL", nullable: false),
                    level = table.Column<uint>(type: "INTEGER", nullable: false),
                    luck = table.Column<float>(type: "REAL", nullable: false),
                    strength = table.Column<float>(type: "REAL", nullable: false),
                    speed = table.Column<float>(type: "REAL", nullable: false),
                    defense = table.Column<float>(type: "REAL", nullable: false),
                    elementalDefense = table.Column<float>(type: "REAL", nullable: false),
                    happiness = table.Column<float>(type: "REAL", nullable: false),
                    sadness = table.Column<float>(type: "REAL", nullable: false),
                    pridefull = table.Column<float>(type: "REAL", nullable: false),
                    slothfull = table.Column<float>(type: "REAL", nullable: false),
                    passiveEffects = table.Column<int>(type: "INTEGER", nullable: false),
                    elementType = table.Column<int>(type: "INTEGER", nullable: false),
                    PlayerId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tamagotchi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tamagotchi_Players_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "Players",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Item_PlayerId",
                table: "Item",
                column: "PlayerId");

            migrationBuilder.CreateIndex(
                name: "IX_Tamagotchi_PlayerId",
                table: "Tamagotchi",
                column: "PlayerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Item");

            migrationBuilder.DropTable(
                name: "Tamagotchi");

            migrationBuilder.DropTable(
                name: "Players");
        }
    }
}
