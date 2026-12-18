using System.Globalization;
using MySqlConnector;

namespace SIGCA;

// El diseño (campos y etiquetas) está en FormEsquilaEditar.Designer.cs y se edita con el diseñador de Visual Studio.
public partial class FormEsquilaEditar : FormEditarBase
{
    public FormEsquilaEditar(uint? id)
    {
        InitializeComponent();
        IdRegistro = id; Tabla = "registro_esquila"; Clave = "id_esquila";
        MensajeDuplicado = "Ya existe un registro con ese valor único.";
        if (id != null) { Text = "SIGCA - Editar esquila"; lblTituloEdicion.Text = "Editar esquila"; }
        Registrar("id_alpaca", cboAlpaca, "Alpaca (arete)", true);
        Registrar("fecha_esquila", dtpFecha, "Fecha de esquila", true);
        Registrar("peso_kg", txtPeso, "Peso del vellón (kg)", true, tipo: Tipo.Decimal);
        Registrar("calidad", cboCalidad, "Calidad", true);
        Registrar("observacion", txtObservacion, "Observación", false);
        cboCalidad.SelectedIndex = 3;
    }


    protected override void CargarListas(MySqlConnection cn)
    {
        Listas.Llenar(cboAlpaca, Listas.Alpacas(cn), false);
    }

    private void txtPeso_TextChanged(object? sender, EventArgs e)
    {
        // RN08: el peso se guarda en kg; las libras se calculan al mostrar (1 kg = 2,2046 lb).
        if (decimal.TryParse(txtPeso.Text.Trim().Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out var kg))
            lblLibras.Text = "Equivalencia: " + Math.Round(kg * 2.2046m, 2).ToString("0.00", CultureInfo.InvariantCulture) + " lb";
        else
            lblLibras.Text = "Equivalencia: 0.00 lb";
    }
}
