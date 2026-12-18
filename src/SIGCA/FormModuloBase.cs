using System.ComponentModel;
using System.Data;
using MySqlConnector;
namespace SIGCA;

// Formulario base de los módulos (Registro General, Empadres, etc.).
// El diseño está en FormModuloBase.Designer.cs; cada módulo hereda este diseño y agrega sus filtros en su propio diseñador.
public partial class FormModuloBase : Form
{
    protected DataTable Datos = new();
    protected string Tabla = "";
    protected string ClavePrimaria = "";
    protected string TituloImpresion = "Listado";

    public FormModuloBase()
    {
        InitializeComponent();
    }

    // ---- Puntos de extensión ----
    protected virtual string ConsultaSql(List<MySqlParameter> parametros) => "";
    protected virtual Form? CrearEditor(uint? id) => null;
    protected virtual void LimpiarFiltros() { }
    protected virtual void AjustarGrid() { }
    protected virtual string ResumenExtra() => "";
    protected virtual void AntesDeCargar() { }
    protected virtual void AlReportes()
    {
        using var f = new FormReportes();
        f.ShowDialog(this);
    }
    protected virtual string? PuedeEliminar(uint id) => null;
    protected virtual void Eliminar(uint id)
    {
        string? bloqueo = PuedeEliminar(id);
        if (bloqueo != null) { MessageBox.Show(bloqueo, "SIGCA"); return; }
        if (MessageBox.Show("¿Seguro que deseas eliminar este registro?", "Confirmar",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try
        {
            using var cn = ConexionBD.CrearConexion(); cn.Open();
            using var cmd = new MySqlCommand($"DELETE FROM `{Tabla}` WHERE `{ClavePrimaria}`=@id", cn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            AlertaService.SincronizarSilencioso();
            Cargar();
        }
        catch (MySqlException ex) when (ex.Number == 1451)
        {
            MessageBox.Show("No se puede eliminar: el registro tiene información asociada. Cambia su estado en lugar de eliminarlo.", "SIGCA");
        }
        catch (Exception ex) { MessageBox.Show("No se pudo eliminar.\n" + ex.Message, "SIGCA"); }
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode) return;
        ActualizarReloj();
        timerReloj.Start();
        Cargar();
    }

    protected uint? IdSeleccionado()
    {
        if (grid.CurrentRow == null || !grid.Columns.Contains("Id")) return null;
        var v = grid.CurrentRow.Cells["Id"].Value;
        if (v == null || v == DBNull.Value) return null;
        return Convert.ToUInt32(v);
    }

    protected void Cargar()
    {
        try
        {
            AntesDeCargar();
            var ps = new List<MySqlParameter>();
            string sql = ConsultaSql(ps);
            if (sql.Length == 0) return;
            using var cn = ConexionBD.CrearConexion(); cn.Open();
            using var cmd = new MySqlCommand(sql, cn);
            cmd.Parameters.AddRange(ps.ToArray());
            using var da = new MySqlDataAdapter(cmd);
            var dt = new DataTable();
            da.Fill(dt);
            Datos = dt;
            grid.DataSource = dt;
            foreach (DataGridViewColumn c in grid.Columns)
                if (c.ValueType == typeof(DateTime)) c.DefaultCellStyle.Format = "dd/MM/yyyy";
            AjustarGrid();
            lblTotal.Text = "Total de registros: " + dt.Rows.Count + ResumenExtra();
        }
        catch (Exception ex) { MessageBox.Show("No se pudo cargar la información:\n" + ex.Message, "SIGCA"); }
    }

    // Ajusta el ancho relativo de las columnas: Pesos(("Id", 40), ("Nombre", 120)).
    protected void Pesos(params (string Columna, float Peso)[] pesos)
    {
        foreach (var (col, peso) in pesos)
            if (grid.Columns.Contains(col)) grid.Columns[col]!.FillWeight = peso;
    }

    private void ActualizarReloj()
    {
        lblFecha.Text = "Fecha: " + DateTime.Now.ToString("dd/MM/yyyy");
        lblHora.Text = "Hora: " + DateTime.Now.ToString("HH:mm:ss");
    }

    private void timerReloj_Tick(object? sender, EventArgs e) => ActualizarReloj();

    private void btnNuevo_Click(object? sender, EventArgs e)
    {
        using var dlg = CrearEditor(null);
        if (dlg != null && dlg.ShowDialog(this) == DialogResult.OK) Cargar();
    }

    private void btnEditar_Click(object? sender, EventArgs e)
    {
        var id = IdSeleccionado();
        if (id == null) { MessageBox.Show("Selecciona un registro de la lista.", "SIGCA"); return; }
        using var dlg = CrearEditor(id);
        if (dlg != null && dlg.ShowDialog(this) == DialogResult.OK) Cargar();
    }

    private void btnEliminar_Click(object? sender, EventArgs e)
    {
        var id = IdSeleccionado();
        if (id == null) { MessageBox.Show("Selecciona un registro de la lista.", "SIGCA"); return; }
        Eliminar(id.Value);
    }

    private void btnImprimir_Click(object? sender, EventArgs e) => Impresion.Imprimir(this, TituloImpresion, grid);

    private void btnReportes_Click(object? sender, EventArgs e) => AlReportes();

    private void grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) btnEditar_Click(sender, e);
    }
}
