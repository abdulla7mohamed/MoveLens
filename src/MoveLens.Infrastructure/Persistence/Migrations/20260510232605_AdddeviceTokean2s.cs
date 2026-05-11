using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MoveLens.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AdddeviceTokean2s : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                   name: "DeviceTokens",
                    table: "Users",
                    type: "nvarchar(max)",
                    nullable: false,
                    defaultValue: "[]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeviceTokens",
                table: "Users");
        }
    }
}
