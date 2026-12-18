using System.Data;
using MySqlConnector;

namespace SIGCA;

// El diseño (filtros y botones) está en FormVentasFibra.Designer.cs y se edita con el diseñador de Visual Studio.
public partial class FormVentasFibra : FormModuloBase
{
    public FormVentasFibra()
    {
        InitializeComponent();
        Tabla = "movimientos_economicos"; ClavePrimaria = "id_movimiento"; TituloImpresion = "Ventas de fibra";
    }

    protected override string ConsultaSql(List<MySqlParameter> p)
    {
        var w = new List<string>();
        if (txtTexto.Text.Trim().Length > 0) { w.Add("m.descripcion LIKE @f0"); p.Add(new MySqlParameter("@f0", "%" + txtTexto.Text.Trim() + "%")); }
        if (dtpPeriodoDesde.Checked) { w.Add("m.fecha >= @f1a"); p.Add(new MySqlParameter("@f1a", dtpPeriodoDesde.Value.Date)); }
        if (dtpPeriodoHasta.Checked) { w.Add("m.fecha <= @f1b"); p.Add(new MySqlParameter("@f1b", dtpPeriodoHasta.Value.Date)); }
        return "SELECT m.id_movimiento AS `Id`, m.fecha AS `Fecha`, vf.cantidad_kg AS `Cantidad (kg)`, vf.cantidad_libras AS `Cantidad (lb)`, m.monto AS `Monto (S/)`, m.descripcion AS `Descripción` FROM ventas_fibra vf JOIN movimientos_economicos m ON m.id_movimiento=vf.id_movimiento" + (w.Count > 0 ? " WHERE " + string.Join(" AND ", w) : "") + " ORDER BY m.fecha DESC, m.id_movimiento DESC";
    }

    protected override void LimpiarFiltros()
    {
        txtTexto.Clear();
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
        if (id == null) f.CategoriaInicial = "Venta de fibra";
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
        Pesos(("Id", 35), ("Fecha", 80), ("Cantidad (kg)", 90), ("Cantidad (lb)", 90), ("Monto (S/)", 80), ("Descripción", 180));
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
