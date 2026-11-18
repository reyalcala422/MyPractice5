using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyPractice5.Migrations
{
    /// <inheritdoc />
    public partial class UpdateUserBrand : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserBrand_Brand_BrandId",
                table: "UserBrand");

            migrationBuilder.DropForeignKey(
                name: "FK_UserBrand_Users_UserId",
                table: "UserBrand");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserBrand",
                table: "UserBrand");

            migrationBuilder.RenameTable(
                name: "UserBrand",
                newName: "UserBrands");

            migrationBuilder.RenameIndex(
                name: "IX_UserBrand_BrandId",
                table: "UserBrands",
                newName: "IX_UserBrands_BrandId");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "UserBrands",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserBrands",
                table: "UserBrands",
                columns: new[] { "UserId", "BrandId" });

            migrationBuilder.AddForeignKey(
                name: "FK_UserBrands_Brand_BrandId",
                table: "UserBrands",
                column: "BrandId",
                principalTable: "Brand",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserBrands_Users_UserId",
                table: "UserBrands",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserBrands_Brand_BrandId",
                table: "UserBrands");

            migrationBuilder.DropForeignKey(
                name: "FK_UserBrands_Users_UserId",
                table: "UserBrands");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserBrands",
                table: "UserBrands");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "UserBrands");

            migrationBuilder.RenameTable(
                name: "UserBrands",
                newName: "UserBrand");

            migrationBuilder.RenameIndex(
                name: "IX_UserBrands_BrandId",
                table: "UserBrand",
                newName: "IX_UserBrand_BrandId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserBrand",
                table: "UserBrand",
                columns: new[] { "UserId", "BrandId" });

            migrationBuilder.AddForeignKey(
                name: "FK_UserBrand_Brand_BrandId",
                table: "UserBrand",
                column: "BrandId",
                principalTable: "Brand",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserBrand_Users_UserId",
                table: "UserBrand",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
