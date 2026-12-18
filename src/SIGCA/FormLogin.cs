using MySqlConnector;
namespace SIGCA;

// El diseño (controles, colores, posiciones) está en FormLogin.Designer.cs y se edita con el diseñador de Visual Studio.
public partial class FormLogin : Form
{
    public FormLogin()
    {
        InitializeComponent();
    }
    private void Ingresar(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrEmpty(txtClave.Text))
        { MessageBox.Show("Ingresa el usuario y la contraseña."); return; }
        try
        {
            using var cn = ConexionBD.CrearConexion(); cn.Open();
            using var cmd = new MySqlCommand(@"SELECT id_usuario, clave_hash, rol, activo
                FROM usuarios WHERE usuario=@usuario LIMIT 1", cn);
            cmd.Parameters.AddWithValue("@usuario", txtUsuario.Text.Trim());
            using var rd = cmd.ExecuteReader();
            if (!rd.Read()) { MessageBox.Show("El usuario no existe."); return; }
            string hash = rd.GetString("clave_hash");
            string rol = rd.GetString("rol");
            uint id = rd.GetUInt32("id_usuario");
            int activo = Convert.ToInt32(rd["activo"]);
            if (activo != 1) { MessageBox.Show("Esta cuenta está desactivada."); return; }
            if (!BCrypt.Net.BCrypt.Verify(txtClave.Text, hash))
            { MessageBox.Show("La contraseña es incorrecta."); return; }
            Sesion.IdUsuario=id; Sesion.Usuario=txtUsuario.Text.Trim(); Sesion.Rol=rol;
            rd.Close();
            // Crea (solo si no existen) las tablas nuevas: alertas, información del fondo y detalles de sanidad y de movimientos.
            string? errEsquema = EsquemaBD.Asegurar();
            if (errEsquema != null)
                MessageBox.Show("No se pudieron crear las tablas nuevas de esta versión:\n" + errEsquema +
                    "\n\nEjecuta el archivo Actualizacion_BD_v6.sql en HeidiSQL y vuelve a ingresar.", "SIGCA", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Hide();
            using var principal = new FormPrincipal();
            principal.ShowDialog();
            if (principal.CerroSesion)
            {
                // Cerrar sesión: vuelve a la pantalla de inicio de sesión.
                txtClave.Clear();
                Sesion.IdUsuario = 0; Sesion.Usuario = ""; Sesion.Rol = "Usuario";
                Show();
                txtUsuario.Focus();
            }
            else Close();
        }
        catch (Exception ex) { MessageBox.Show("No se pudo iniciar sesión:\n"+ex.Message, "SIGCA", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }
}
