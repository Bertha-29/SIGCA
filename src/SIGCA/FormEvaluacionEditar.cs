using System.Globalization;
using MySqlConnector;

namespace SIGCA;

// El diseño (campos y etiquetas) está en FormEvaluacionEditar.Designer.cs y se edita con el diseñador de Visual Studio.
public partial class FormEvaluacionEditar : FormEditarBase
{
    public FormEvaluacionEditar(uint? id)
    {
        InitializeComponent();
        IdRegistro = id; Tabla = "evaluaciones_empadre"; Clave = "id_evaluacion";
        MensajeDuplicado = "Ya existe un registro con ese valor único.";
        if (id != null) { Text = "SIGCA - Editar evaluación"; lblTituloEdicion.Text = "Editar evaluación"; }
        Registrar("id_empadre", cboEmpadre, "Empadre (n.º, año, hembra)", true);
        Registrar("fecha_evaluacion", dtpFecha, "Fecha de evaluación", true);
        Registrar("tipo_evaluacion", cboTipo, "Tipo de evaluación", true);
        Registrar("resultado", cboResultado, "Resultado", true);
        Registrar("observacion", txtObservacion, "Observación", false);
        cboTipo.SelectedIndex = 0;
        cboResultado.SelectedIndex = 3;
    }


    protected override void CargarListas(MySqlConnection cn)
    {
        Listas.Llenar(cboEmpadre, Listas.Empadres(cn), false);
    }
}
