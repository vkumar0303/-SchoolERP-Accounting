using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolERP.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ReversalRefund : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsReversal",
                schema: "fee",
                table: "FinancialSettlements",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "OriginalSettlementId",
                schema: "fee",
                table: "FinancialSettlements",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReversalReasonCode",
                schema: "fee",
                table: "FinancialSettlements",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReversalReasonDescription",
                schema: "fee",
                table: "FinancialSettlements",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsReversal",
                schema: "fee",
                table: "FinancialSettlements");

            migrationBuilder.DropColumn(
                name: "OriginalSettlementId",
                schema: "fee",
                table: "FinancialSettlements");

            migrationBuilder.DropColumn(
                name: "ReversalReasonCode",
                schema: "fee",
                table: "FinancialSettlements");

            migrationBuilder.DropColumn(
                name: "ReversalReasonDescription",
                schema: "fee",
                table: "FinancialSettlements");
        }
    }
}
