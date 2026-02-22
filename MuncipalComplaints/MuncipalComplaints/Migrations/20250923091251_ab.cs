using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MuncipalComplaints.Migrations
{
    /// <inheritdoc />
    public partial class ab : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Complaints_Users_UserId",
                table: "Complaints");

            migrationBuilder.DropIndex(
                name: "IX_Complaints_UserId",
                table: "Complaints");

            migrationBuilder.RenameColumn(
                name: "Date",
                table: "Complaints",
                newName: "CreatedOn");

            migrationBuilder.RenameColumn(
                name: "ComplaintType",
                table: "Complaints",
                newName: "Title");

            migrationBuilder.AddColumn<string>(
                name: "AdminRemarks",
                table: "Complaints",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Complaints",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdminRemarks",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "Category",
                table: "Complaints");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "Complaints",
                newName: "ComplaintType");

            migrationBuilder.RenameColumn(
                name: "CreatedOn",
                table: "Complaints",
                newName: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_Complaints_UserId",
                table: "Complaints",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Complaints_Users_UserId",
                table: "Complaints",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
