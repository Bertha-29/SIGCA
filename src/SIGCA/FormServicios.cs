using System.Data;
using MySqlConnector;

namespace SIGCA;

// El diseño (filtros y botones) está en FormServicios.Designer.cs y se edita con el diseñador de Visual Studio.
public partial class FormServicios : FormModuloBase
{
    public FormServicios()
    {
        InitializeComponent();
        Tabla = "empadre_servicios"; ClavePrimaria = "id_servicio"; TituloImpresion = "Servicios de empadre";
    }

    protected override string ConsultaSql(List<MySqlParameter> p)
    {
        var w = new List<string>();
        if (txtAnimal.Text.Trim().Length > 0) { w.Add("(h.arete LIKE @f0 OR h.nombre LIKE @f0 OR m.arete LIKE @f0 OR m.nombre LIKE @f0)"); p.Add(new MySqlParameter("@f0", "%" + txtAnimal.Text.Trim() + "%")); }
        if (txtTemporada.Text.Trim().Length > 0) { w.Add("CAST(e.temporada_anio AS CHAR) LIKE @f1"); p.Add(new MySqlParameter("@f1", "%" + txtTemporada.Text.Trim() + "%")); }
        if (dtpPeriodoDesde.Checked) { w.Add("s.fecha_empadre >= @f2a"); p.Add(new MySqlParameter("@f2a", dtpPeriodoDesde.Value.Date)); }
        if (dtpPeriodoHasta.Checked) { w.Add("s.fecha_empadre <= @f2b"); p.Add(new MySqlParameter("@f2b", dtpPeriodoHasta.Value.Date)); }
        return "SELECT s.id_servicio AS `Id`, e.nro_orden AS `N.º orden`, e.temporada_anio AS `Temporada`, h.arete AS `Arete hembra`, h.nombre AS `Hembra`, s.numero_servicio AS `Servicio`, m.arete AS `Arete macho`, m.nombre AS `Macho`, s.fecha_empadre AS `Fecha`, DATE_ADD(s.fecha_empadre, INTERVAL 345 DAY) AS `Parto estimado`, DATEDIFF(CURDATE(), s.fecha_empadre) AS `Días` FROM empadre_servicios s JOIN registro_empadre e ON e.id_empadre=s.id_empadre JOIN registro_general h ON h.id_alpaca=e.id_hembra JOIN registro_general m ON m.id_alpaca=s.id_macho" + (w.Count > 0 ? " WHERE " + string.Join(" AND ", w) : "") + " ORDER BY s.fecha_empadre DESC, s.id_servicio DESC";
    }

    protected override void LimpiarFiltros()
    {
        txtAnimal.Clear();
        txtTemporada.Clear();
        dtpPeriodoDesde.Checked = false; dtpPeriodoHasta.Checked = false;
    }

    protected override void AjustarGrid() => Pesos(("Id", 35F), ("N.º orden", 50F), ("Temporada", 65F), ("Arete hembra", 70F), ("Hembra", 90F), ("Servicio", 55F), ("Arete macho", 70F), ("Macho", 90F), ("Fecha", 80F), ("Parto estimado", 90F), ("Días", 45F));

    protected override Form? CrearEditor(uint? id) => new FormServicioEditar(id);

    private void btnBuscar_Click(object? sender, EventArgs e) => Cargar();

    private void btnMostrarTodos_Click(object? sender, EventArgs e)
    {
        LimpiarFiltros();
        Cargar();
    }
}
