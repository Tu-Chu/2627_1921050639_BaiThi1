using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _1921050639_BaiThiMoi.Migrations
{
    /// <inheritdoc />
    public partial class AddKetQuaThi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KetQuaThi",
                columns: table => new
                {
                    KetQuaThiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SinhVienId = table.Column<int>(type: "int", nullable: false),
                    KyThiId = table.Column<int>(type: "int", nullable: false),
                    Diem = table.Column<decimal>(type: "decimal(7,2)", precision: 7, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KetQuaThi", x => x.KetQuaThiId);
                    table.ForeignKey(
                        name: "FK_KetQuaThi_KyThi_KyThiId",
                        column: x => x.KyThiId,
                        principalTable: "KyThi",
                        principalColumn: "KyThiId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_KetQuaThi_SinhVien_SinhVienId",
                        column: x => x.SinhVienId,
                        principalTable: "SinhVien",
                        principalColumn: "SinhVienId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_KetQuaThi_KyThiId",
                table: "KetQuaThi",
                column: "KyThiId");

            migrationBuilder.CreateIndex(
                name: "IX_KetQuaThi_SinhVienId_KyThiId",
                table: "KetQuaThi",
                columns: new[] { "SinhVienId", "KyThiId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KetQuaThi");
        }
    }
}
