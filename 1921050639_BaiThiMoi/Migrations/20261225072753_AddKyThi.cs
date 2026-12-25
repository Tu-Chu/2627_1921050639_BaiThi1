using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _1921050639_BaiThiMoi.Migrations
{
    /// <inheritdoc />
    public partial class AddKyThi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KyThi",
                columns: table => new
                {
                    KyThiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenKyThi = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    LoaiChungChi = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    NgayThi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DiaDiem = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KyThi", x => x.KyThiId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_KyThi_NgayThi_LoaiChungChi",
                table: "KyThi",
                columns: new[] { "NgayThi", "LoaiChungChi" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KyThi");
        }
    }
}
