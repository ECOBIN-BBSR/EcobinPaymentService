
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcobinPaymentService.Repository.Persistence.Migrations
{
    public partial class UpdatePaymentSchemaWithBidId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DO $$
                BEGIN
                    IF EXISTS (SELECT 1 FROM ""payments"") THEN
                        RAISE EXCEPTION
                            'Existing payments require valid Bid IDs before migration.';
                    END IF;
                END $$;
            ");

            migrationBuilder.DropIndex(
                name: "IX_payments_UserId",
                table: "payments");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "payments");

            migrationBuilder.AddColumn<Guid>(
                name: "BidId",
                table: "payments",
                type: "uuid",
                nullable: false);

            migrationBuilder.CreateIndex(
                name: "IX_payments_BidId",
                table: "payments",
                column: "BidId",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_payments_BidId",
                table: "payments");

            migrationBuilder.DropColumn(
                name: "BidId",
                table: "payments");

            migrationBuilder.AddColumn<long>(
                name: "UserId",
                table: "payments",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_payments_UserId",
                table: "payments",
                column: "UserId");
        }
    }
}
