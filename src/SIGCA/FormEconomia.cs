using System.Data;
using MySqlConnector;

namespace SIGCA;

// El diseño (filtros y botones) está en FormEconomia.Designer.cs y se edita con el diseñador de Visual Studio.
public partial class FormEconomia : FormModuloBase
{
    public FormEconomia()
    {
        InitializeComponent();
        Tabla = "movimientos_economicos"; ClavePrimaria = "id_movimiento"; TituloImpresion = "Registro de economía";
    }

    protected override string ConsultaSql(List<MySqlParameter> p)
    {
        var w = new List<string>();
        if (txtTexto.Text.Trim().Length > 0) { w.Add("m.descripcion LIKE @f0"); p.Add(new MySqlParameter("@f0", "%" + txtTexto.Text.Trim() + "%")); }
        if (cboTipo.SelectedIndex > 0) { w.Add("m.tipo=@f1"); p.Add(new MySqlParameter("@f1", cboTipo.Text)); }
        if (cboCategoria.SelectedIndex > 0) { w.Add("m.categoria=@f2"); p.Add(new MySqlParameter("@f2", cboCategoria.Text)); }
        if (dtpPeriodoDesde.Checked) { w.Add("m.fecha >= @f3a"); p.Add(new MySqlParameter("@f3a", dtpPeriodoDesde.Value.Date)); }
        if (dtpPeriodoHasta.Checked) { w.Add("m.fecha <= @f3b"); p.Add(new MySqlParameter("@f3b", dtpPeriodoHasta.Value.Date)); }
        return "SELECT m.id_movimiento AS `Id`, m.fecha AS `Fecha`, m.tipo AS `Tipo`, m.categoria AS `Categoría`, m.monto AS `Monto (S/)`, CASE WHEN va.id_venta IS NOT NULL THEN CONCAT(COALESCE(g.arete, '(sin arete)'), ' · ', va.modalidad) WHEN vf.id_venta_fibra IS NOT NULL THEN CONCAT(vf.cantidad_kg, ' kg / ', vf.cantidad_libras, ' lb') ELSE '' END AS `Detalle de venta`, m.descripcion AS `Descripción` FROM movimientos_economicos m LEFT JOIN ventas_alpacas va ON va.id_movimiento=m.id_movimiento LEFT JOIN registro_general g ON g.id_alpaca=va.id_alpaca LEFT JOIN ventas_fibra vf ON vf.id_movimiento=m.id_movimiento" + (w.Count > 0 ? " WHERE " + string.Join(" AND ", w) : "") + " ORDER BY m.fecha DESC, m.id_movimiento DESC";
    }

    protected override void LimpiarFiltros()
    {
        txtTexto.Clear();
        cboTipo.SelectedIndex = 0;
        cboCategoria.SelectedIndex = 0;
        dtpPeriodoDesde.Checked = false; dtpPeriodoHasta.Checked = false;
    }


    protected override Form? CrearEditor(uint? id) => new FormEconomiaEditar(id);

    private void btnBuscar_Click(object? sender, EventArgs e) => Cargar();

    private void btnMostrarTodos_Click(object? sender, EventArgs e)
    {
        LimpiarFiltros();
        Cargar();
    }

    protected override void AjustarGrid()
    {
        Pesos(("Id", 35), ("Fecha", 80), ("Tipo", 65), ("Categoría", 110), ("Monto (S/)", 80), ("Detalle de venta", 150), ("Descripción", 160));
        if (grid.Columns.Contains("Monto (S/)")) grid.Columns["Monto (S/)"]!.DefaultCellStyle.Format = "N2";
    }

    protected override string ResumenExtra()
    {
        decimal ing = 0, egr = 0;
        foreach (DataRow r in Datos.Rows)
        {
            decimal m = r["Monto (S/)"] == DBNull.Value ? 0 : Convert.ToDecimal(r["Monto (S/)"]);
            if (Convert.ToString(r["Tipo"]) == "Ingreso") ing += m; else egr += m;
        }
        return $"   ·   Ingresos: S/ {ing:N2}   ·   Egresos: S/ {egr:N2}   ·   Saldo: S/ {ing - egr:N2}";
    }

    // La venta se elimina junto con su movimiento (RN09); si era venta de alpaca, la alpaca vuelve a Activa.
    protected override void Eliminar(uint id)
    {
        if (MessageBox.Show("¿Eliminar este movimiento? Si es una venta, también se elimina su detalle.", "Confirmar",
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
