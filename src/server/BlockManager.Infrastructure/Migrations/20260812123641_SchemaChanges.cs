using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlockManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SchemaChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Skills_SkillId",
                table: "Appointments");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_SkillId",
                table: "Appointments");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_UserId",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "SkillId",
                table: "Appointments");

            migrationBuilder.AddColumn<long>(
                name: "SkillId",
                table: "MeetingTypes",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AlterColumn<string>(
                name: "CustomerName",
                table: "Appointments",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.CreateIndex(
                name: "IX_MeetingTypes_SkillId",
                table: "MeetingTypes",
                column: "SkillId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_UserId_AppointmentDate_StartTime",
                table: "Appointments",
                columns: new[] { "UserId", "AppointmentDate", "StartTime" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_MeetingTypes_Skills_SkillId",
                table: "MeetingTypes",
                column: "SkillId",
                principalTable: "Skills",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MeetingTypes_Skills_SkillId",
                table: "MeetingTypes");

            migrationBuilder.DropIndex(
                name: "IX_MeetingTypes_SkillId",
                table: "MeetingTypes");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_UserId_AppointmentDate_StartTime",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "SkillId",
                table: "MeetingTypes");

            migrationBuilder.AlterColumn<string>(
                name: "CustomerName",
                table: "Appointments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AddColumn<long>(
                name: "SkillId",
                table: "Appointments",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_SkillId",
                table: "Appointments",
                column: "SkillId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_UserId",
                table: "Appointments",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Skills_SkillId",
                table: "Appointments",
                column: "SkillId",
                principalTable: "Skills",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
