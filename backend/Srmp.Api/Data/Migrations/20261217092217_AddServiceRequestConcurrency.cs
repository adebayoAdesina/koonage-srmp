using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Srmp.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddServiceRequestConcurrency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "ServiceRequests",
                type: "xid",
                rowVersion: true,
                nullable: false,
                defaultValue: 0u);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "xmin",
                table: "ServiceRequests");
        }
    }
}
