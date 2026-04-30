using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NgSoftware.SpongeBot.Context.Migrations
{
    /// <inheritdoc />
    public partial class AddVerificationFieldsToAssignmentResult : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "VerificationEndTime",
                table: "AssignmentResults",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "VerificationStartTime",
                table: "AssignmentResults",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VerificationState",
                table: "AssignmentResults",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VerificationEndTime",
                table: "AssignmentResults");

            migrationBuilder.DropColumn(
                name: "VerificationStartTime",
                table: "AssignmentResults");

            migrationBuilder.DropColumn(
                name: "VerificationState",
                table: "AssignmentResults");
        }
    }
}
