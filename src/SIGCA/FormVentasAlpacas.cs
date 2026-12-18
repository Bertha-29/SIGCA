using System.Data;
using MySqlConnector;

namespace SIGCA;

// El diseño (filtros y botones) está en FormVentasAlpacas.Designer.cs y se edita con el diseñador de Visual Studio.
public partial class FormVentasAlpacas : FormModuloBase
{
    public FormVentasAlpacas()
    {
        InitializeComponent();
        Tabla = "movimientos_economicos"; ClavePrimaria = "id_movimiento"; TituloImpresion = "Ventas de alpacas";
    }

    protected override string ConsultaSql(List<MySqlParameter> p)
    {
        var w = new List<string>();
        if (txtAnimal.Text.Trim().Length > 0) { w.Add("(g.arete LIKE @f0 OR g.nombre LIKE @f0)"); p.Add(new MySqlParameter("@f0", "%" + txtAnimal.Text.Trim() + "%")); }
        if (cboModalidad.SelectedIndex > 0) { w.Add("va.modalidad=@f1"); p.Add(new MySqlParameter("@f1", cboModalidad.Text)); }
        if (dtpPeriodoDesde.Checked) { w.Add("m.fecha >= @f2a"); p.Add(new MySqlParameter("@f2a", dtpPeriodoDesde.Value.Date)); }
        if (dtpPeriodoHasta.Checked) { w.Add("m.fecha <= @f2b"); p.Add(new MySqlParameter("@f2b", dtpPeriodoHasta.Value.Date)); }
        return "SELECT m.id_movimiento AS `Id`, m.fecha AS `Fecha`, g.arete AS `Arete`, g.nombre AS `Nombre`, va.modalidad AS `Modalidad`, va.peso_kg AS `Peso (kg)`, m.monto AS `Monto (S/)`, m.descripcion AS `Descripción` FROM ventas_alpacas va JOIN movimientos_economicos m ON m.id_movimiento=va.id_movimiento JOIN registro_general g ON g.id_alpaca=va.id_alpaca" + (w.Count > 0 ? " WHERE " + string.Join(" AND ", w) : "") + " ORDER BY m.fecha DESC, m.id_movimiento DESC";
    }

    protected override void LimpiarFiltros()
    {
        txtAnimal.Clear();
        cboModalidad.SelectedIndex = 0;
        dtpPeriodoDesde.Checked = false; dtpPeriodoHasta.Checked = false;
    }



    private void btnBuscar_Click(object? sender, EventArgs e) => Cargar();

    private void btnMostrarTodos_Click(object? sender, EventArgs e)
    {
        LimpiarFiltros();
        Cargar();
    }

    // Reutiliza el formulario de Economía (movimiento + venta en una sola transacción), con la categoría ya elegida.
    protected override Form? CrearEditor(uint? id)
    {
        var f = new FormEconomiaEditar(id);
        if (id == null) f.CategoriaInicial = "Venta de alpaca";
        return f;
    }

    protected override string ResumenExtra()
    {
        decimal total = 0;
        foreach (DataRow r in Datos.Rows) if (r["Monto (S/)"] != DBNull.Value) total += Convert.ToDecimal(r["Monto (S/)"]);
        return $"   ·   Total vendido: S/ {total:N2}";
    }

    protected override void AjustarGrid()
    {
        Pesos(("Id", 35), ("Fecha", 80), ("Arete", 70), ("Nombre", 110), ("Modalidad", 80), ("Peso (kg)", 70), ("Monto (S/)", 80), ("Descripción", 150));
        if (grid.Columns.Contains("Monto (S/)")) grid.Columns["Monto (S/)"]!.DefaultCellStyle.Format = "N2";
    }

    // La venta se elimina junto con su movimiento (RN09); si era venta de alpaca, la alpaca vuelve a Activa.
    protected override void Eliminar(uint id)
    {
        if (MessageBox.Show("¿Eliminar esta venta y su movimiento económico?", "Confirmar",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try
        {
            using var cn = ConexionBD.CrearConexion(); cn.Open();
            using var tx = cn.BeginTransaction();
            void Ejecutar(string sql)
            {
                using var c = new MySqlCommand(sql, cn, tx);
                c.Parameters.AddWithValue("@id", id);
                c.ExecuteNonQuery();
            }
            Ejecutar("UPDATE registro_general SET estado='Activa' WHERE estado='Vendida' AND id_alpaca IN (SELECT id_alpaca FROM ventas_alpacas WHERE id_movimiento=@id)");
            Ejecutar("DELETE FROM ventas_alpacas WHERE id_movimiento=@id");
            Ejecutar("DELETE FROM ventas_fibra WHERE id_movimiento=@id");
            Ejecutar("DELETE FROM movimientos_economicos WHERE id_movimiento=@id");
            tx.Commit();
            Cargar();
        }
        catch (Exception ex) { MessageBox.Show("No se pudo eliminar.\n" + ex.Message, "SIGCA"); }
    }
}
