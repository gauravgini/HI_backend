using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HiService.Infrastructure.Persistence.Migrations;

[DbContext(typeof(HiServiceDbContext))]
[Migration("20260516000000_InitialCreate")]
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(name: "hi");

        migrationBuilder.CreateTable(
            name: "audit_logs",
            schema: "hi",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                UserId = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                OrganisationId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                RequestType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Timestamp = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Success = table.Column<bool>(type: "boolean", nullable: false),
                CorrelationId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                SourceIp = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_audit_logs", x => x.Id));

        migrationBuilder.CreateTable(
            name: "certificates",
            schema: "hi",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Thumbprint = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                ExpiresAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Purpose = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_certificates", x => x.Id));

        migrationBuilder.CreateTable(
            name: "identifier_requests",
            schema: "hi",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                IdentifierType = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                RequestPayload = table.Column<string>(type: "jsonb", nullable: false),
                OrganisationId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                UserId = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                CorrelationId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                SourceIp = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_identifier_requests", x => x.Id));

        migrationBuilder.CreateTable(
            name: "organisations",
            schema: "hi",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Hpio = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_organisations", x => x.Id));

        migrationBuilder.CreateTable(
            name: "users",
            schema: "hi",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                SubjectId = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                DisplayName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                OrganisationId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Role = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_users", x => x.Id));

        migrationBuilder.CreateTable(
            name: "identifier_responses",
            schema: "hi",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                IdentifierRequestId = table.Column<Guid>(type: "uuid", nullable: false),
                Success = table.Column<bool>(type: "boolean", nullable: false),
                Identifier = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                ResponsePayload = table.Column<string>(type: "xml", nullable: false),
                FaultCode = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                FaultReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_identifier_responses", x => x.Id);
                table.ForeignKey(
                    name: "FK_identifier_responses_identifier_requests_IdentifierRequestId",
                    column: x => x.IdentifierRequestId,
                    principalSchema: "hi",
                    principalTable: "identifier_requests",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(name: "IX_audit_logs_CorrelationId", schema: "hi", table: "audit_logs", column: "CorrelationId");
        migrationBuilder.CreateIndex(name: "IX_certificates_Thumbprint", schema: "hi", table: "certificates", column: "Thumbprint", unique: true);
        migrationBuilder.CreateIndex(name: "IX_identifier_responses_IdentifierRequestId", schema: "hi", table: "identifier_responses", column: "IdentifierRequestId", unique: true);
        migrationBuilder.CreateIndex(name: "IX_organisations_Hpio", schema: "hi", table: "organisations", column: "Hpio", unique: true);
        migrationBuilder.CreateIndex(name: "IX_users_SubjectId", schema: "hi", table: "users", column: "SubjectId", unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "audit_logs", schema: "hi");
        migrationBuilder.DropTable(name: "certificates", schema: "hi");
        migrationBuilder.DropTable(name: "identifier_responses", schema: "hi");
        migrationBuilder.DropTable(name: "organisations", schema: "hi");
        migrationBuilder.DropTable(name: "users", schema: "hi");
        migrationBuilder.DropTable(name: "identifier_requests", schema: "hi");
    }
}
