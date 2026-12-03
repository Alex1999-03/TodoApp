using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoApp.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class SyncPendingModelChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_todos_users_user_id",
                table: "todos");

            migrationBuilder.Sql("DELETE FROM todos WHERE user_id IS NULL OR user_id = ''; ");

            migrationBuilder.AlterColumn<string>(
                name: "user_id",
                table: "todos",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "fk_todos_users_user_id",
                table: "todos",
                column: "user_id",
                principalTable: "AspNetUsers",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_todos_users_user_id",
                table: "todos");

            migrationBuilder.AlterColumn<string>(
                name: "user_id",
                table: "todos",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddForeignKey(
                name: "fk_todos_users_user_id",
                table: "todos",
                column: "user_id",
                principalTable: "AspNetUsers",
                principalColumn: "id");
        }
    }
}
