using System.Data;
using MySqlConnector;

namespace SIGCA;

// El diseño (filtros y botones) está en FormEmpadres.Designer.cs y se edita con el diseñador de Visual Studio.
public partial class FormEmpadres : FormModuloBase
{
    public FormEmpadres()
    {
        InitializeComponent();
        Tabla = "registro_empadre"; ClavePrimaria = "id_empadre"; TituloImpresion = "Registro de empadres";
    }

    protected override string ConsultaSql(List<MySqlParameter> p)
    {
        var w = new List<string>();
        if (txtHembra.Text.Trim().Length > 0) { w.Add("(g.arete LIKE @f0 OR g.nombre LIKE @f0)"); p.Add(new MySqlParameter("@f0", "%" + txtHembra.Text.Trim() + "%")); }
        if (txtTemporada.Text.Trim().Length > 0) { w.Add("CAST(e.temporada_anio AS CHAR) LIKE @f1"); p.Add(new MySqlParameter("@f1", "%" + txtTemporada.Text.Trim() + "%")); }
        return "SELECT e.id_empadre AS `Id`, e.nro_orden AS `N.º orden`, e.temporada_anio AS `Temporada`, g.arete AS `Arete`, g.nombre AS `Hembra`, (SELECT COUNT(*) FROM empadre_servicios s WHERE s.id_empadre=e.id_empadre) AS `Servicios`, (SELECT MAX(s.fecha_empadre) FROM empadre_servicios s WHERE s.id_empadre=e.id_empadre) AS `Último servicio`, e.observacion AS `Observación` FROM registro_empadre e JOIN registro_general g ON g.id_alpaca=e.id_hembra" + (w.Count > 0 ? " WHERE " + string.Join(" AND ", w) : "") + " ORDER BY e.temporada_anio DESC, (e.nro_orden IS NULL), e.nro_orden";
    }

    protected override void LimpiarFiltros()
    {
        txtHembra.Clear();
        txtTemporada.Clear();
    }

    protected override void AjustarGrid() => Pesos(("Id", 35F), ("N.º orden", 55F), ("Temporada", 70F), ("Arete", 70F), ("Hembra", 110F), ("Servicios", 60F), ("Último servicio", 90F), ("Observación", 160F));

    protected override Form? CrearEditor(uint? id) => new FormEmpadreEditar(id);

    private void btnBuscar_Click(object? sender, EventArgs e) => Cargar();

    private void btnMostrarTodos_Click(object? sender, EventArgs e)
    {
        LimpiarFiltros();
        Cargar();
    }
}
