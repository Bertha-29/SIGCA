using System.Globalization;
using MySqlConnector;

namespace SIGCA;

// El diseño (campos y etiquetas) está en FormParicionEditar.Designer.cs y se edita con el diseñador de Visual Studio.
public partial class FormParicionEditar : FormEditarBase
{
    public FormParicionEditar(uint? id)
    {
        InitializeComponent();
        IdRegistro = id; Tabla = "registro_paricion"; Clave = "id_paricion";
        MensajeDuplicado = "Esa cría ya está vinculada a otra parición (RN06).";
        if (id != null) { Text = "SIGCA - Editar parición"; lblTituloEdicion.Text = "Editar parición"; }
        Registrar("nro_orden", txtOrden, "N.º de orden", false, tipo: Tipo.Entero);
        Registrar("id_madre", cboMadre, "Madre (arete)", true);
        Registrar("id_padre", cboPadre, "Padre (arete)", true);
        Registrar("id_cria", cboCria, "Cría (ficha del inventario)", true);
        Registrar("fecha_paricion", dtpFecha, "Fecha de parición", true);
        Registrar("collar_temporal", txtCollar, "Collar temporal (2000-2099)", false, tipo: Tipo.Entero);
        Registrar("peso_kg", txtPeso, "Peso de la cría (kg)", false, tipo: Tipo.Decimal);
        Registrar("observacion_cria", txtObservacion, "Observaciones", false);
    }


    protected override void CargarListas(MySqlConnection cn)
    {
        Listas.Llenar(cboMadre, Listas.Alpacas(cn, "Hembra"), false);
        Listas.Llenar(cboPadre, Listas.Alpacas(cn, "Macho"), false);
        Listas.Llenar(cboCria, Listas.Alpacas(cn), false);
    }

    protected override string? Validar()
    {
        if (cboCria.SelectedItem is Opcion c && c.Id != null)
        {
            if (cboMadre.SelectedItem is Opcion m && m.Id == c.Id) return "La cría no puede ser su propia madre.";
            if (cboPadre.SelectedItem is Opcion p && p.Id == c.Id) return "La cría no puede ser su propio padre.";
        }
        string t = txtCollar.Text.Trim();
        if (t.Length > 0)
        {
            // RN07: el collar debe estar entre 2000 y 2099.
            if (!int.TryParse(t, out int collar) || collar < 2000 || collar > 2099) return "El collar temporal debe estar entre 2000 y 2099.";
            try
            {
                using var cn = ConexionBD.CrearConexion(); cn.Open();
                using var cmd = new MySqlCommand(@"SELECT COUNT(*) FROM registro_paricion p JOIN registro_general g ON g.id_alpaca=p.id_cria
                    WHERE p.collar_temporal=@c AND (g.arete IS NULL OR g.arete='') AND p.id_paricion<>@id", cn);
                cmd.Parameters.AddWithValue("@c", collar);
                cmd.Parameters.AddWithValue("@id", IdRegistro ?? 0u);
                if (Convert.ToInt64(cmd.ExecuteScalar()) > 0 &&
                    MessageBox.Show("Ese collar lo usa una cría que aún no tiene arete. ¿Deseas usarlo de todos modos?", "SIGCA",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return "Elige otro número de collar.";
            }
            catch (Exception ex) { return "No se pudo comprobar el collar:\n" + ex.Message; }
        }
        return null;
    }
}
