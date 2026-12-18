using System.Data;
using MySqlConnector;
namespace SIGCA;

// El diseño está en FormReportes.Designer.cs. Reportes por módulo y por periodo (RF15).
public partial class FormReportes : Form
{
    private sealed record Reporte(string Select, string? ColFecha, string Grupo, string Orden);

    private static readonly Dictionary<string, Reporte> Reportes = new()
    {
        ["Inventario de alpacas"] = new("SELECT g.arete AS `Arete`, g.nombre AS `Nombre`, g.sexo AS `Sexo`, g.raza AS `Raza`, g.color AS `Color`, g.fecha_nacimiento AS `Nacimiento`, TIMESTAMPDIFF(YEAR, g.fecha_nacimiento, CURDATE()) AS `Edad`, m.arete AS `Madre`, p.arete AS `Padre`, g.estado AS `Estado` FROM registro_general g LEFT JOIN registro_general m ON m.id_alpaca=g.madre_id LEFT JOIN registro_general p ON p.id_alpaca=g.padre_id",
            "g.fecha_nacimiento", "", "ORDER BY (g.arete IS NULL), g.arete"),
        ["Reproducción (servicios)"] = new("SELECT e.temporada_anio AS `Temporada`, e.nro_orden AS `N.º orden`, h.arete AS `Arete hembra`, h.nombre AS `Hembra`, s.numero_servicio AS `Servicio`, m.arete AS `Arete macho`, m.nombre AS `Macho`, s.fecha_empadre AS `Fecha`, DATE_ADD(s.fecha_empadre, INTERVAL 345 DAY) AS `Parto estimado` FROM empadre_servicios s JOIN registro_empadre e ON e.id_empadre=s.id_empadre JOIN registro_general h ON h.id_alpaca=e.id_hembra JOIN registro_general m ON m.id_alpaca=s.id_macho",
            "s.fecha_empadre", "", "ORDER BY s.fecha_empadre DESC"),
        ["Pariciones"] = new("SELECT p.fecha_paricion AS `Fecha`, m.arete AS `Arete madre`, m.nombre AS `Madre`, pa.arete AS `Arete padre`, c.arete AS `Arete cría`, c.nombre AS `Cría`, c.sexo AS `Sexo`, p.collar_temporal AS `Collar`, p.peso_kg AS `Peso (kg)` FROM registro_paricion p JOIN registro_general m ON m.id_alpaca=p.id_madre LEFT JOIN registro_general pa ON pa.id_alpaca=p.id_padre LEFT JOIN registro_general c ON c.id_alpaca=p.id_cria",
            "p.fecha_paricion", "", "ORDER BY p.fecha_paricion DESC"),
        ["Sanidad"] = new("SELECT s.fecha AS `Fecha`, s.tipo_atencion AS `Tipo`, s.motivo AS `Motivo`, s.producto_medicamento AS `Producto`, s.responsable AS `Responsable`, COUNT(d.id_detalle) AS `Animales` FROM registro_sanidad s LEFT JOIN detalles_sanitarios d ON d.id_atencion=s.id_atencion",
            "s.fecha", "GROUP BY s.id_atencion", "ORDER BY s.fecha DESC"),
        ["Esquila"] = new("SELECT q.fecha_esquila AS `Fecha`, g.arete AS `Arete`, g.nombre AS `Nombre`, q.peso_kg AS `Peso (kg)`, ROUND(q.peso_kg*2.2046, 2) AS `Peso (lb)`, q.calidad AS `Calidad` FROM registro_esquila q JOIN registro_general g ON g.id_alpaca=q.id_alpaca",
            "q.fecha_esquila", "", "ORDER BY q.fecha_esquila DESC"),
        ["Economía"] = new("SELECT m.fecha AS `Fecha`, m.tipo AS `Tipo`, m.categoria AS `Categoría`, m.monto AS `Monto (S/)`, m.descripcion AS `Descripción` FROM movimientos_economicos m",
            "m.fecha", "", "ORDER BY m.fecha DESC"),
    };

    public FormReportes() : this(null) { }

    public FormReportes(string? reporte)
    {
        InitializeComponent();
        foreach (var k in Reportes.Keys) cboReporte.Items.Add(k);
        cboReporte.SelectedIndex = Math.Max(0, reporte == null ? 0 : cboReporte.Items.IndexOf(reporte));
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || DesignMode) return;
        btnCerrar.Visible = TopLevel;   // embebido en el menú no necesita "Cerrar"
        Generar();
    }

    private void btnGenerar_Click(object? sender, EventArgs e) => Generar();
    private void btnImprimir_Click(object? sender, EventArgs e) => Impresion.Imprimir(this, cboReporte.Text, grid);
    private void btnCerrar_Click(object? sender, EventArgs e) => Close();

    private void Generar()
    {
        try
        {
            var r = Reportes[cboReporte.Text];
            var w = new List<string>(); var ps = new List<MySqlParameter>();
            if (r.ColFecha != null && dtpDesde.Checked) { w.Add(r.ColFecha + " >= @d"); ps.Add(new MySqlParameter("@d", dtpDesde.Value.Date)); }
            if (r.ColFecha != null && dtpHasta.Checked) { w.Add(r.ColFecha + " <= @h"); ps.Add(new MySqlParameter("@h", dtpHasta.Value.Date)); }
            string sql = r.Select + (w.Count > 0 ? " WHERE " + string.Join(" AND ", w) : "") + " " + r.Grupo + " " + r.Orden;
            using var cn = ConexionBD.CrearConexion(); cn.Open();
            using var cmd = new MySqlCommand(sql, cn);
            cmd.Parameters.AddRange(ps.ToArray());
            using var da = new MySqlDataAdapter(cmd);
            var dt = new DataTable(); da.Fill(dt);
            grid.DataSource = dt;
            foreach (DataGridViewColumn c in grid.Columns)
            {
                if (c.ValueType == typeof(DateTime)) c.DefaultCellStyle.Format = "dd/MM/yyyy";
                if (c.HeaderText.Contains("(S/)")) c.DefaultCellStyle.Format = "N2";
            }
            lblListaTitulo.Text = cboReporte.Text;
            string resumen = "Registros: " + dt.Rows.Count;
            if (cboReporte.Text == "Esquila")
            {
                decimal kg = dt.AsEnumerable().Sum(x => x["Peso (kg)"] == DBNull.Value ? 0m : Convert.ToDecimal(x["Peso (kg)"]));
                resumen += $"   ·   Total: {kg:N2} kg ({Math.Round(kg * 2.2046m, 2):N2} lb)";
            }
            else if (cboReporte.Text == "Economía")
            {
                decimal ing = 0, egr = 0;
                foreach (DataRow x in dt.Rows)
                {
                    decimal m = Convert.ToDecimal(x["Monto (S/)"]);
                    if (Convert.ToString(x["Tipo"]) == "Ingreso") ing += m; else egr += m;
                }
                resumen += $"   ·   Ingresos: S/ {ing:N2}   ·   Egresos: S/ {egr:N2}   ·   Saldo: S/ {ing - egr:N2}";
            }
            lblResumen.Text = resumen;
        }
        catch (Exception ex) { MessageBox.Show("Error al generar el reporte:\n" + ex.Message, "SIGCA"); }
    }
}
