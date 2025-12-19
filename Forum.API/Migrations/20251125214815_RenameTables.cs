using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Forum.API.Migrations
{
    /// <inheritdoc />
    public partial class RenameTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_question_category_category_id",
                table: "question");

            migrationBuilder.DropForeignKey(
                name: "fk_question_user_approved_by_id",
                table: "question");

            migrationBuilder.DropForeignKey(
                name: "fk_question_user_author_id",
                table: "question");

            migrationBuilder.DropForeignKey(
                name: "fk_reply_question_question_id",
                table: "reply");

            migrationBuilder.DropPrimaryKey(
                name: "pk_user",
                table: "user");

            migrationBuilder.DropPrimaryKey(
                name: "pk_reply",
                table: "reply");

            migrationBuilder.DropPrimaryKey(
                name: "pk_question",
                table: "question");

            migrationBuilder.DropPrimaryKey(
                name: "pk_category",
                table: "category");

            migrationBuilder.DropPrimaryKey(
                name: "pk_administrator",
                table: "administrator");

            migrationBuilder.RenameTable(
                name: "user",
                newName: "users");

            migrationBuilder.RenameTable(
                name: "reply",
                newName: "replies");

            migrationBuilder.RenameTable(
                name: "question",
                newName: "questions");

            migrationBuilder.RenameTable(
                name: "category",
                newName: "categories");

            migrationBuilder.RenameTable(
                name: "administrator",
                newName: "administrators");

            migrationBuilder.RenameIndex(
                name: "ix_user_email",
                table: "users",
                newName: "ix_users_email");

            migrationBuilder.RenameIndex(
                name: "ix_reply_question_id",
                table: "replies",
                newName: "ix_replies_question_id");

            migrationBuilder.RenameIndex(
                name: "ix_question_category_id",
                table: "questions",
                newName: "ix_questions_category_id");

            migrationBuilder.RenameIndex(
                name: "ix_question_author_id",
                table: "questions",
                newName: "ix_questions_author_id");

            migrationBuilder.RenameIndex(
                name: "ix_question_approved_by_id",
                table: "questions",
                newName: "ix_questions_approved_by_id");

            migrationBuilder.RenameIndex(
                name: "ix_administrator_email",
                table: "administrators",
                newName: "ix_administrators_email");

            migrationBuilder.AddPrimaryKey(
                name: "pk_users",
                table: "users",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_replies",
                table: "replies",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_questions",
                table: "questions",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_categories",
                table: "categories",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_administrators",
                table: "administrators",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_questions_categories_category_id",
                table: "questions",
                column: "category_id",
                principalTable: "categories",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_questions_users_approved_by_id",
                table: "questions",
                column: "approved_by_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_questions_users_author_id",
                table: "questions",
                column: "author_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_replies_questions_question_id",
                table: "replies",
                column: "question_id",
                principalTable: "questions",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_questions_categories_category_id",
                table: "questions");

            migrationBuilder.DropForeignKey(
                name: "fk_questions_users_approved_by_id",
                table: "questions");

            migrationBuilder.DropForeignKey(
                name: "fk_questions_users_author_id",
                table: "questions");

            migrationBuilder.DropForeignKey(
                name: "fk_replies_questions_question_id",
                table: "replies");

            migrationBuilder.DropPrimaryKey(
                name: "pk_users",
                table: "users");

            migrationBuilder.DropPrimaryKey(
                name: "pk_replies",
                table: "replies");

            migrationBuilder.DropPrimaryKey(
                name: "pk_questions",
                table: "questions");

            migrationBuilder.DropPrimaryKey(
                name: "pk_categories",
                table: "categories");

            migrationBuilder.DropPrimaryKey(
                name: "pk_administrators",
                table: "administrators");

            migrationBuilder.RenameTable(
                name: "users",
                newName: "user");

            migrationBuilder.RenameTable(
                name: "replies",
                newName: "reply");

            migrationBuilder.RenameTable(
                name: "questions",
                newName: "question");

            migrationBuilder.RenameTable(
                name: "categories",
                newName: "category");

            migrationBuilder.RenameTable(
                name: "administrators",
                newName: "administrator");

            migrationBuilder.RenameIndex(
                name: "ix_users_email",
                table: "user",
                newName: "ix_user_email");

            migrationBuilder.RenameIndex(
                name: "ix_replies_question_id",
                table: "reply",
                newName: "ix_reply_question_id");

            migrationBuilder.RenameIndex(
                name: "ix_questions_category_id",
                table: "question",
                newName: "ix_question_category_id");

            migrationBuilder.RenameIndex(
                name: "ix_questions_author_id",
                table: "question",
                newName: "ix_question_author_id");

            migrationBuilder.RenameIndex(
                name: "ix_questions_approved_by_id",
                table: "question",
                newName: "ix_question_approved_by_id");

            migrationBuilder.RenameIndex(
                name: "ix_administrators_email",
                table: "administrator",
                newName: "ix_administrator_email");

            migrationBuilder.AddPrimaryKey(
                name: "pk_user",
                table: "user",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_reply",
                table: "reply",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_question",
                table: "question",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_category",
                table: "category",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_administrator",
                table: "administrator",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_question_category_category_id",
                table: "question",
                column: "category_id",
                principalTable: "category",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_question_user_approved_by_id",
                table: "question",
                column: "approved_by_id",
                principalTable: "user",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_question_user_author_id",
                table: "question",
                column: "author_id",
                principalTable: "user",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_reply_question_question_id",
                table: "reply",
                column: "question_id",
                principalTable: "question",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
