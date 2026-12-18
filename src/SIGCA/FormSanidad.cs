using System.Data;
using MySqlConnector;

namespace SIGCA;

// El diseño (filtros y botones) está en FormSanidad.Designer.cs y se edita con el diseñador de Visual Studio.
public partial class FormSanidad : FormModuloBase
{
    public FormSanidad()
    {
        InitializeComponent();
        Tabla = "registro_sanidad"; ClavePrimaria = "id_atencion"; TituloImpresion = "Registro de sanidad";
    }

    protected override string ConsultaSql(List<MySqlParameter> p)
    {
        var w = new List<string>();
        if (txtTexto.Text.Trim().Length > 0) { w.Add("(s.motivo LIKE @f0 OR s.producto_medicamento LIKE @f0 OR s.responsable LIKE @f0 OR EXISTS (SELECT 1 FROM detalles_sanitarios d2 JOIN registro_general g2 ON g2.id_alpaca=d2.id_alpaca WHERE d2.id_atencion=s.id_atencion AND (g2.arete LIKE @f0 OR g2.nombre LIKE @f0)))"); p.Add(new MySqlParameter("@f0", "%" + txtTexto.Text.Trim() + "%")); }
        if (cboTipo.SelectedIndex > 0) { w.Add("s.tipo_atencion=@f1"); p.Add(new MySqlParameter("@f1", cboTipo.Text)); }
        if (dtpPeriodoDesde.Checked) { w.Add("s.fecha >= @f2a"); p.Add(new MySqlParameter("@f2a", dtpPeriodoDesde.Value.Date)); }
        if (dtpPeriodoHasta.Checked) { w.Add("s.fecha <= @f2b"); p.Add(new MySqlParameter("@f2b", dtpPeriodoHasta.Value.Date)); }
        return "SELECT s.id_atencion AS `Id`, s.fecha AS `Fecha`, s.tipo_atencion AS `Tipo`, s.motivo AS `Motivo`, s.producto_medicamento AS `Producto`, s.responsable AS `Responsable`, COUNT(d.id_detalle) AS `Animales`, GROUP_CONCAT(COALESCE(g.arete, g.nombre, 's/a') ORDER BY g.arete SEPARATOR ', ') AS `Alpacas` FROM registro_sanidad s LEFT JOIN detalles_sanitarios d ON d.id_atencion=s.id_atencion LEFT JOIN registro_general g ON g.id_alpaca=d.id_alpaca" + (w.Count > 0 ? " WHERE " + string.Join(" AND ", w) : "") + " GROUP BY s.id_atencion ORDER BY s.fecha DESC, s.id_atencion DESC";
    }

    protected override void LimpiarFiltros()
    {
        txtTexto.Clear();
        cboTipo.SelectedIndex = 0;
        dtpPeriodoDesde.Checked = false; dtpPeriodoHasta.Checked = false;
    }

    protected override void AjustarGrid() => Pesos(("Id", 35F), ("Fecha", 80F), ("Tipo", 70F), ("Motivo", 150F), ("Producto", 110F), ("Responsable", 90F), ("Animales", 60F), ("Alpacas", 170F));

    protected override Form? CrearEditor(uint? id) => new FormSanidadEditar(id);

    private void btnBuscar_Click(object? sender, EventArgs e) => Cargar();

    private void btnMostrarTodos_Click(object? sender, EventArgs e)
    {
        LimpiarFiltros();
        Cargar();
    }
}
