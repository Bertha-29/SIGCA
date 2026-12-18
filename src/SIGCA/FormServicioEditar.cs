using System.Globalization;
using MySqlConnector;

namespace SIGCA;

// El diseño (campos y etiquetas) está en FormServicioEditar.Designer.cs y se edita con el diseñador de Visual Studio.
public partial class FormServicioEditar : FormEditarBase
{
    public FormServicioEditar(uint? id)
    {
        InitializeComponent();
        IdRegistro = id; Tabla = "empadre_servicios"; Clave = "id_servicio";
        MensajeDuplicado = "Ese número de servicio ya existe en la ficha de empadre elegida (RN03).";
        if (id != null) { Text = "SIGCA - Editar servicio"; lblTituloEdicion.Text = "Editar servicio"; }
        Registrar("id_empadre", cboEmpadre, "Empadre (n.º, año, hembra)", true);
        Registrar("numero_servicio", cboNumero, "N.º de servicio", true);
        Registrar("id_macho", cboMacho, "Macho (arete)", true);
        Registrar("fecha_empadre", dtpFecha, "Fecha del servicio", true);
        Registrar("observacion", txtObservacion, "Observación", false);
        ActualizarGestacion();
    }


    protected override void CargarListas(MySqlConnection cn)
    {
        Listas.Llenar(cboEmpadre, Listas.Empadres(cn), false);
        Listas.Llenar(cboMacho, Listas.Alpacas(cn, "Macho"), false);
    }

    private void dtpFecha_ValueChanged(object? sender, EventArgs e) => ActualizarGestacion();

    // RF07 / RN04: días transcurridos y fecha estimada de parto (servicio + 345 días).
    private void ActualizarGestacion()
    {
        DateTime f = dtpFecha.Value.Date;
        int dias = Math.Max((DateTime.Today - f).Days, 0);
        lblGestacion.Text = $"Días desde el servicio: {dias}\nFecha estimada de parto (345 días): {f.AddDays(345):dd/MM/yyyy}";
    }

    protected override void AlCargar() => ActualizarGestacion();
}
