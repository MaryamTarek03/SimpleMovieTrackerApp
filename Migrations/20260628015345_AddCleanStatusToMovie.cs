using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FriendsMovieLists.Migrations
{
    /// <inheritdoc />
    public partial class AddCleanStatusToMovie : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CleanStatus",
                table: "Movies",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CleanStatus",
                table: "Movies");
        }
    }
}
