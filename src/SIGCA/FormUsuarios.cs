using System.Data;
using MySqlConnector;

namespace SIGCA;

// El diseño (filtros y botones) está en FormUsuarios.Designer.cs y se edita con el diseñador de Visual Studio.
public partial class FormUsuarios : FormModuloBase
{
    public FormUsuarios()
    {
        InitializeComponent();
        Tabla = "usuarios"; ClavePrimaria = "id_usuario"; TituloImpresion = "Usuarios";
    }

    protected override string ConsultaSql(List<MySqlParameter> p)
    {
        var w = new List<string>();
        if (txtUsuario.Text.Trim().Length > 0) { w.Add("u.usuario LIKE @f0"); p.Add(new MySqlParameter("@f0", "%" + txtUsuario.Text.Trim() + "%")); }
        if (cboRol.SelectedIndex > 0) { w.Add("u.rol=@f1"); p.Add(new MySqlParameter("@f1", cboRol.Text)); }
        if (cboEstado.SelectedIndex > 0) { w.Add("IF(u.activo=1, 'Activo', 'Inactivo')=@f2"); p.Add(new MySqlParameter("@f2", cboEstado.Text)); }
        return "SELECT u.id_usuario AS `Id`, u.usuario AS `Usuario`, u.rol AS `Rol`, IF(u.activo=1, 'Activo', 'Inactivo') AS `Estado`, u.creado_en AS `Creado` FROM usuarios u" + (w.Count > 0 ? " WHERE " + string.Join(" AND ", w) : "") + " ORDER BY u.usuario";
    }

    protected override void LimpiarFiltros()
    {
        txtUsuario.Clear();
        cboRol.SelectedIndex = 0;
        cboEstado.SelectedIndex = 0;
    }

    protected override void AjustarGrid() => Pesos(("Id", 35F), ("Usuario", 140F), ("Rol", 100F), ("Estado", 80F), ("Creado", 100F));

    protected override Form? CrearEditor(uint? id) => new FormUsuarioEditar(id);

    private void btnBuscar_Click(object? sender, EventArgs e) => Cargar();

    private void btnMostrarTodos_Click(object? sender, EventArgs e)
    {
        LimpiarFiltros();
        Cargar();
    }

    // RN12: las cuentas se activan o desactivan; no se eliminan.
    protected override void Eliminar(uint id)
    {
        if (id == Sesion.IdUsuario) { MessageBox.Show("No puedes desactivar tu propia cuenta.", "SIGCA"); return; }
        try
        {
            using var cn = ConexionBD.CrearConexion(); cn.Open();
            using var cmd = new MySqlCommand("UPDATE usuarios SET activo=IF(activo=1,0,1) WHERE id_usuario=@id", cn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            Cargar();
        }
        catch (Exception ex) { MessageBox.Show("No se pudo cambiar el estado del usuario.\n" + ex.Message, "SIGCA"); }
    }
}
