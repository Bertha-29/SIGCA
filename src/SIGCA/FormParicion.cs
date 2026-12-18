using System.Data;
using MySqlConnector;

namespace SIGCA;

// El diseño (filtros y botones) está en FormParicion.Designer.cs y se edita con el diseñador de Visual Studio.
public partial class FormParicion : FormModuloBase
{
    public FormParicion()
    {
        InitializeComponent();
        Tabla = "registro_paricion"; ClavePrimaria = "id_paricion"; TituloImpresion = "Registro de pariciones";
    }

    protected override string ConsultaSql(List<MySqlParameter> p)
    {
        var w = new List<string>();
        if (txtAnimal.Text.Trim().Length > 0) { w.Add("(m.arete LIKE @f0 OR m.nombre LIKE @f0 OR c.arete LIKE @f0 OR c.nombre LIKE @f0)"); p.Add(new MySqlParameter("@f0", "%" + txtAnimal.Text.Trim() + "%")); }
        if (txtCollar.Text.Trim().Length > 0) { w.Add("CAST(p.collar_temporal AS CHAR) LIKE @f1"); p.Add(new MySqlParameter("@f1", "%" + txtCollar.Text.Trim() + "%")); }
        if (dtpPeriodoDesde.Checked) { w.Add("p.fecha_paricion >= @f2a"); p.Add(new MySqlParameter("@f2a", dtpPeriodoDesde.Value.Date)); }
        if (dtpPeriodoHasta.Checked) { w.Add("p.fecha_paricion <= @f2b"); p.Add(new MySqlParameter("@f2b", dtpPeriodoHasta.Value.Date)); }
        return "SELECT p.id_paricion AS `Id`, p.nro_orden AS `N.º orden`, p.fecha_paricion AS `Fecha`, m.arete AS `Arete madre`, m.nombre AS `Madre`, pa.arete AS `Arete padre`, c.arete AS `Arete cría`, c.nombre AS `Cría`, c.sexo AS `Sexo cría`, p.collar_temporal AS `Collar`, p.peso_kg AS `Peso (kg)` FROM registro_paricion p JOIN registro_general m ON m.id_alpaca=p.id_madre LEFT JOIN registro_general pa ON pa.id_alpaca=p.id_padre LEFT JOIN registro_general c ON c.id_alpaca=p.id_cria" + (w.Count > 0 ? " WHERE " + string.Join(" AND ", w) : "") + " ORDER BY p.fecha_paricion DESC, p.id_paricion DESC";
    }

    protected override void LimpiarFiltros()
    {
        txtAnimal.Clear();
        txtCollar.Clear();
        dtpPeriodoDesde.Checked = false; dtpPeriodoHasta.Checked = false;
    }

    protected override void AjustarGrid() => Pesos(("Id", 35F), ("N.º orden", 50F), ("Fecha", 80F), ("Arete madre", 70F), ("Madre", 90F), ("Arete padre", 70F), ("Arete cría", 70F), ("Cría", 90F), ("Sexo cría", 60F), ("Collar", 55F), ("Peso (kg)", 60F));

    protected override Form? CrearEditor(uint? id) => new FormParicionEditar(id);

    private void btnBuscar_Click(object? sender, EventArgs e) => Cargar();

    private void btnMostrarTodos_Click(object? sender, EventArgs e)
    {
        LimpiarFiltros();
        Cargar();
    }
}
