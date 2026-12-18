using System.Globalization;
using MySqlConnector;

namespace SIGCA;

// El diseño (campos y etiquetas) está en FormSanidadEditar.Designer.cs y se edita con el diseñador de Visual Studio.
public partial class FormSanidadEditar : FormEditarBase
{
    public FormSanidadEditar(uint? id)
    {
        InitializeComponent();
        IdRegistro = id; Tabla = "registro_sanidad"; Clave = "id_atencion";
        MensajeDuplicado = "Ya existe un registro con ese valor único.";
        if (id != null) { Text = "SIGCA - Editar atención sanitaria"; lblTituloEdicion.Text = "Editar atención sanitaria"; }
        Registrar("fecha", dtpFecha, "Fecha de atención", true);
        Registrar("tipo_atencion", cboTipo, "Tipo de atención", true);
        Registrar("motivo", txtMotivo, "Motivo o diagnóstico", true);
        Registrar("producto_medicamento", txtProducto, "Producto o medicamento", false);
        Registrar("responsable", txtResponsable, "Responsable", false);
        Registrar("observacion", txtObservacion, "Observaciones", false);
    }


    private readonly List<Opcion> todas = new();
    private readonly HashSet<string> marcadas = new();
    private bool llenando;

    protected override void CargarListas(MySqlConnection cn)
    {
        todas.AddRange(Listas.Alpacas(cn));
        if (IdRegistro != null)
        {
            using var cmd = new MySqlCommand("SELECT id_alpaca FROM detalles_sanitarios WHERE id_atencion=@id", cn);
            cmd.Parameters.AddWithValue("@id", IdRegistro.Value);
            using var rd = cmd.ExecuteReader();
            while (rd.Read()) marcadas.Add(Convert.ToString(rd.GetValue(0))!);
        }
        Filtrar();
    }

    private void Filtrar()
    {
        llenando = true;
        clbAlpacas.BeginUpdate();
        clbAlpacas.Items.Clear();
        string f = txtFiltro.Text.Trim();
        foreach (var o in todas)
            if (f.Length == 0 || o.Texto.Contains(f, StringComparison.OrdinalIgnoreCase))
                clbAlpacas.Items.Add(o, marcadas.Contains(o.Id!));
        clbAlpacas.EndUpdate();
        llenando = false;
        lblCuenta.Text = "Seleccionadas: " + marcadas.Count;
    }

    private void txtFiltro_TextChanged(object? sender, EventArgs e) => Filtrar();

    private void clbAlpacas_ItemCheck(object? sender, ItemCheckEventArgs e)
    {
        if (llenando || e.Index < 0) return;
        var o = (Opcion)clbAlpacas.Items[e.Index];
        if (e.NewValue == CheckState.Checked) marcadas.Add(o.Id!); else marcadas.Remove(o.Id!);
        lblCuenta.Text = "Seleccionadas: " + marcadas.Count;
    }

    protected override string? Validar()
    {
        if (marcadas.Count == 0) return "Selecciona al menos una alpaca atendida.";
        if (cboTipo.Text == "Individual" && marcadas.Count != 1) return "Una atención individual debe tener exactamente una alpaca.";
        return null;
    }

    protected override void DespuesDeGuardar(MySqlConnection cn, MySqlTransaction tx, uint id, bool nuevo)
    {
        using (var del = new MySqlCommand("DELETE FROM detalles_sanitarios WHERE id_atencion=@id", cn, tx))
        {
            del.Parameters.AddWithValue("@id", id);
            del.ExecuteNonQuery();
        }
        foreach (var a in marcadas)
        {
            using var ins = new MySqlCommand("INSERT INTO detalles_sanitarios (id_atencion, id_alpaca) VALUES (@a, @b)", cn, tx);
            ins.Parameters.AddWithValue("@a", id);
            ins.Parameters.AddWithValue("@b", a);
            ins.ExecuteNonQuery();
        }
    }
}
