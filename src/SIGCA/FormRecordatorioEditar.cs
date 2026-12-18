using System.Globalization;
using MySqlConnector;

namespace SIGCA;

// El diseño (campos y etiquetas) está en FormRecordatorioEditar.Designer.cs y se edita con el diseñador de Visual Studio.
public partial class FormRecordatorioEditar : FormEditarBase
{
    public FormRecordatorioEditar(uint? id)
    {
        InitializeComponent();
        IdRegistro = id; Tabla = "recordatorios"; Clave = "id_recordatorio";
        MensajeDuplicado = "Ya existe un registro con ese valor único.";
        if (id != null) { Text = "SIGCA - Editar recordatorio"; lblTituloEdicion.Text = "Editar recordatorio"; }
        Registrar("titulo", txtTitulo, "Título", true);
        Registrar("fecha_programada", dtpFecha, "Fecha programada", true);
        Registrar("estado", cboEstado, "Estado", true);
        Registrar("id_alpaca", cboAlpaca, "Alpaca (opcional)", false);
        Registrar("descripcion", txtDescripcion, "Descripción", false);
        cboEstado.SelectedIndex = 0;
    }


    protected override void CargarListas(MySqlConnection cn)
    {
        Listas.Llenar(cboAlpaca, Listas.Alpacas(cn), true);
    }
}
