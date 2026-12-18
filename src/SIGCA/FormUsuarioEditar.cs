using System.Globalization;
using MySqlConnector;

namespace SIGCA;

// El diseño (campos y etiquetas) está en FormUsuarioEditar.Designer.cs y se edita con el diseñador de Visual Studio.
public partial class FormUsuarioEditar : FormEditarBase
{
    public FormUsuarioEditar(uint? id)
    {
        InitializeComponent();
        IdRegistro = id; Tabla = "usuarios"; Clave = "id_usuario";
        MensajeDuplicado = "Ya existe un usuario con ese nombre.";
        if (id != null) { Text = "SIGCA - Editar usuario"; lblTituloEdicion.Text = "Editar usuario"; }
        Registrar("usuario", txtUsuario, "Nombre de usuario", true);
        Registrar("rol", cboRol, "Rol", true);
        Registrar("activo", chkActivo, "Estado de la cuenta", false);
        cboRol.SelectedIndex = 1;
    }


    protected override void CargarListas(MySqlConnection cn)
    {
    }

    protected override string? Validar()
    {
        if (IdRegistro == null && txtClave.Text.Length == 0) return "Escribe una contraseña para la nueva cuenta.";
        if (IdRegistro != null && IdRegistro == Sesion.IdUsuario && !chkActivo.Checked) return "No puedes desactivar tu propia cuenta.";
        return null;
    }

    // RNF06: la contraseña se guarda cifrada (BCrypt), nunca en texto plano.
    protected override void AjustarValores(List<(string Col, object Valor)> valores)
    {
        if (txtClave.Text.Length > 0) valores.Add(("clave_hash", BCrypt.Net.BCrypt.HashPassword(txtClave.Text)));
    }
}
