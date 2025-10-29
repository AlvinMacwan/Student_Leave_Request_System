using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentLeaveRequest.Migrations
{
    /// <inheritdoc />
    public partial class UpdateLeaveRequestTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LeaveRequests_Students_StudentId",
                table: "LeaveRequests");

            migrationBuilder.DropIndex(
                name: "IX_LeaveRequests_StudentId",
                table: "LeaveRequests");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "LeaveRequests");

            migrationBuilder.RenameColumn(
                name: "StartDate",
                table: "LeaveRequests",
                newName: "ToDate");

            migrationBuilder.RenameColumn(
                name: "RequestDate",
                table: "LeaveRequests",
                newName: "FromDate");

            migrationBuilder.RenameColumn(
                name: "LeaveRequestId",
                table: "LeaveRequests",
                newName: "Id");

            migrationBuilder.AddColumn<string>(
                name: "StudentName",
                table: "LeaveRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StudentName",
                table: "LeaveRequests");

            migrationBuilder.RenameColumn(
                name: "ToDate",
                table: "LeaveRequests",
                newName: "StartDate");

            migrationBuilder.RenameColumn(
                name: "FromDate",
                table: "LeaveRequests",
                newName: "RequestDate");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "LeaveRequests",
                newName: "LeaveRequestId");

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "LeaveRequests",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_StudentId",
                table: "LeaveRequests",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveRequests_Students_StudentId",
                table: "LeaveRequests",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "StudentId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
