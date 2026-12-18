using System.Data;
using MySqlConnector;

namespace SIGCA;

// El diseño (filtros y botones) está en FormEvaluaciones.Designer.cs y se edita con el diseñador de Visual Studio.
public partial class FormEvaluaciones : FormModuloBase
{
    public FormEvaluaciones()
    {
        InitializeComponent();
        Tabla = "evaluaciones_empadre"; ClavePrimaria = "id_evaluacion"; TituloImpresion = "Evaluaciones de empadre";
    }

    protected override string ConsultaSql(List<MySqlParameter> p)
    {
        var w = new List<string>();
        if (txtHembra.Text.Trim().Length > 0) { w.Add("(g.arete LIKE @f0 OR g.nombre LIKE @f0)"); p.Add(new MySqlParameter("@f0", "%" + txtHembra.Text.Trim() + "%")); }
        if (cboTipo.SelectedIndex > 0) { w.Add("v.tipo_evaluacion=@f1"); p.Add(new MySqlParameter("@f1", cboTipo.Text)); }
        if (cboResultado.SelectedIndex > 0) { w.Add("v.resultado=@f2"); p.Add(new MySqlParameter("@f2", cboResultado.Text)); }
        if (dtpPeriodoDesde.Checked) { w.Add("v.fecha_evaluacion >= @f3a"); p.Add(new MySqlParameter("@f3a", dtpPeriodoDesde.Value.Date)); }
        if (dtpPeriodoHasta.Checked) { w.Add("v.fecha_evaluacion <= @f3b"); p.Add(new MySqlParameter("@f3b", dtpPeriodoHasta.Value.Date)); }
        return "SELECT v.id_evaluacion AS `Id`, e.nro_orden AS `N.º orden`, e.temporada_anio AS `Temporada`, g.arete AS `Arete`, g.nombre AS `Hembra`, v.fecha_evaluacion AS `Fecha`, v.tipo_evaluacion AS `Tipo`, v.resultado AS `Resultado`, v.observacion AS `Observación` FROM evaluaciones_empadre v JOIN registro_empadre e ON e.id_empadre=v.id_empadre JOIN registro_general g ON g.id_alpaca=e.id_hembra" + (w.Count > 0 ? " WHERE " + string.Join(" AND ", w) : "") + " ORDER BY v.fecha_evaluacion DESC, v.id_evaluacion DESC";
    }

    protected override void LimpiarFiltros()
    {
        txtHembra.Clear();
        cboTipo.SelectedIndex = 0;
        cboResultado.SelectedIndex = 0;
        dtpPeriodoDesde.Checked = false; dtpPeriodoHasta.Checked = false;
    }

    protected override void AjustarGrid() => Pesos(("Id", 35F), ("N.º orden", 55F), ("Temporada", 70F), ("Arete", 70F), ("Hembra", 100F), ("Fecha", 80F), ("Tipo", 70F), ("Resultado", 70F), ("Observación", 160F));

    protected override Form? CrearEditor(uint? id) => new FormEvaluacionEditar(id);

    private void btnBuscar_Click(object? sender, EventArgs e) => Cargar();

    private void btnMostrarTodos_Click(object? sender, EventArgs e)
    {
        LimpiarFiltros();
        Cargar();
    }
}
