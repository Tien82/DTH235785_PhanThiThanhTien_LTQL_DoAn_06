using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLiPhongTroTheoThang.Migrations
{
    /// <inheritdoc />
    public partial class PhongTroTheoThang : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GioiTinh",
                table: "NguoiThue",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GioiTinh",
                table: "NguoiThue");
        }
    }
}
