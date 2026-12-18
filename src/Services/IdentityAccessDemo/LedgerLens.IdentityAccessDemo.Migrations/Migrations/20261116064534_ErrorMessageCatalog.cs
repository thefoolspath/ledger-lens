using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
#pragma warning disable IDE0161 // EF Core generates block-scoped migration namespaces.

namespace LedgerLens.IdentityAccessDemo.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class ErrorMessageCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "error_message_revisions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    culture = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    title = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    detail = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    version = table.Column<long>(type: "bigint", nullable: false),
                    editor = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_error_message_revisions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "error_messages",
                columns: table => new
                {
                    code = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    culture = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    title = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    detail = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    version = table.Column<long>(type: "bigint", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_error_messages", x => new { x.code, x.culture });
                });

            migrationBuilder.CreateIndex(
                name: "IX_error_message_revisions_code_culture_version",
                table: "error_message_revisions",
                columns: new[] { "code", "culture", "version" },
                unique: true);

            var seededAt = new DateTimeOffset(2026, 11, 16, 0, 0, 0, TimeSpan.Zero);
            migrationBuilder.InsertData(
                table: "error_messages",
                columns: new[] { "code", "culture", "title", "detail", "version", "updated_at" },
                values: new object[,]
                {
                    { "identity_demo.Error.invalid_request", "en-US", "Invalid request", "The request is invalid.", 1L, seededAt },
                    { "identity_demo.Error.invalid_request", "th-TH", "คำขอไม่ถูกต้อง", "ข้อมูลในคำขอไม่ถูกต้อง", 1L, seededAt },
                    { "identity_demo.Error.unexpected", "en-US", "Unexpected failure", "The request could not be completed.", 1L, seededAt },
                    { "identity_demo.Error.unexpected", "th-TH", "เกิดข้อผิดพลาด", "ไม่สามารถดำเนินการคำขอได้", 1L, seededAt },
                    { "identity_demo.Error.network", "en-US", "Network unavailable", "The request could not reach the server.", 1L, seededAt },
                    { "identity_demo.Error.network", "th-TH", "เครือข่ายไม่พร้อม", "ไม่สามารถติดต่อเซิร์ฟเวอร์ได้", 1L, seededAt },
                    { "identity_demo.users.Error.email_already_exists", "en-US", "Email already exists", "A demo user with this email already exists.", 1L, seededAt },
                    { "identity_demo.users.Error.email_already_exists", "th-TH", "อีเมลนี้มีอยู่แล้ว", "มีผู้ใช้ตัวอย่างที่ใช้อีเมลนี้อยู่แล้ว", 1L, seededAt },
                    { "identity_demo.users.Error.request_id_conflict", "en-US", "Request ID conflict", "This request ID was used with different user details.", 1L, seededAt },
                    { "identity_demo.users.Error.request_id_conflict", "th-TH", "รหัสคำขอขัดแย้ง", "รหัสคำขอนี้เคยใช้กับข้อมูลผู้ใช้อื่น", 1L, seededAt },
                    { "identity_demo.users.Error.not_found", "en-US", "User not found", "The demo user was not found.", 1L, seededAt },
                    { "identity_demo.users.Error.not_found", "th-TH", "ไม่พบผู้ใช้", "ไม่พบผู้ใช้ตัวอย่าง", 1L, seededAt },
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "error_message_revisions");

            migrationBuilder.DropTable(
                name: "error_messages");
        }
    }
}
