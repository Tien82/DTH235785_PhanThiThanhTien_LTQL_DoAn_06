using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLiPhongTroTheoThang.Migrations
{
    /// <inheritdoc />
    public partial class QLPTTT : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChiTietHoaDon_HoaDonThang_HoaDonThangID",
                table: "ChiTietHoaDon");

            migrationBuilder.DropTable(
                name: "HoaDonThang");

            migrationBuilder.DropIndex(
                name: "IX_ChiTietHoaDon_HoaDonThangID",
                table: "ChiTietHoaDon");

            migrationBuilder.RenameColumn(
                name: "DienThoai",
                table: "NguoiThue",
                newName: "SoDienThoai");

            migrationBuilder.RenameColumn(
                name: "SoLuong",
                table: "ChiTietHoaDon",
                newName: "SoLuongSuDung");

            migrationBuilder.RenameColumn(
                name: "HoaDonThangID",
                table: "ChiTietHoaDon",
                newName: "SoLuongMoi");

            migrationBuilder.AddColumn<decimal>(
                name: "GiaTri",
                table: "ThietBi",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "LoaiThietBi",
                table: "ThietBi",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "TaiKhoanID",
                table: "NguoiThue",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "DonGia",
                table: "LoaiPhong",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<double>(
                name: "DienTich",
                table: "LoaiPhong",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "SoNguoiToiDa",
                table: "LoaiPhong",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "MoTa",
                table: "KhuVuc",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<decimal>(
                name: "ThanhTien",
                table: "ChiTietHoaDon",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "DonGiaLucThue",
                table: "ChiTietHoaDon",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "SoLuongCu",
                table: "ChiTietHoaDon",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "DanhGia",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PhongID = table.Column<int>(type: "int", nullable: false),
                    NguoiThueID = table.Column<int>(type: "int", nullable: false),
                    DiemSao = table.Column<int>(type: "int", nullable: false),
                    NhanXet = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgayDanhGia = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CongKhai = table.Column<bool>(type: "bit", nullable: false)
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

            migrationBuilder.CreateTable(
                name: "HoaDon",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PhongID = table.Column<int>(type: "int", nullable: false),
                    NgayLap = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HanDong = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TongTien = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DaThanhToan = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HoaDon", x => x.ID);
                    table.ForeignKey(
                        name: "FK_HoaDon_Phong_PhongID",
                        column: x => x.PhongID,
                        principalTable: "Phong",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SuCo",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PhongID = table.Column<int>(type: "int", nullable: false),
                    NguoiThueID = table.Column<int>(type: "int", nullable: false),
                    TieuDe = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgayBao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChiPhiSuaChua = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SuCo", x => x.ID);
                    table.ForeignKey(
                        name: "FK_SuCo_NguoiThue_NguoiThueID",
                        column: x => x.NguoiThueID,
                        principalTable: "NguoiThue",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SuCo_Phong_PhongID",
                        column: x => x.PhongID,
                        principalTable: "Phong",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TaiKhoan",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDangNhap = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MatKhau = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VaiTro = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TrangThaiHoatDong = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaiKhoan", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "LichSuThanhToan",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoaDonID = table.Column<int>(type: "int", nullable: false),
                    NgayGiaoDich = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SoTien = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    HinhThuc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichSuThanhToan", x => x.ID);
                    table.ForeignKey(
                        name: "FK_LichSuThanhToan_HoaDon_HoaDonID",
                        column: x => x.HoaDonID,
                        principalTable: "HoaDon",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CauHinh",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaiKhoanID = table.Column<int>(type: "int", nullable: false),
                    MauChuDao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MauNen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MauChu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CoChu = table.Column<int>(type: "int", nullable: false),
                    NgonNgu = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CauHinh", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CauHinh_TaiKhoan_TaiKhoanID",
                        column: x => x.TaiKhoanID,
                        principalTable: "TaiKhoan",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QuanLyTro",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoVaTen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SoDienThoai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChucVu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TaiKhoanID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuanLyTro", x => x.ID);
                    table.ForeignKey(
                        name: "FK_QuanLyTro_TaiKhoan_TaiKhoanID",
                        column: x => x.TaiKhoanID,
                        principalTable: "TaiKhoan",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_NguoiThue_TaiKhoanID",
                table: "NguoiThue",
                column: "TaiKhoanID",
                unique: true,
                filter: "[TaiKhoanID] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietHoaDon_HoaDonID",
                table: "ChiTietHoaDon",
                column: "HoaDonID");

            migrationBuilder.CreateIndex(
                name: "IX_CauHinh_TaiKhoanID",
                table: "CauHinh",
                column: "TaiKhoanID");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGia_NguoiThueID",
                table: "DanhGia",
                column: "NguoiThueID");

            migrationBuilder.CreateIndex(
                name: "IX_DanhGia_PhongID",
                table: "DanhGia",
                column: "PhongID");

            migrationBuilder.CreateIndex(
                name: "IX_HoaDon_PhongID",
                table: "HoaDon",
                column: "PhongID");

            migrationBuilder.CreateIndex(
                name: "IX_LichSuThanhToan_HoaDonID",
                table: "LichSuThanhToan",
                column: "HoaDonID");

            migrationBuilder.CreateIndex(
                name: "IX_QuanLyTro_TaiKhoanID",
                table: "QuanLyTro",
                column: "TaiKhoanID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SuCo_NguoiThueID",
                table: "SuCo",
                column: "NguoiThueID");

            migrationBuilder.CreateIndex(
                name: "IX_SuCo_PhongID",
                table: "SuCo",
                column: "PhongID");

            migrationBuilder.AddForeignKey(
                name: "FK_ChiTietHoaDon_HoaDon_HoaDonID",
                table: "ChiTietHoaDon",
                column: "HoaDonID",
                principalTable: "HoaDon",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_NguoiThue_TaiKhoan_TaiKhoanID",
                table: "NguoiThue",
                column: "TaiKhoanID",
                principalTable: "TaiKhoan",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChiTietHoaDon_HoaDon_HoaDonID",
                table: "ChiTietHoaDon");

            migrationBuilder.DropForeignKey(
                name: "FK_NguoiThue_TaiKhoan_TaiKhoanID",
                table: "NguoiThue");

            migrationBuilder.DropTable(
                name: "CauHinh");

            migrationBuilder.DropTable(
                name: "DanhGia");

            migrationBuilder.DropTable(
                name: "LichSuThanhToan");

            migrationBuilder.DropTable(
                name: "QuanLyTro");

            migrationBuilder.DropTable(
                name: "SuCo");

            migrationBuilder.DropTable(
                name: "HoaDon");

            migrationBuilder.DropTable(
                name: "TaiKhoan");

            migrationBuilder.DropIndex(
                name: "IX_NguoiThue_TaiKhoanID",
                table: "NguoiThue");

            migrationBuilder.DropIndex(
                name: "IX_ChiTietHoaDon_HoaDonID",
                table: "ChiTietHoaDon");

            migrationBuilder.DropColumn(
                name: "GiaTri",
                table: "ThietBi");

            migrationBuilder.DropColumn(
                name: "LoaiThietBi",
                table: "ThietBi");

            migrationBuilder.DropColumn(
                name: "TaiKhoanID",
                table: "NguoiThue");

            migrationBuilder.DropColumn(
                name: "DienTich",
                table: "LoaiPhong");

            migrationBuilder.DropColumn(
                name: "SoNguoiToiDa",
                table: "LoaiPhong");

            migrationBuilder.DropColumn(
                name: "MoTa",
                table: "KhuVuc");

            migrationBuilder.DropColumn(
                name: "SoLuongCu",
                table: "ChiTietHoaDon");

            migrationBuilder.RenameColumn(
                name: "SoDienThoai",
                table: "NguoiThue",
                newName: "DienThoai");

            migrationBuilder.RenameColumn(
                name: "SoLuongSuDung",
                table: "ChiTietHoaDon",
                newName: "SoLuong");

            migrationBuilder.RenameColumn(
                name: "SoLuongMoi",
                table: "ChiTietHoaDon",
                newName: "HoaDonThangID");

            migrationBuilder.AlterColumn<int>(
                name: "DonGia",
                table: "LoaiPhong",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<int>(
                name: "ThanhTien",
                table: "ChiTietHoaDon",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<int>(
                name: "DonGiaLucThue",
                table: "ChiTietHoaDon",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.CreateTable(
                name: "HoaDonThang",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PhongID = table.Column<int>(type: "int", nullable: false),
                    ChiSoDienMoi = table.Column<int>(type: "int", nullable: false),
                    ChiSoNuocMoi = table.Column<int>(type: "int", nullable: false),
                    DaThanhToan = table.Column<bool>(type: "bit", nullable: false),
                    NgayLap = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ThanhTien = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HoaDonThang", x => x.ID);
                    table.ForeignKey(
                        name: "FK_HoaDonThang_Phong_PhongID",
                        column: x => x.PhongID,
                        principalTable: "Phong",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietHoaDon_HoaDonThangID",
                table: "ChiTietHoaDon",
                column: "HoaDonThangID");

            migrationBuilder.CreateIndex(
                name: "IX_HoaDonThang_PhongID",
                table: "HoaDonThang",
                column: "PhongID");

            migrationBuilder.AddForeignKey(
                name: "FK_ChiTietHoaDon_HoaDonThang_HoaDonThangID",
                table: "ChiTietHoaDon",
                column: "HoaDonThangID",
                principalTable: "HoaDonThang",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
