using System.Globalization;
using MySqlConnector;

namespace SIGCA;

// El diseño (campos y etiquetas) está en FormAlpacaEditar.Designer.cs y se edita con el diseñador de Visual Studio.
public partial class FormAlpacaEditar : FormEditarBase
{
    public FormAlpacaEditar(uint? id)
    {
        InitializeComponent();
        IdRegistro = id; Tabla = "registro_general"; Clave = "id_alpaca";
        MensajeDuplicado = "Ya existe una alpaca con ese arete. El arete debe ser único.";
        if (id != null) { Text = "SIGCA - Editar alpaca"; lblTituloEdicion.Text = "Editar alpaca"; }
        Registrar("arete", txtArete, "Arete / código", false);
        Registrar("nombre", txtNombre, "Nombre", false);
        Registrar("sexo", cboSexo, "Sexo", true);
        Registrar("raza", cboRaza, "Raza", true);
        Registrar("color", txtColor, "Color", false);
        Registrar("fecha_nacimiento", dtpNacimiento, "Fecha de nacimiento", false);
        Registrar("madre_id", cboMadre, "Madre (arete)", false);
        Registrar("padre_id", cboPadre, "Padre (arete)", false);
        Registrar("estado", cboEstado, "Estado", true);
        Registrar("observacion", txtObservacion, "Observación", false);
        cboEstado.SelectedIndex = 0;
    }


    protected override void CargarListas(MySqlConnection cn)
    {
        Listas.Llenar(cboMadre, Listas.Alpacas(cn, "Hembra", IdRegistro), true);
        Listas.Llenar(cboPadre, Listas.Alpacas(cn, "Macho", IdRegistro), true);
    }
}
