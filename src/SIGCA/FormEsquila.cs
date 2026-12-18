using System.Data;
using MySqlConnector;

namespace SIGCA;

// El diseño (filtros y botones) está en FormEsquila.Designer.cs y se edita con el diseñador de Visual Studio.
public partial class FormEsquila : FormModuloBase
{
    public FormEsquila()
    {
        InitializeComponent();
        Tabla = "registro_esquila"; ClavePrimaria = "id_esquila"; TituloImpresion = "Registro de esquila";
    }

    protected override string ConsultaSql(List<MySqlParameter> p)
    {
        var w = new List<string>();
        if (txtAnimal.Text.Trim().Length > 0) { w.Add("(g.arete LIKE @f0 OR g.nombre LIKE @f0)"); p.Add(new MySqlParameter("@f0", "%" + txtAnimal.Text.Trim() + "%")); }
        if (cboCalidad.SelectedIndex > 0) { w.Add("q.calidad=@f1"); p.Add(new MySqlParameter("@f1", cboCalidad.Text)); }
        if (dtpPeriodoDesde.Checked) { w.Add("q.fecha_esquila >= @f2a"); p.Add(new MySqlParameter("@f2a", dtpPeriodoDesde.Value.Date)); }
        if (dtpPeriodoHasta.Checked) { w.Add("q.fecha_esquila <= @f2b"); p.Add(new MySqlParameter("@f2b", dtpPeriodoHasta.Value.Date)); }
        return "SELECT q.id_esquila AS `Id`, g.arete AS `Arete`, g.nombre AS `Nombre`, q.fecha_esquila AS `Fecha`, q.peso_kg AS `Peso (kg)`, ROUND(q.peso_kg*2.2046, 2) AS `Peso (lb)`, q.calidad AS `Calidad`, q.observacion AS `Observación` FROM registro_esquila q JOIN registro_general g ON g.id_alpaca=q.id_alpaca" + (w.Count > 0 ? " WHERE " + string.Join(" AND ", w) : "") + " ORDER BY q.fecha_esquila DESC, q.id_esquila DESC";
    }

    protected override void LimpiarFiltros()
    {
        txtAnimal.Clear();
        cboCalidad.SelectedIndex = 0;
        dtpPeriodoDesde.Checked = false; dtpPeriodoHasta.Checked = false;
    }

    protected override void AjustarGrid() => Pesos(("Id", 35F), ("Arete", 70F), ("Nombre", 110F), ("Fecha", 80F), ("Peso (kg)", 65F), ("Peso (lb)", 65F), ("Calidad", 70F), ("Observación", 160F));

    protected override Form? CrearEditor(uint? id) => new FormEsquilaEditar(id);

    private void btnBuscar_Click(object? sender, EventArgs e) => Cargar();

    private void btnMostrarTodos_Click(object? sender, EventArgs e)
    {
        LimpiarFiltros();
        Cargar();
    }
}
