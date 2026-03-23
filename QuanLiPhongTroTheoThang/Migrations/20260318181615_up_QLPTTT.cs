using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLiPhongTroTheoThang.Migrations
{
    /// <inheritdoc />
    public partial class up_QLPTTT : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ThangNam",
                table: "HoaDon");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ThangNam",
                table: "HoaDon",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
