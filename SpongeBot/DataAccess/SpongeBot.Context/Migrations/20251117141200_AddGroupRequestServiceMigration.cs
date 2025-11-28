using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NgSoftware.SpongeBot.Context.Migrations
{
    /// <inheritdoc />
    public partial class AddGroupRequestServiceMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LearnersCount",
                table: "AddGroupRequests",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_AddGroupRequest_Name",
                table: "AddGroupRequests",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AddGroupRequest_Name",
                table: "AddGroupRequests");

            migrationBuilder.DropColumn(
                name: "LearnersCount",
                table: "AddGroupRequests");
        }
    }
}
