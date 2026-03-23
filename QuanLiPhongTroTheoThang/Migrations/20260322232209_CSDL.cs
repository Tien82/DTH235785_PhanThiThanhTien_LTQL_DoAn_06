using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLiPhongTroTheoThang.Migrations
{
    /// <inheritdoc />
    public partial class CSDL : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "QuanLyTro");

            migrationBuilder.AddColumn<string>(
                name: "DiaChi",
                table: "QuanLyTro",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DiaChi",
                table: "QuanLyTro");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "QuanLyTro",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
