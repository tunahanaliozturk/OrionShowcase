using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Moongazing.OrionShowcase.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SyncOrionFamilyReleaseSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EntryHash",
                table: "OrionAudit_Log",
                type: "character(64)",
                fixedLength: true,
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HashKeyId",
                table: "OrionAudit_Log",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreviousHash",
                table: "OrionAudit_Log",
                type: "character(64)",
                fixedLength: true,
                maxLength: 64,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "OrionAudit_Chain_Anchor",
                columns: table => new
                {
                    EntityType = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    EntityId = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    TenantId = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    LatestEntryHash = table.Column<string>(type: "character(64)", fixedLength: true, maxLength: 64, nullable: false),
                    RowCount = table.Column<long>(type: "bigint", nullable: false),
                    KeyId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrionAudit_Chain_Anchor", x => new { x.EntityType, x.EntityId, x.TenantId });
                });

            migrationBuilder.CreateTable(
                name: "OrionPatch_DeadLetter",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MessageType = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    Payload = table.Column<string>(type: "text", nullable: false),
                    HeadersJson = table.Column<string>(type: "text", nullable: true),
                    CorrelationId = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    OccurredAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EnqueuedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AttemptCount = table.Column<int>(type: "integer", nullable: false),
                    FinalError = table.Column<string>(type: "text", nullable: false),
                    DeadLetteredAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrionPatch_DeadLetter", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrionPatch_OutboxArchive",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MessageType = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    Payload = table.Column<string>(type: "text", nullable: false),
                    HeadersJson = table.Column<string>(type: "text", nullable: true),
                    CorrelationId = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    OccurredAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EnqueuedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AttemptCount = table.Column<int>(type: "integer", nullable: false),
                    LastError = table.Column<string>(type: "text", nullable: true),
                    ProcessedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrionPatch_OutboxArchive", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrionPatch_DeadLetter_DeadLetteredAt",
                table: "OrionPatch_DeadLetter",
                column: "DeadLetteredAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_OrionPatch_OutboxArchive_ProcessedAt",
                table: "OrionPatch_OutboxArchive",
                column: "ProcessedAtUtc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrionAudit_Chain_Anchor");

            migrationBuilder.DropTable(
                name: "OrionPatch_DeadLetter");

            migrationBuilder.DropTable(
                name: "OrionPatch_OutboxArchive");

            migrationBuilder.DropColumn(
                name: "EntryHash",
                table: "OrionAudit_Log");

            migrationBuilder.DropColumn(
                name: "HashKeyId",
                table: "OrionAudit_Log");

            migrationBuilder.DropColumn(
                name: "PreviousHash",
                table: "OrionAudit_Log");
        }
    }
}
