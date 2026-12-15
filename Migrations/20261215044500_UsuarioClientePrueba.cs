using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace e_commerce.Migrations
{
    /// <inheritdoc />
    public partial class UsuarioClientePrueba : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "DNI", "Apellido", "CodigoPostal", "Correo", "Domicilio", "Nombre", "Password", "Rol", "Telefono" },
                values: new object[] { "39204279", "Cliente", "1043", "cliente@tienda.com", "Av. Corrientes 1234", "Juan", "1234", "Cliente", 1122334455 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "DNI",
                keyValue: "39204279");
        }
    }
}
