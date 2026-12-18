using System.ComponentModel;
using System.Data;
using System.Globalization;
using MySqlConnector;
namespace SIGCA;

// Formulario base de edición (alta/modificación). El diseño está en FormEditarBase.Designer.cs;
// cada tabla tiene su propio formulario con su diseñador, que hereda este y registra sus campos.
public partial class FormEditarBase : Form
{
    protected enum Tipo { Texto, Entero, Decimal }
    protected sealed record Campo(string Col, Control Ctl, string Etiqueta, bool Obligatorio, Tipo Tipo);

    protected string Tabla = "";
    protected string Clave = "";
    protected uint? IdRegistro;
    protected DataRow? FilaActual;
    protected string MensajeDuplicado = "Ya existe un registro con ese valor único.";
    protected readonly List<Campo> Campos = new();

    public FormEditarBase()
    {
        InitializeComponent();
    }

    protected void Registrar(string col, Control ctl, string etiqueta, bool obligatorio = false, Tipo tipo = Tipo.Texto)
        => Campos.Add(new Campo(col, ctl, etiqueta, obligatorio, tipo));

    // ---- Puntos de extensión ----
    protected virtual void CargarListas(MySqlConnection cn) { }
    protected virtual void AlCargar() { }
    protected virtual string? Validar() => null;
    protected virtual void AjustarValores(List<(string Col, object Valor)> valores) { }
    protected virtual void DespuesDeGuardar(MySqlConnection cn, MySqlTransaction tx, uint id, bool nuevo) { }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode) return;
        try
        {
            using var cn = ConexionBD.CrearConexion(); cn.Open();
            CargarListas(cn);
            if (IdRegistro != null) CargarFila(cn);
            AlCargar();
        }
        catch (Exception ex) { MessageBox.Show("No se pudo preparar el formulario:\n" + ex.Message, "SIGCA"); }
    }

    private void CargarFila(MySqlConnection cn)
    {
        using var da = new MySqlDataAdapter($"SELECT * FROM `{Tabla}` WHERE `{Clave}`=@id", cn);
        da.SelectCommand!.Parameters.AddWithValue("@id", IdRegistro!.Value);
        var dt = new DataTable(); da.Fill(dt);
        if (dt.Rows.Count == 0) throw new Exception("No se encontró el registro.");
        FilaActual = dt.Rows[0];
        foreach (var c in Campos)
            if (dt.Columns.Contains(c.Col)) Escribir(c.Ctl, FilaActual[c.Col]);
    }

    protected static void Escribir(Control ctl, object v)
    {
        switch (ctl)
        {
            case TextBox tb:
                tb.Text = v == DBNull.Value ? "" : Convert.ToString(v, CultureInfo.InvariantCulture) ?? "";
                break;
            case ComboBox cb:
                string? txt = v == DBNull.Value ? null : Convert.ToString(v, CultureInfo.InvariantCulture);
                cb.SelectedIndex = -1;
                foreach (var item in cb.Items)
                {
                    string? id = item is Opcion o ? o.Id : item.ToString();
                    if (id != null && txt != null && id.Equals(txt, StringComparison.OrdinalIgnoreCase)) { cb.SelectedItem = item; break; }
                }
                if (cb.SelectedIndex < 0 && txt == null && cb.Items.Count > 0 && cb.Items[0] is Opcion { Id: null } or "") cb.SelectedIndex = 0;
                break;
            case DateTimePicker dp:
                DateTime? d = null;
                if (v is DateTime dt) d = dt;
                else if (v is DateOnly dd) d = dd.ToDateTime(TimeOnly.MinValue);
                if (d != null && d.Value.Year >= 1753) { dp.Value = d.Value; if (dp.ShowCheckBox) dp.Checked = true; }
                else if (dp.ShowCheckBox) dp.Checked = false;
                break;
            case CheckBox ch:
                ch.Checked = v != DBNull.Value && Convert.ToInt32(v) != 0;
                break;
        }
    }

    private static object Leer(Campo c, List<string> errores)
    {
        switch (c.Ctl)
        {
            case TextBox tb:
            {
                string t = tb.Text.Trim();
                if (t.Length == 0) return DBNull.Value;
                if (c.Tipo == Tipo.Entero)
                {
                    if (!long.TryParse(t, NumberStyles.Integer, CultureInfo.InvariantCulture, out var l))
                    { errores.Add(c.Etiqueta + " debe ser un número entero."); return DBNull.Value; }
                    return l;
                }
                if (c.Tipo == Tipo.Decimal)
                {
                    if (!decimal.TryParse(t.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out var m))
                    { errores.Add(c.Etiqueta + " debe ser un número."); return DBNull.Value; }
                    return m;
                }
                return t;
            }
            case ComboBox cb:
            {
                object? sel = cb.SelectedItem;
                if (sel == null && cb.Text.Trim().Length > 0)
                {
                    sel = cb.Items.Cast<object>().FirstOrDefault(i => string.Equals(i.ToString(), cb.Text.Trim(), StringComparison.OrdinalIgnoreCase));
                    if (sel == null) { errores.Add(c.Etiqueta + ": elige un valor de la lista."); return DBNull.Value; }
                }
                if (sel == null) return DBNull.Value;
                string? s = sel is Opcion o ? o.Id : sel.ToString();
                return string.IsNullOrEmpty(s) ? DBNull.Value : s;
            }
            case DateTimePicker dp:
                if (dp.ShowCheckBox && !dp.Checked) return DBNull.Value;
                return dp.Value.Date;
            case CheckBox ch:
                return ch.Checked ? 1 : 0;
        }
        return DBNull.Value;
    }

    private void btnCancelar_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private void btnGuardar_Click(object? sender, EventArgs e)
    {
        var faltan = new List<string>(); var errores = new List<string>();
        var valores = new List<(string Col, object Valor)>();
        foreach (var c in Campos)
        {
            var v = Leer(c, errores);
            if (c.Obligatorio && v == DBNull.Value) faltan.Add(c.Etiqueta);
            valores.Add((c.Col, v));
        }
        if (faltan.Count > 0)
        { MessageBox.Show("Completa los campos obligatorios (*):\n- " + string.Join("\n- ", faltan), "SIGCA"); return; }
        if (errores.Count > 0)
        { MessageBox.Show(string.Join("\n", errores), "SIGCA"); return; }
        string? problema = Validar();
        if (problema != null) { MessageBox.Show(problema, "SIGCA"); return; }
        AjustarValores(valores);
        try
        {
            using var cn = ConexionBD.CrearConexion(); cn.Open();
            using var tx = cn.BeginTransaction();
            uint id;
            if (IdRegistro == null)
            {
                var con = valores.Where(v => v.Valor != DBNull.Value).ToList();
                string sql = $"INSERT INTO `{Tabla}` ({string.Join(",", con.Select(v => $"`{v.Col}`"))}) VALUES ({string.Join(",", con.Select((v, i) => "@p" + i))})";
                using var cmd = new MySqlCommand(sql, cn, tx);
                for (int i = 0; i < con.Count; i++) cmd.Parameters.AddWithValue("@p" + i, con[i].Valor);
                cmd.ExecuteNonQuery();
                id = (uint)cmd.LastInsertedId;
            }
            else
            {
                id = IdRegistro.Value;
                string set = string.Join(",", valores.Select((v, i) => $"`{v.Col}`=@p{i}"));
                using var cmd = new MySqlCommand($"UPDATE `{Tabla}` SET {set} WHERE `{Clave}`=@id", cn, tx);
                for (int i = 0; i < valores.Count; i++) cmd.Parameters.AddWithValue("@p" + i, valores[i].Valor);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            DespuesDeGuardar(cn, tx, id, IdRegistro == null);
            tx.Commit();
            AlertaService.SincronizarSilencioso();
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (MySqlException ex) when (ex.Number == 1062) { MessageBox.Show(MensajeDuplicado, "SIGCA"); }
        catch (MySqlException ex) when (ex.Number == 1452) { MessageBox.Show("Alguno de los datos elegidos no existe o no es válido.", "SIGCA"); }
        catch (Exception ex) { MessageBox.Show("No se pudo guardar.\n" + ex.Message, "SIGCA"); }
    }
}
