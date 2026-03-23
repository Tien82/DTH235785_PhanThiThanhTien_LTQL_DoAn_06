using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLiPhongTroTheoThang.Migrations
{
    /// <inheritdoc />
    public partial class QLPT_theothang : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DanhGia");

            migrationBuilder.RenameColumn(
                name: "TrangThai",
                table: "HoaDon",
                newName: "TrangThaiThanhToan");

            migrationBuilder.RenameColumn(
                name: "TongTien",
                table: "HoaDon",
                newName: "TongTienDichVu");

            migrationBuilder.RenameColumn(
                name: "DaThanhToan",
                table: "HoaDon",
                newName: "TongThanhTien");

            migrationBuilder.AddColumn<string>(
                name: "NgheNghiep",
                table: "NguoiThue",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "SoDienCu",
                table: "HoaDon",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoDienMoi",
                table: "HoaDon",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoNuocCu",
                table: "HoaDon",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SoNuocMoi",
                table: "HoaDon",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ThangNam",
                table: "HoaDon",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "TienPhong",
                table: "HoaDon",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "DonGia",
                table: "DichVu",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<bool>(
                name: "BatBuoc",
                table: "DichVu",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "HopDong_DichVu",
                columns: table => new
                {
                    HopDongID = table.Column<int>(type: "int", nullable: false),
                    DichVuID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HopDong_DichVu", x => new { x.HopDongID, x.DichVuID });
                    table.ForeignKey(
                        name: "FK_HopDong_DichVu_DichVu_DichVuID",
                        column: x => x.DichVuID,
                        principalTable: "DichVu",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HopDong_DichVu_HopDong_HopDongID",
                        column: x => x.HopDongID,
                        principalTable: "HopDong",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HopDong_DichVu_DichVuID",
                table: "HopDong_DichVu",
                column: "DichVuID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HopDong_DichVu");

            migrationBuilder.DropColumn(
                name: "NgheNghiep",
                table: "NguoiThue");

            migrationBuilder.DropColumn(
                name: "SoDienCu",
                table: "HoaDon");

            migrationBuilder.DropColumn(
                name: "SoDienMoi",
                table: "HoaDon");

            migrationBuilder.DropColumn(
                name: "SoNuocCu",
                table: "HoaDon");

            migrationBuilder.DropColumn(
                name: "SoNuocMoi",
                table: "HoaDon");

            migrationBuilder.DropColumn(
                name: "ThangNam",
                table: "HoaDon");

            migrationBuilder.DropColumn(
                name: "TienPhong",
                table: "HoaDon");

            migrationBuilder.DropColumn(
                name: "BatBuoc",
                table: "DichVu");

            migrationBuilder.RenameColumn(
                name: "TrangThaiThanhToan",
                table: "HoaDon",
                newName: "TrangThai");

            migrationBuilder.RenameColumn(
                name: "TongTienDichVu",
                table: "HoaDon",
                newName: "TongTien");

            migrationBuilder.RenameColumn(
                name: "TongThanhTien",
                table: "HoaDon",
                newName: "DaThanhToan");

            migrationBuilder.AlterColumn<int>(
                name: "DonGia",
                table: "DichVu",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.CreateTable(
                name: "DanhGia",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NguoiThueID = table.Column<int>(type: "int", nullable: false),
                    PhongID = table.Column<int>(type: "int", nullable: false),
                    CongKhai = table.Column<bool>(type: "bit", nullable: false),
                    DiemSao = table.Column<int>(type: "int", nullable: false),
                    NgayDanhGia = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NhanXet = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhGia", x => x.ID);
                    table.ForeignKey(
                        name: "FK_DanhGia_NguoiThue_NguoiThueID",
                        column: x => x.NguoiThueID,
                        principalTable: "NguoiThue",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DanhGia_Phong_PhongID",
                        column: x => x.PhongID,
                        principalTable: "Phong",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DanhGia_NguoiThueID",
                table: "DanhGia",
                column: "NguoiThueID");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGia_PhongID",
                table: "DanhGia",
                column: "PhongID");
        }
    }
}
