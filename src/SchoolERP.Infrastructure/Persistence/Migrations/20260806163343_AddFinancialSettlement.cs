using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolERP.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFinancialSettlement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FinancialSettlements",
                schema: "fee",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AcademicSessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SettlementRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SettlementVersion = table.Column<int>(type: "int", nullable: false),
                    GeneratedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedFrom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SourceSystem = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ExternalReference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinancialSettlements", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReceiptNumberSequences",
                schema: "fee",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AcademicSessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LastNumber = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceiptNumberSequences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FeeReceiptAllocations",
                schema: "fee",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FinancialSettlementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FeeDemandId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AllocatedAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeReceiptAllocations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeeReceiptAllocations_FinancialSettlements_FinancialSettlementId",
                        column: x => x.FinancialSettlementId,
                        principalSchema: "fee",
                        principalTable: "FinancialSettlements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FeeReceipts",
                schema: "fee",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReceiptNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ReceiptDate = table.Column<DateOnly>(type: "date", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeReceipts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeeReceipts_FinancialSettlements_Id",
                        column: x => x.Id,
                        principalSchema: "fee",
                        principalTable: "FinancialSettlements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FeeReceiptAllocations_FinancialSettlementId",
                schema: "fee",
                table: "FeeReceiptAllocations",
                column: "FinancialSettlementId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeReceipts_ReceiptNumber",
                schema: "fee",
                table: "FeeReceipts",
                column: "ReceiptNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FinancialSettlements_SettlementRequestId",
                schema: "fee",
                table: "FinancialSettlements",
                column: "SettlementRequestId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptNumberSequences_OrganizationId_AcademicSessionId",
                schema: "fee",
                table: "ReceiptNumberSequences",
                columns: new[] { "OrganizationId", "AcademicSessionId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FeeReceiptAllocations",
                schema: "fee");

            migrationBuilder.DropTable(
                name: "FeeReceipts",
                schema: "fee");

            migrationBuilder.DropTable(
                name: "ReceiptNumberSequences",
                schema: "fee");

            migrationBuilder.DropTable(
                name: "FinancialSettlements",
                schema: "fee");
        }
    }
}
