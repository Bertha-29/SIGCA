using System.Globalization;
using MySqlConnector;

namespace SIGCA;

// El diseño (campos y etiquetas) está en FormEmpadreEditar.Designer.cs y se edita con el diseñador de Visual Studio.
public partial class FormEmpadreEditar : FormEditarBase
{
    public FormEmpadreEditar(uint? id)
    {
        InitializeComponent();
        IdRegistro = id; Tabla = "registro_empadre"; Clave = "id_empadre";
        MensajeDuplicado = "Esta hembra ya tiene una ficha de empadre en esa temporada (RN02).";
        if (id != null) { Text = "SIGCA - Editar empadre"; lblTituloEdicion.Text = "Editar empadre"; }
        Registrar("nro_orden", txtOrden, "N.º de orden", false, tipo: Tipo.Entero);
        Registrar("id_hembra", cboHembra, "Hembra (arete)", true);
        Registrar("temporada_anio", txtTemporada, "Temporada (año)", true, tipo: Tipo.Entero);
        Registrar("observacion", txtObservacion, "Observación", false);
        if (id == null) txtTemporada.Text = DateTime.Today.Year.ToString();
    }


    protected override void CargarListas(MySqlConnection cn)
    {
        Listas.Llenar(cboHembra, Listas.Alpacas(cn, "Hembra"), false);
    }

    protected override string? Validar()
    {
        if (int.TryParse(txtTemporada.Text.Trim(), out int a) && (a < 2000 || a > 2100)) return "La temporada debe ser un año entre 2000 y 2100.";
        return null;
    }
}
