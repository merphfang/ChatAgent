using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecommerce.CustomerService.Agent.Data.Migrations;

[DbContext(typeof(EcommerceAgentDbContext))]
[Migration("20260712180000_InitialCreate")]
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ConversationMessages",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                TenantId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                ConversationId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Role = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                Content = table.Column<string>(type: "nvarchar(max)", maxLength: 8000, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConversationMessages", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ConversationMessages_TenantId_ConversationId_CreatedAt",
            table: "ConversationMessages",
            columns: ["TenantId", "ConversationId", "CreatedAt"]);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ConversationMessages");
    }
}
