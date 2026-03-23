using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLiPhongTroTheoThang.Migrations
{
    /// <inheritdoc />
    public partial class ThemCotGhiChuHoaDon : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GhiChu",
                table: "HoaDon",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GhiChu",
                table: "HoaDon");
        }
    }
}
