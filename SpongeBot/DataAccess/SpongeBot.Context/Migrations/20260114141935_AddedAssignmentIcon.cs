using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NgSoftware.SpongeBot.Context.Migrations
{
    /// <inheritdoc />
    public partial class AddedAssignmentIcon : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Icon",
                table: "Assignments",
                type: "character varying(1)",
                maxLength: 1,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Icon",
                table: "Assignments");
        }
    }
}
