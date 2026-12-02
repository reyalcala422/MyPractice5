using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyPractice5.Migrations
{
    /// <inheritdoc />
    public partial class AddOwnerRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OwnerId",
                table: "Brand",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Owner",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Owner", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Brand_OwnerId",
                table: "Brand",
                column: "OwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Brand_Owner_OwnerId",
                table: "Brand",
                column: "OwnerId",
                principalTable: "Owner",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Brand_Owner_OwnerId",
                table: "Brand");

            migrationBuilder.DropTable(
                name: "Owner");

            migrationBuilder.DropIndex(
                name: "IX_Brand_OwnerId",
                table: "Brand");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "Brand");
        }
    }
}
