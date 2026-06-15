using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TempleCrowdManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddPlaces : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Places",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    State = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Places", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Places_Name_State_Country",
                table: "Places",
                columns: new[] { "Name", "State", "Country" });

            migrationBuilder.AddColumn<int>(
                name: "PlaceId",
                table: "Temples",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Temples_PlaceId",
                table: "Temples",
                column: "PlaceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Temples_Places_PlaceId",
                table: "Temples",
                column: "PlaceId",
                principalTable: "Places",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Temples_Places_PlaceId",
                table: "Temples");

            migrationBuilder.DropTable(
                name: "Places");

            migrationBuilder.DropIndex(
                name: "IX_Temples_PlaceId",
                table: "Temples");

            migrationBuilder.DropColumn(
                name: "PlaceId",
                table: "Temples");
        }
    }
}
