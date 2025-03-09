using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TimetableHookApi.Migrations.LastReceive
{
    /// <inheritdoc />
    public partial class InitialCreateLastReceive : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LastReceiveState",
                columns: table => new
                {
                    FilterCacheKey = table.Column<string>(type: "text", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    LastReceive = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LastReceiveState", x => x.FilterCacheKey);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LastReceiveState");
        }
    }
}
