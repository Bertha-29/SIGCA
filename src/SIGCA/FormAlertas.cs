using System.Data;
using MySqlConnector;

namespace SIGCA;

// El diseño (filtros y botones) está en FormAlertas.Designer.cs y se edita con el diseñador de Visual Studio.
public partial class FormAlertas : FormModuloBase
{
    public FormAlertas()
    {
        InitializeComponent();
        Tabla = "alertas"; ClavePrimaria = "id_alerta"; TituloImpresion = "Alertas y recordatorios";
    }

    protected override string ConsultaSql(List<MySqlParameter> p)
    {
        var w = new List<string>();
        if (txtTexto.Text.Trim().Length > 0) { w.Add("(a.titulo LIKE @f0 OR a.descripcion LIKE @f0 OR g.arete LIKE @f0)"); p.Add(new MySqlParameter("@f0", "%" + txtTexto.Text.Trim() + "%")); }
        if (cboTipo.SelectedIndex > 0) { w.Add("a.tipo=@f1"); p.Add(new MySqlParameter("@f1", cboTipo.Text)); }
        if (cboEstado.SelectedIndex > 0) { w.Add("a.estado=@f2"); p.Add(new MySqlParameter("@f2", cboEstado.Text)); }
        if (dtpPeriodoDesde.Checked) { w.Add("a.fecha_alerta >= @f3a"); p.Add(new MySqlParameter("@f3a", dtpPeriodoDesde.Value.Date)); }
        if (dtpPeriodoHasta.Checked) { w.Add("a.fecha_alerta <= @f3b"); p.Add(new MySqlParameter("@f3b", dtpPeriodoHasta.Value.Date)); }
        return "SELECT a.id_alerta AS `Id`, a.fecha_alerta AS `Fecha`, a.tipo AS `Tipo`, a.titulo AS `Título`, a.descripcion AS `Detalle`, g.arete AS `Arete`, a.estado AS `Estado` FROM alertas a LEFT JOIN registro_general g ON g.id_alpaca=a.id_alpaca" + (w.Count > 0 ? " WHERE " + string.Join(" AND ", w) : "") + " ORDER BY (a.estado='Pendiente') DESC, a.fecha_alerta, a.id_alerta";
    }

    protected override void LimpiarFiltros()
    {
        txtTexto.Clear();
        cboTipo.SelectedIndex = 0;
        cboEstado.SelectedIndex = 0;
        dtpPeriodoDesde.Checked = false; dtpPeriodoHasta.Checked = false;
    }

    protected override void AjustarGrid() => Pesos(("Id", 35F), ("Fecha", 75F), ("Tipo", 85F), ("Título", 170F), ("Detalle", 230F), ("Arete", 70F), ("Estado", 75F));


    private void btnBuscar_Click(object? sender, EventArgs e) => Cargar();

    private void btnMostrarTodos_Click(object? sender, EventArgs e)
    {
        LimpiarFiltros();
        Cargar();
    }

    // Cada vez que se abre o se busca, las alertas se generan y se guardan en la base de datos.
    protected override void AntesDeCargar() => AlertaService.SincronizarSilencioso();

    // Un recordatorio se edita con su propio formulario; las demás alertas con el formulario de alerta.
    protected override Form? CrearEditor(uint? id)
    {
        if (id != null)
        {
            try
            {
                using var cn = ConexionBD.CrearConexion(); cn.Open();
                using var cmd = new MySqlCommand("SELECT tipo, id_recordatorio FROM alertas WHERE id_alerta=@id", cn);
                cmd.Parameters.AddWithValue("@id", id.Value);
                using var rd = cmd.ExecuteReader();
                if (rd.Read() && rd.GetString(0) == "Recordatorio" && !rd.IsDBNull(1))
                    return new FormRecordatorioEditar(Convert.ToUInt32(rd.GetValue(1)));
            }
            catch (Exception ex) { MessageBox.Show("No se pudo abrir la alerta.\n" + ex.Message, "SIGCA"); return null; }
        }
        return new FormAlertaEditar(id);
    }

    // El botón "Nuevo Recordatorio" ocupa el lugar del botón Reportes en este módulo.
    protected override void AlReportes()
    {
        using var dlg = new FormRecordatorioEditar(null);
        if (dlg.ShowDialog(this) == DialogResult.OK) Cargar();
    }

    // Solo las alertas manuales se eliminan; las automáticas y las de recordatorios se marcan como Atendida o Descartada.
    protected override string? PuedeEliminar(uint id)
    {
        try
        {
            using var cn = ConexionBD.CrearConexion(); cn.Open();
            using var cmd = new MySqlCommand("SELECT tipo FROM alertas WHERE id_alerta=@id", cn);
            cmd.Parameters.AddWithValue("@id", id);
            if (cmd.ExecuteScalar() is string tipo && tipo != "Manual")
                return "Las alertas automáticas y las de recordatorios no se eliminan.\nUsa Editar para marcarlas como Atendida o Descartada.";
        }
        catch (Exception ex) { return "No se pudo comprobar la alerta:\n" + ex.Message; }
        return null;
    }
}
