using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestPicPay.Migrations
{
    /// <inheritdoc />
    public partial class SetBalanceOfUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE \"User\" SET \"Balance\" = 100 WHERE \"Balance\" <= 0;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
