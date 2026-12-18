using Microsoft.EntityFrameworkCore.Migrations;
namespace LedgerLens.ErrorCatalog.Migrations.Migrations;
internal static class SeedMessages
{
    internal static void Insert(MigrationBuilder migrationBuilder)
    {
        var seededAt = new DateTimeOffset(2026, 11, 16, 0, 0, 0, TimeSpan.Zero);
        migrationBuilder.InsertData("catalog_state", new[] { "id", "version" }, new object[] { 1, 1L });
        foreach (var row in new (string Code, string Culture, string Title, string Detail)[]
        {
            ("common.validation.failed", "en-US", "Validation failed", "One or more request values are invalid."),
            ("common.validation.invalid_request", "en-US", "Invalid request", "The request does not satisfy the operation's validation rules."),
            ("portfolio.cash_ledger_entry.invalid_type", "en-US", "Invalid ledger entry type", "Type must be Deposit, Withdrawal, Buy, Sell, Fee, Tax, or Dividend."),
            ("portfolio.simulation_trade.invalid_input", "en-US", "Invalid simulation trade", "Side must be Buy or Sell and input mode must be ByQuantity or ByAmount."),
            ("common.request.unsupported_media_type", "en-US", "Unsupported media type", "This operation requires a JSON request body."),
            ("common.request.mutation_marker_missing", "en-US", "Missing request marker", "The required local mutation marker is missing."),
            ("common.request.loopback_origin_required", "en-US", "Forbidden origin", "Mutation requests must originate from a loopback address."),
            ("common.resource.not_found", "en-US", "Resource not found", "The requested resource was not found."),
            ("common.state.conflict", "en-US", "State conflict", "The operation conflicts with the resource's current state."),
            ("common.internal.unexpected", "en-US", "Unexpected error", "The request could not be completed."),
            ("market.provider.unavailable", "en-US", "Market data unavailable", "Market data is temporarily unavailable."),
            ("common.validation.failed", "th-TH", "ข้อมูลไม่ถูกต้อง", "ค่าหนึ่งค่าหรือมากกว่าในคำขอไม่ถูกต้อง"),
            ("common.validation.invalid_request", "th-TH", "คำขอไม่ถูกต้อง", "คำขอไม่ผ่านกฎการตรวจสอบของการดำเนินการนี้"),
            ("portfolio.cash_ledger_entry.invalid_type", "th-TH", "ประเภทรายการบัญชีไม่ถูกต้อง", "ประเภทต้องเป็น Deposit, Withdrawal, Buy, Sell, Fee, Tax หรือ Dividend"),
            ("portfolio.simulation_trade.invalid_input", "th-TH", "รายการจำลองไม่ถูกต้อง", "Side ต้องเป็น Buy หรือ Sell และ input mode ต้องเป็น ByQuantity หรือ ByAmount"),
            ("common.request.unsupported_media_type", "th-TH", "ชนิดข้อมูลไม่รองรับ", "การดำเนินการนี้ต้องใช้ request body แบบ JSON"),
            ("common.request.mutation_marker_missing", "th-TH", "ไม่พบ request marker", "ไม่พบ local mutation marker ที่จำเป็น"),
            ("common.request.loopback_origin_required", "th-TH", "ต้นทางไม่ได้รับอนุญาต", "คำขอแก้ไขข้อมูลต้องมาจาก loopback address"),
            ("common.resource.not_found", "th-TH", "ไม่พบข้อมูล", "ไม่พบข้อมูลที่ร้องขอ"),
            ("common.state.conflict", "th-TH", "สถานะขัดแย้งกัน", "ไม่สามารถดำเนินการกับสถานะปัจจุบันของข้อมูลได้"),
            ("common.internal.unexpected", "th-TH", "เกิดข้อผิดพลาด", "ไม่สามารถดำเนินการตามคำขอได้"),
            ("market.provider.unavailable", "th-TH", "ข้อมูลตลาดไม่พร้อมใช้งาน", "ข้อมูลตลาดไม่พร้อมใช้งานชั่วคราว"),
            ("identity_demo.Error.invalid_request", "en-US", "Invalid request", "The request is invalid."),
            ("identity_demo.Error.invalid_request", "th-TH", "คำขอไม่ถูกต้อง", "ข้อมูลในคำขอไม่ถูกต้อง"),
            ("identity_demo.Error.unexpected", "en-US", "Unexpected failure", "The request could not be completed."),
            ("identity_demo.Error.unexpected", "th-TH", "เกิดข้อผิดพลาด", "ไม่สามารถดำเนินการคำขอได้"),
            ("identity_demo.Error.network", "en-US", "Network unavailable", "The request could not reach the server."),
            ("identity_demo.Error.network", "th-TH", "เครือข่ายไม่พร้อม", "ไม่สามารถติดต่อเซิร์ฟเวอร์ได้"),
            ("identity_demo.users.Error.email_already_exists", "en-US", "Email already exists", "A demo user with this email already exists."),
            ("identity_demo.users.Error.email_already_exists", "th-TH", "อีเมลนี้มีอยู่แล้ว", "มีผู้ใช้ตัวอย่างที่ใช้อีเมลนี้อยู่แล้ว"),
            ("identity_demo.users.Error.request_id_conflict", "en-US", "Request ID conflict", "This request ID was used with different user details."),
            ("identity_demo.users.Error.request_id_conflict", "th-TH", "รหัสคำขอขัดแย้ง", "รหัสคำขอนี้เคยใช้กับข้อมูลผู้ใช้อื่น"),
            ("identity_demo.users.Error.not_found", "en-US", "User not found", "The demo user was not found."),
            ("identity_demo.users.Error.not_found", "th-TH", "ไม่พบผู้ใช้", "ไม่พบผู้ใช้ตัวอย่าง"),
        })
        {
            migrationBuilder.InsertData("error_messages",
                new[] { "code", "culture", "title", "detail", "version", "updated_at" },
                new object[] { row.Code, row.Culture, row.Title, row.Detail, 1L, seededAt });
            migrationBuilder.InsertData("error_message_revisions",
                new[] { "id", "code", "culture", "title", "detail", "version", "editor", "updated_at" },
                new object[] { Guid.NewGuid(), row.Code, row.Culture, row.Title, row.Detail, 1L, "initial-seed", seededAt });
        }
    }
}
