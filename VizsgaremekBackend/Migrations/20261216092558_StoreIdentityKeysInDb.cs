using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace VizsgaremekBackend.Migrations
{
    /// <inheritdoc />
    public partial class StoreIdentityKeysInDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_kolcsonzess_user_userid",
                table: "kolcsonzess");

            migrationBuilder.DropForeignKey(
                name: "fk_logs_user_userid",
                table: "logs");

            migrationBuilder.DropForeignKey(
                name: "fk_peldanys_user_felelosid",
                table: "peldanys");

            migrationBuilder.DropForeignKey(
                name: "fk_rendeleses_user_userid",
                table: "rendeleses");

            migrationBuilder.CreateTable(
                name: "dataprotectionkeys",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    friendlyname = table.Column<string>(type: "text", nullable: true),
                    xml = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dataprotectionkeys", x => x.id);
                });

            migrationBuilder.AddForeignKey(
                name: "fk_kolcsonzess_users_userid",
                table: "kolcsonzess",
                column: "userid",
                principalTable: "AspNetUsers",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_logs_users_userid",
                table: "logs",
                column: "userid",
                principalTable: "AspNetUsers",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_peldanys_users_felelosid",
                table: "peldanys",
                column: "felelosid",
                principalTable: "AspNetUsers",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_rendeleses_users_userid",
                table: "rendeleses",
                column: "userid",
                principalTable: "AspNetUsers",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_kolcsonzess_users_userid",
                table: "kolcsonzess");

            migrationBuilder.DropForeignKey(
                name: "fk_logs_users_userid",
                table: "logs");

            migrationBuilder.DropForeignKey(
                name: "fk_peldanys_users_felelosid",
                table: "peldanys");

            migrationBuilder.DropForeignKey(
                name: "fk_rendeleses_users_userid",
                table: "rendeleses");

            migrationBuilder.DropTable(
                name: "dataprotectionkeys");

            migrationBuilder.AddForeignKey(
                name: "fk_kolcsonzess_user_userid",
                table: "kolcsonzess",
                column: "userid",
                principalTable: "AspNetUsers",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_logs_user_userid",
                table: "logs",
                column: "userid",
                principalTable: "AspNetUsers",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_peldanys_user_felelosid",
                table: "peldanys",
                column: "felelosid",
                principalTable: "AspNetUsers",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_rendeleses_user_userid",
                table: "rendeleses",
                column: "userid",
                principalTable: "AspNetUsers",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
