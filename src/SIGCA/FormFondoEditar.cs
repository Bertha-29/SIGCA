using System.Globalization;
using MySqlConnector;

namespace SIGCA;

// El diseño (campos y etiquetas) está en FormFondoEditar.Designer.cs y se edita con el diseñador de Visual Studio.
public partial class FormFondoEditar : FormEditarBase
{
    public FormFondoEditar(uint? id)
    {
        InitializeComponent();
        IdRegistro = id; Tabla = "informacion_fondo"; Clave = "id_fondo";
        MensajeDuplicado = "Ya existe un registro con ese valor único.";
        if (id != null) { Text = "SIGCA - Información general del fondo"; lblTituloEdicion.Text = "Información general del fondo"; }
        Registrar("nombre_fondo", txtNombre, "Nombre del fondo", true);
        Registrar("campo", txtCampo, "Campo", false);
        Registrar("comunidad", txtComunidad, "Comunidad", false);
        Registrar("distrito", txtDistrito, "Distrito", false);
        Registrar("nombre_dueno", txtDueno, "Nombre del dueño", true);
    }


    protected override void CargarListas(MySqlConnection cn)
    {
    }

    // La información del fondo es un único registro: si ya existe se edita, si no se crea.
    public static uint? IdExistente()
    {
        try
        {
            using var cn = ConexionBD.CrearConexion(); cn.Open();
            using var cmd = new MySqlCommand("SELECT MIN(id_fondo) FROM informacion_fondo", cn);
            var o = cmd.ExecuteScalar();
            if (o == null || o == DBNull.Value) return null;
            return Convert.ToUInt32(o);
        }
        catch { return null; }
    }
}
