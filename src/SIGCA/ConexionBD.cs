using MySqlConnector;
namespace SIGCA;
public static class ConexionBD
{
    // Ajusta estos datos si tu configuración local de MariaDB/MySQL es distinta.
    private const string Cadena =
        "Server=localhost;Port=3306;Database=sigca;User ID=root;Password=;ConvertZeroDateTime=True;";
    public static MySqlConnection CrearConexion() => new(Cadena);
}
