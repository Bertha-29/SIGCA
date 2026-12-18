using System.Data;
using MySqlConnector;

namespace SIGCA;

// El diseño (filtros y botones) está en FormRegistroGeneral.Designer.cs y se edita con el diseñador de Visual Studio.
public partial class FormRegistroGeneral : FormModuloBase
{
    public FormRegistroGeneral()
    {
        InitializeComponent();
        Tabla = "registro_general"; ClavePrimaria = "id_alpaca"; TituloImpresion = "Registro general de alpacas";
    }

    protected override void OnLoad(EventArgs e)
    {
        if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime && !DesignMode)
        {
            CargarColor();
        }
        base.OnLoad(e);
    }

    protected override string ConsultaSql(List<MySqlParameter> p)
    {
        var w = new List<string>();
        if (txtArete.Text.Trim().Length > 0) { w.Add("g.arete LIKE @f0"); p.Add(new MySqlParameter("@f0", "%" + txtArete.Text.Trim() + "%")); }
        if (txtNombre.Text.Trim().Length > 0) { w.Add("g.nombre LIKE @f1"); p.Add(new MySqlParameter("@f1", "%" + txtNombre.Text.Trim() + "%")); }
        if (cboSexo.SelectedIndex > 0) { w.Add("g.sexo=@f2"); p.Add(new MySqlParameter("@f2", cboSexo.Text)); }
        if (cboEstado.SelectedIndex > 0) { w.Add("g.estado=@f3"); p.Add(new MySqlParameter("@f3", cboEstado.Text)); }
        if (cboRaza.SelectedIndex > 0) { w.Add("g.raza=@f4"); p.Add(new MySqlParameter("@f4", cboRaza.Text)); }
        if (cboColor.SelectedIndex > 0) { w.Add("g.color=@f5"); p.Add(new MySqlParameter("@f5", cboColor.Text)); }
        if (nudEdadMin.Value != 0 || nudEdadMax.Value != 20) { w.Add("(g.fecha_nacimiento IS NULL OR TIMESTAMPDIFF(YEAR, g.fecha_nacimiento, CURDATE()) BETWEEN @f6a AND @f6b)"); p.Add(new MySqlParameter("@f6a", (int)nudEdadMin.Value)); p.Add(new MySqlParameter("@f6b", (int)nudEdadMax.Value)); }
        return "SELECT g.id_alpaca AS `Id`, g.arete AS `Arete`, g.nombre AS `Nombre`, g.sexo AS `Sexo`, g.raza AS `Raza`, g.color AS `Color`, TIMESTAMPDIFF(YEAR, g.fecha_nacimiento, CURDATE()) AS `Edad`, g.estado AS `Estado` FROM registro_general g" + (w.Count > 0 ? " WHERE " + string.Join(" AND ", w) : "") + " ORDER BY (g.arete IS NULL), g.arete, g.nombre";
    }

    protected override void LimpiarFiltros()
    {
        txtArete.Clear();
        txtNombre.Clear();
        cboSexo.SelectedIndex = 0;
        cboEstado.SelectedIndex = 0;
        cboRaza.SelectedIndex = 0;
        cboColor.SelectedIndex = 0;
        nudEdadMin.Value = 0; nudEdadMax.Value = 20;
    }

    protected override void AjustarGrid() => Pesos(("Id", 35F), ("Arete", 70F), ("Nombre", 110F), ("Sexo", 60F), ("Raza", 70F), ("Color", 80F), ("Edad", 45F), ("Estado", 70F));

    protected override Form? CrearEditor(uint? id) => new FormAlpacaEditar(id);

    private void btnBuscar_Click(object? sender, EventArgs e) => Cargar();

    private void btnMostrarTodos_Click(object? sender, EventArgs e)
    {
        LimpiarFiltros();
        Cargar();
    }

    private void CargarColor()
    {
        try
        {
            using var cn = ConexionBD.CrearConexion(); cn.Open();
            using var cmd = new MySqlCommand("SELECT DISTINCT color FROM registro_general WHERE color IS NOT NULL AND color<>'' ORDER BY color", cn);
            using var rd = cmd.ExecuteReader();
            while (rd.Read()) cboColor.Items.Add(rd.GetString(0));
        }
        catch { /* el filtro queda solo con "Todos" */ }
    }

    protected override string? PuedeEliminar(uint id)
    {
        // RN11: no se elimina un animal que tenga registros asociados; se cambia su estado.
        try
        {
            using var cn = ConexionBD.CrearConexion(); cn.Open();
            using var cmd = new MySqlCommand(@"SELECT
                (SELECT COUNT(*) FROM registro_general WHERE madre_id=@id OR padre_id=@id) +
                (SELECT COUNT(*) FROM registro_paricion WHERE id_cria=@id OR id_madre=@id OR id_padre=@id) +
                (SELECT COUNT(*) FROM registro_empadre WHERE id_hembra=@id) +
                (SELECT COUNT(*) FROM empadre_servicios WHERE id_macho=@id) +
                (SELECT COUNT(*) FROM detalles_sanitarios WHERE id_alpaca=@id) +
                (SELECT COUNT(*) FROM registro_esquila WHERE id_alpaca=@id) +
                (SELECT COUNT(*) FROM ventas_alpacas WHERE id_alpaca=@id) +
                (SELECT COUNT(*) FROM recordatorios WHERE id_alpaca=@id)", cn);
            cmd.Parameters.AddWithValue("@id", id);
            if (Convert.ToInt64(cmd.ExecuteScalar()) > 0)
                return "Esta alpaca tiene registros asociados (crías, empadres, sanidad, esquila, ventas, etc.) y no se puede eliminar.\nCambia su estado (Vendida, Fallecida o Perdida) desde Editar.";
        }
        catch (Exception ex) { return "No se pudo comprobar los registros asociados:\n" + ex.Message; }
        return null;
    }
}
