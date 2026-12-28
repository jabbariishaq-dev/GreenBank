using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GreenBank.Migrations
{
    /// <inheritdoc />
    public partial class Account_tbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Account_TBL",
                columns: table => new
                {
                    AccountId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    Inventory = table.Column<long>(type: "bigint", nullable: false),
                    CardId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Account_TBL", x => x.AccountId);
                    table.ForeignKey(
                        name: "FK_Account_TBL_Customer_TBL_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customer_TBL",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Account_TBL_CustomerId",
                table: "Account_TBL",
                column: "CustomerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Account_TBL");
        }
    }
}
