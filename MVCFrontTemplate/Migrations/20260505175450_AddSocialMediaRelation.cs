using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MVCFrontTemplate.Migrations
{
    /// <inheritdoc />
    public partial class AddSocialMediaRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ImageUrl",
                table: "TeamMembers",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "TeamMembers",
                newName: "Image");

            migrationBuilder.CreateTable(
                name: "SocialMedias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Icon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TeamMemberId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SocialMedias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SocialMedias_TeamMembers_TeamMemberId",
                        column: x => x.TeamMemberId,
                        principalTable: "TeamMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SocialMedias_TeamMemberId",
                table: "SocialMedias",
                column: "TeamMemberId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SocialMedias");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "TeamMembers",
                newName: "ImageUrl");

            migrationBuilder.RenameColumn(
                name: "Image",
                table: "TeamMembers",
                newName: "FullName");
        }
    }
}
