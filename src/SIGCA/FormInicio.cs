using System.Data;
using MySqlConnector;
namespace SIGCA;

// El diseño está en FormInicio.Designer.cs. Muestra: información general del fondo, estadísticas del rebaño
// (calculadas con consultas a la base de datos) y las alertas y recordatorios pendientes (tabla alertas).
public partial class FormInicio : Form
{
    public FormInicio()
    {
        InitializeComponent();
        lblSubtitulo.Text = $"Sesión iniciada: {Sesion.Usuario} · {Sesion.Rol}";
        var titulos = new[] { "Total de alpacas registradas", "Hembras muertas o vendidas", "Crías nacidas este año", "Crías fallecidas",
                              "Machos registrados", "Machos activos", "Machos muertos", "Hembras registradas" };
        var rotulos = new[] { lblCardTitulo1, lblCardTitulo2, lblCardTitulo3, lblCardTitulo4, lblCardTitulo5, lblCardTitulo6, lblCardTitulo7, lblCardTitulo8 };
        for (int i = 0; i < rotulos.Length; i++) rotulos[i].Text = titulos[i];
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || DesignMode) return;
        Cargar(false);
        timerRefresco.Start();
    }

    private uint? IdSeleccionado()
    {
        if (grid.CurrentRow == null || !grid.Columns.Contains("Id")) return null;
        var v = grid.CurrentRow.Cells["Id"].Value;
        if (v == null || v == DBNull.Value) return null;
        return Convert.ToUInt32(v);
    }

    // Recalcula todo desde la base de datos. Con silencioso=true (temporizador) no muestra mensajes de error.
    private void Cargar(bool silencioso)
    {
        try
        {
            AlertaService.SincronizarSilencioso();
            using var cn = ConexionBD.CrearConexion(); cn.Open();
            CargarFondo(cn);
            CargarEstadisticas(cn);
            CargarAlertas(cn);
        }
        catch (Exception ex)
        {
            if (!silencioso) MessageBox.Show("No se pudo cargar el inicio:\n" + ex.Message, "SIGCA");
        }
    }

    private static string Valor(MySqlDataReader rd, int i)
        => rd.IsDBNull(i) || string.IsNullOrWhiteSpace(rd.GetString(i)) ? "—" : rd.GetString(i);

    private void CargarFondo(MySqlConnection cn)
    {
        var etiquetas = new[] { lblFondoValor1, lblFondoValor2, lblFondoValor3, lblFondoValor4, lblFondoValor5 };
        using var cmd = new MySqlCommand("SELECT nombre_fondo, campo, comunidad, distrito, nombre_dueno FROM informacion_fondo ORDER BY id_fondo LIMIT 1", cn);
        using var rd = cmd.ExecuteReader();
        if (rd.Read())
        {
            for (int i = 0; i < 5; i++) etiquetas[i].Text = Valor(rd, i);
            btnEditarFondo.Text = "Editar información";
        }
        else
        {
            foreach (var l in etiquetas) l.Text = "No registrado";
            btnEditarFondo.Text = "Registrar información";
        }
    }

    private static long N(object v) => v == DBNull.Value ? 0 : Convert.ToInt64(v);

    private void CargarEstadisticas(MySqlConnection cn)
    {
        const string sqlStats = @"SELECT COUNT(*) AS total,
              COALESCE(SUM(estado='Activa'),0) AS activas,
              COALESCE(SUM(sexo='Hembra'),0) AS hembras,
              COALESCE(SUM(sexo='Hembra' AND estado='Activa'),0) AS hembras_activas,
              COALESCE(SUM(sexo='Hembra' AND estado IN ('Fallecida','Vendida')),0) AS hembras_baja,
              COALESCE(SUM(sexo='Hembra' AND estado='Fallecida'),0) AS hembras_fallecidas,
              COALESCE(SUM(sexo='Hembra' AND estado='Vendida'),0) AS hembras_vendidas,
              COALESCE(SUM(sexo='Macho'),0) AS machos,
              COALESCE(SUM(sexo='Macho' AND estado='Activa'),0) AS machos_activos,
              COALESCE(SUM(sexo='Macho' AND estado='Fallecida'),0) AS machos_muertos
            FROM registro_general";
        using (var cmd = new MySqlCommand(sqlStats, cn))
        using (var rd = cmd.ExecuteReader())
        {
            if (rd.Read())
            {
                lblCardValor1.Text = N(rd.GetValue(0)).ToString();
                lblCardSub1.Text = "Activas: " + N(rd.GetValue(1));
                lblCardValor2.Text = N(rd.GetValue(4)).ToString();
                lblCardSub2.Text = $"Fallecidas: {N(rd.GetValue(5))} · Vendidas: {N(rd.GetValue(6))}";
                lblCardValor5.Text = N(rd.GetValue(7)).ToString();
                lblCardValor6.Text = N(rd.GetValue(8)).ToString();
                lblCardValor7.Text = N(rd.GetValue(9)).ToString();
                lblCardValor8.Text = N(rd.GetValue(2)).ToString();
                lblCardSub8.Text = "Activas: " + N(rd.GetValue(3));
            }
        }
        // Crías nacidas en el año actual: por fecha de nacimiento o por registro de parición.
        using (var cmd = new MySqlCommand(@"SELECT COUNT(*) FROM registro_general g
            WHERE YEAR(g.fecha_nacimiento)=YEAR(CURDATE())
               OR g.id_alpaca IN (SELECT p.id_cria FROM registro_paricion p WHERE YEAR(p.fecha_paricion)=YEAR(CURDATE()))", cn))
        {
            lblCardValor3.Text = N(cmd.ExecuteScalar() ?? 0).ToString();
            lblCardSub3.Text = "Año " + DateTime.Today.Year;
        }
        // Crías fallecidas: animales nacidos en el rebaño (con madre o padre registrado, o registrados como cría en una parición).
        using (var cmd = new MySqlCommand(@"SELECT COUNT(*),
                COALESCE(SUM(YEAR(g.fecha_nacimiento)=YEAR(CURDATE())
                    OR g.id_alpaca IN (SELECT p.id_cria FROM registro_paricion p WHERE YEAR(p.fecha_paricion)=YEAR(CURDATE()))),0)
            FROM registro_general g
            WHERE g.estado='Fallecida'
              AND (g.madre_id IS NOT NULL OR g.padre_id IS NOT NULL OR g.id_alpaca IN (SELECT p.id_cria FROM registro_paricion p))", cn))
        using (var rd = cmd.ExecuteReader())
        {
            if (rd.Read())
            {
                lblCardValor4.Text = N(rd.GetValue(0)).ToString();
                lblCardSub4.Text = "Nacidas este año: " + N(rd.GetValue(1));
            }
        }
    }

    private void CargarAlertas(MySqlConnection cn)
    {
        uint? previo = IdSeleccionado();
        const string sql = @"SELECT a.id_alerta AS `Id`, a.fecha_alerta AS `Fecha`, a.tipo AS `Tipo`, a.titulo AS `Título`, a.descripcion AS `Detalle`
            FROM alertas a WHERE a.estado='Pendiente' ORDER BY a.fecha_alerta, a.id_alerta LIMIT 200";
        using var da = new MySqlDataAdapter(sql, cn);
        var dt = new DataTable();
        da.Fill(dt);
        grid.DataSource = dt;
        if (grid.Columns.Contains("Id")) grid.Columns["Id"]!.Visible = false;
        if (grid.Columns.Contains("Fecha")) { grid.Columns["Fecha"]!.DefaultCellStyle.Format = "dd/MM/yyyy"; grid.Columns["Fecha"]!.FillWeight = 22; }
        if (grid.Columns.Contains("Tipo")) grid.Columns["Tipo"]!.FillWeight = 26;
        if (grid.Columns.Contains("Título")) grid.Columns["Título"]!.FillWeight = 55;
        if (grid.Columns.Contains("Detalle")) grid.Columns["Detalle"]!.FillWeight = 110;
        lblListaTitulo.Text = "Alertas y recordatorios pendientes (" + dt.Rows.Count + ")";
        foreach (DataGridViewRow r in grid.Rows)
        {
            // Las vencidas se muestran en rojo.
            if (r.Cells["Fecha"].Value is DateTime f && f.Date < DateTime.Today) r.DefaultCellStyle.ForeColor = Color.DarkRed;
            if (previo != null && Convert.ToUInt32(r.Cells["Id"].Value) == previo.Value)
            {
                grid.CurrentCell = r.Cells["Tipo"];
                r.Selected = true;
            }
        }
    }

    private void timerRefresco_Tick(object? sender, EventArgs e)
    {
        if (Visible) Cargar(true);
    }

    private void btnActualizar_Click(object? sender, EventArgs e) => Cargar(false);

    private void btnEditarFondo_Click(object? sender, EventArgs e)
    {
        using var dlg = new FormFondoEditar(FormFondoEditar.IdExistente());
        if (dlg.ShowDialog(this) == DialogResult.OK) Cargar(false);
    }

    private void btnNuevoRec_Click(object? sender, EventArgs e)
    {
        using var dlg = new FormRecordatorioEditar(null);
        if (dlg.ShowDialog(this) == DialogResult.OK) Cargar(false);
    }

    private void CambiarEstado(string estado)
    {
        var id = IdSeleccionado();
        if (id == null) { MessageBox.Show("Selecciona una alerta de la lista.", "SIGCA"); return; }
        try
        {
            AlertaService.CambiarEstado(id.Value, estado);
            Cargar(false);
        }
        catch (Exception ex) { MessageBox.Show("No se pudo actualizar la alerta:\n" + ex.Message, "SIGCA"); }
    }

    private void btnAtendida_Click(object? sender, EventArgs e) => CambiarEstado("Atendida");
    private void btnDescartar_Click(object? sender, EventArgs e) => CambiarEstado("Descartada");
}
