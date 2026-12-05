using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolManagementSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class plot : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_tb_gs_Users_StudentId",
                table: "tb_gs_Users",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_tb_gs_Users_tb_sl_StudentInfo_StudentId",
                table: "tb_gs_Users",
                column: "StudentId",
                principalTable: "tb_sl_StudentInfo",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tb_gs_Users_tb_sl_StudentInfo_StudentId",
                table: "tb_gs_Users");

            migrationBuilder.DropIndex(
                name: "IX_tb_gs_Users_StudentId",
                table: "tb_gs_Users");
        }
    }
}
