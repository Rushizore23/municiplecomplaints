using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MuncipalComplaints.Migrations
{
    /// <inheritdoc />
    public partial class UpdateModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ComplaintType",
                table: "Complaints",
                newName: "UserName");

            migrationBuilder.RenameColumn(
                name: "ComplaintName",
                table: "Complaints",
                newName: "Address");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Complaints",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<DateTime>(
                name: "Date",
                table: "Complaints",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Date",
                table: "Complaints");

            migrationBuilder.RenameColumn(
                name: "UserName",
                table: "Complaints",
                newName: "ComplaintType");

            migrationBuilder.RenameColumn(
                name: "Address",
                table: "Complaints",
                newName: "ComplaintName");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Complaints",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);
        }
    }
}
