using System.Globalization;
using MySqlConnector;

namespace SIGCA;

// El diseño (campos y etiquetas) está en FormEconomiaEditar.Designer.cs y se edita con el diseñador de Visual Studio.
public partial class FormEconomiaEditar : FormEditarBase
{
    public FormEconomiaEditar(uint? id)
    {
        InitializeComponent();
        IdRegistro = id; Tabla = "movimientos_economicos"; Clave = "id_movimiento";
        MensajeDuplicado = "Ya existe un registro con ese valor único.";
        if (id != null) { Text = "SIGCA - Editar movimiento económico"; lblTituloEdicion.Text = "Editar movimiento económico"; }
        Registrar("fecha", dtpFecha, "Fecha del movimiento", true);
        Registrar("tipo", cboTipo, "Tipo", true);
        Registrar("categoria", cboCategoria, "Categoría", true);
        Registrar("monto", txtMonto, "Monto (S/)", true, tipo: Tipo.Decimal);
        Registrar("descripcion", txtDescripcion, "Descripción", false);
    }


    public string? CategoriaInicial { get; set; }

    private uint? alpacaVentaPrevia;

    private static bool Dec(string t, out decimal d)
        => decimal.TryParse(t.Trim().Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out d);

    private void cboCategoria_SelectedIndexChanged(object? sender, EventArgs e)
    {
        pnlVentaAlpaca.Visible = cboCategoria.Text == "Venta de alpaca";
        pnlVentaFibra.Visible = cboCategoria.Text == "Venta de fibra";
    }

    private void txtKg_TextChanged(object? sender, EventArgs e)
    {
        // RN08: 1 kg = 2,2046 lb.
        txtLibras.Text = Dec(txtKg.Text, out var kg) ? Math.Round(kg * 2.2046m, 2).ToString("0.00", CultureInfo.InvariantCulture) : "";
    }

    protected override void CargarListas(MySqlConnection cn)
    {
        Listas.Llenar(cboVentaAlpaca, Listas.Alpacas(cn, null, null, true), true);
    }

    protected override void AlCargar()
    {
        // Desde los módulos Ventas Alpacas / Ventas Fibra se abre con el tipo y la categoría ya elegidos.
        if (IdRegistro == null && CategoriaInicial != null) { Escribir(cboTipo, "Ingreso"); Escribir(cboCategoria, CategoriaInicial); }
        cboCategoria_SelectedIndexChanged(null, EventArgs.Empty);
        if (IdRegistro == null) return;
        string? idA = null, modalidad = null; object? peso = null; object? kg = null;
        using var cn = ConexionBD.CrearConexion(); cn.Open();
        using (var cmd = new MySqlCommand("SELECT id_alpaca, modalidad, peso_kg FROM ventas_alpacas WHERE id_movimiento=@m", cn))
        {
            cmd.Parameters.AddWithValue("@m", IdRegistro.Value);
            using var rd = cmd.ExecuteReader();
            if (rd.Read()) { idA = Convert.ToString(rd.GetValue(0)); modalidad = rd.GetString(1); peso = rd.GetValue(2); }
        }
        using (var cmd = new MySqlCommand("SELECT cantidad_kg FROM ventas_fibra WHERE id_movimiento=@m", cn))
        {
            cmd.Parameters.AddWithValue("@m", IdRegistro.Value);
            kg = cmd.ExecuteScalar();
        }
        if (idA != null)
        {
            alpacaVentaPrevia = Convert.ToUInt32(idA);
            if (!cboVentaAlpaca.Items.Cast<Opcion>().Any(o => o.Id == idA))
            {
                var actual = Listas.Alpacas(cn).FirstOrDefault(o => o.Id == idA);
                if (actual != null) cboVentaAlpaca.Items.Add(actual);
            }
            Escribir(cboVentaAlpaca, idA);
            Escribir(cboModalidad, modalidad ?? "");
            Escribir(txtPesoVenta, peso ?? DBNull.Value);
        }
        if (kg != null && kg != DBNull.Value) Escribir(txtKg, kg);
    }

    protected override string? Validar()
    {
        string cat = cboCategoria.Text, tipo = cboTipo.Text;
        if (!Dec(txtMonto.Text, out var monto) || monto <= 0) return "El monto debe ser un número mayor que cero.";
        if (cat.StartsWith("Venta") && tipo != "Ingreso") return "Una venta debe registrarse como Ingreso.";
        if ((cat == "Medicamento" || cat == "Compra de alpaca") && tipo != "Egreso") return "Esta categoría debe registrarse como Egreso.";
        if (cat == "Venta de alpaca")
        {
            if (cboVentaAlpaca.SelectedItem is not Opcion { Id: not null }) return "Elige la alpaca vendida.";
            if (cboModalidad.Text.Length == 0) return "Elige la modalidad de la venta (Parado o Para carne).";
            bool hayPeso = Dec(txtPesoVenta.Text, out var p);
            if (cboModalidad.Text == "Para carne" && (!hayPeso || p <= 0)) return "En una venta para carne debes anotar el peso del animal.";
            if (txtPesoVenta.Text.Trim().Length > 0 && !hayPeso) return "El peso del animal debe ser un número.";
        }
        if (cat == "Venta de fibra" && (!Dec(txtKg.Text, out var k) || k <= 0)) return "Anota la cantidad de fibra vendida en kg.";
        return null;
    }

    private static void Ejecutar(MySqlConnection cn, MySqlTransaction tx, string sql, params (string, object)[] ps)
    {
        using var c = new MySqlCommand(sql, cn, tx);
        foreach (var (n, v) in ps) c.Parameters.AddWithValue(n, v);
        c.ExecuteNonQuery();
    }

    protected override void DespuesDeGuardar(MySqlConnection cn, MySqlTransaction tx, uint id, bool nuevo)
    {
        // RN09: la venta es un detalle del movimiento; el monto vive solo en el movimiento.
        Ejecutar(cn, tx, "DELETE FROM ventas_alpacas WHERE id_movimiento=@m", ("@m", id));
        Ejecutar(cn, tx, "DELETE FROM ventas_fibra WHERE id_movimiento=@m", ("@m", id));
        string cat = cboCategoria.Text;
        uint? nueva = null;
        if (cat == "Venta de alpaca")
        {
            nueva = Convert.ToUInt32(((Opcion)cboVentaAlpaca.SelectedItem!).Id);
            object peso = Dec(txtPesoVenta.Text, out var p) ? (object)p : DBNull.Value;
            Ejecutar(cn, tx, "INSERT INTO ventas_alpacas (id_movimiento, id_alpaca, modalidad, peso_kg) VALUES (@m, @a, @mo, @p)",
                ("@m", id), ("@a", nueva.Value), ("@mo", cboModalidad.Text), ("@p", peso));
            // RN10: al vender una alpaca, su estado cambia a Vendida.
            Ejecutar(cn, tx, "UPDATE registro_general SET estado='Vendida' WHERE id_alpaca=@a", ("@a", nueva.Value));
        }
        if (alpacaVentaPrevia != null && alpacaVentaPrevia != nueva)
            Ejecutar(cn, tx, "UPDATE registro_general SET estado='Activa' WHERE id_alpaca=@a AND estado='Vendida'", ("@a", alpacaVentaPrevia.Value));
        if (cat == "Venta de fibra")
        {
            Dec(txtKg.Text, out var kg);
            Ejecutar(cn, tx, "INSERT INTO ventas_fibra (id_movimiento, cantidad_kg, cantidad_libras) VALUES (@m, @k, @l)",
                ("@m", id), ("@k", kg), ("@l", Math.Round(kg * 2.2046m, 2)));
        }
    }
}
