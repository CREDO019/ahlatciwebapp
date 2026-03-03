using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ahlatciapp.Migrations
{
    public partial class AddRolesAndPasswords : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "Personel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "KullaniciSifre",
                table: "AboneBilgi",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Role",
                table: "Personel");

            migrationBuilder.DropColumn(
                name: "KullaniciSifre",
                table: "AboneBilgi");
        }
    }
}
