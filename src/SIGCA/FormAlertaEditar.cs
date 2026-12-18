using System.Globalization;
using MySqlConnector;

namespace SIGCA;

// El diseño (campos y etiquetas) está en FormAlertaEditar.Designer.cs y se edita con el diseñador de Visual Studio.
public partial class FormAlertaEditar : FormEditarBase
{
    public FormAlertaEditar(uint? id)
    {
        InitializeComponent();
        IdRegistro = id; Tabla = "alertas"; Clave = "id_alerta";
        MensajeDuplicado = "Ya existe un registro con ese valor único.";
        if (id != null) { Text = "SIGCA - Editar alerta"; lblTituloEdicion.Text = "Editar alerta"; }
        Registrar("titulo", txtTitulo, "Título", true);
        Registrar("fecha_alerta", dtpFecha, "Fecha de la alerta", true);
        Registrar("estado", cboEstado, "Estado", true);
        Registrar("id_alpaca", cboAlpaca, "Alpaca (opcional)", false);
        Registrar("descripcion", txtDescripcion, "Detalle", false);
        cboEstado.SelectedIndex = 0;
    }


    protected override void CargarListas(MySqlConnection cn)
    {
        Listas.Llenar(cboAlpaca, Listas.Alpacas(cn), true);
    }
}
