#nullable disable
namespace SIGCA
{
    partial class FormAlpacaEditar
    {
        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblArete = new System.Windows.Forms.Label();
            txtArete = new System.Windows.Forms.TextBox();
            lblNombre = new System.Windows.Forms.Label();
            txtNombre = new System.Windows.Forms.TextBox();
            lblSexo = new System.Windows.Forms.Label();
            cboSexo = new System.Windows.Forms.ComboBox();
            lblRaza = new System.Windows.Forms.Label();
            cboRaza = new System.Windows.Forms.ComboBox();
            lblColor = new System.Windows.Forms.Label();
            txtColor = new System.Windows.Forms.TextBox();
            lblNacimiento = new System.Windows.Forms.Label();
            dtpNacimiento = new System.Windows.Forms.DateTimePicker();
            lblMadre = new System.Windows.Forms.Label();
            cboMadre = new System.Windows.Forms.ComboBox();
            lblPadre = new System.Windows.Forms.Label();
            cboPadre = new System.Windows.Forms.ComboBox();
            lblEstado = new System.Windows.Forms.Label();
            cboEstado = new System.Windows.Forms.ComboBox();
            lblObservacion = new System.Windows.Forms.Label();
            txtObservacion = new System.Windows.Forms.TextBox();
            pnlCampos.SuspendLayout();
            SuspendLayout();
            //
            // pnlCampos
            //
            pnlCampos.Controls.Add(lblArete);
            pnlCampos.Controls.Add(txtArete);
            pnlCampos.Controls.Add(lblNombre);
            pnlCampos.Controls.Add(txtNombre);
            pnlCampos.Controls.Add(lblSexo);
            pnlCampos.Controls.Add(cboSexo);
            pnlCampos.Controls.Add(lblRaza);
            pnlCampos.Controls.Add(cboRaza);
            pnlCampos.Controls.Add(lblColor);
            pnlCampos.Controls.Add(txtColor);
            pnlCampos.Controls.Add(lblNacimiento);
            pnlCampos.Controls.Add(dtpNacimiento);
            pnlCampos.Controls.Add(lblMadre);
            pnlCampos.Controls.Add(cboMadre);
            pnlCampos.Controls.Add(lblPadre);
            pnlCampos.Controls.Add(cboPadre);
            pnlCampos.Controls.Add(lblEstado);
            pnlCampos.Controls.Add(cboEstado);
            pnlCampos.Controls.Add(lblObservacion);
            pnlCampos.Controls.Add(txtObservacion);
            //
            // lblArete
            //
            lblArete.AutoSize = true;
            lblArete.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblArete.Location = new System.Drawing.Point(20, 22);
            lblArete.Text = "Arete / código";
            //
            // txtArete
            //
            txtArete.Location = new System.Drawing.Point(200, 18);
            txtArete.Size = new System.Drawing.Size(320, 23);
            txtArete.TabIndex = 1;
            txtArete.MaxLength = 30;
            //
            // lblNombre
            //
            lblNombre.AutoSize = true;
            lblNombre.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblNombre.Location = new System.Drawing.Point(20, 58);
            lblNombre.Text = "Nombre";
            //
            // txtNombre
            //
            txtNombre.Location = new System.Drawing.Point(200, 54);
            txtNombre.Size = new System.Drawing.Size(320, 23);
            txtNombre.TabIndex = 3;
            txtNombre.MaxLength = 100;
            //
            // lblSexo
            //
            lblSexo.AutoSize = true;
            lblSexo.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblSexo.Location = new System.Drawing.Point(20, 94);
            lblSexo.Text = "Sexo *";
            //
            // cboSexo
            //
            cboSexo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboSexo.Items.AddRange(new object[] {"", "Hembra", "Macho"});
            cboSexo.Location = new System.Drawing.Point(200, 90);
            cboSexo.Size = new System.Drawing.Size(320, 23);
            cboSexo.TabIndex = 5;
            //
            // lblRaza
            //
            lblRaza.AutoSize = true;
            lblRaza.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblRaza.Location = new System.Drawing.Point(20, 130);
            lblRaza.Text = "Raza *";
            //
            // cboRaza
            //
            cboRaza.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboRaza.Items.AddRange(new object[] {"", "Huacayo", "Suri"});
            cboRaza.Location = new System.Drawing.Point(200, 126);
            cboRaza.Size = new System.Drawing.Size(320, 23);
            cboRaza.TabIndex = 7;
            //
            // lblColor
            //
            lblColor.AutoSize = true;
            lblColor.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblColor.Location = new System.Drawing.Point(20, 166);
            lblColor.Text = "Color";
            //
            // txtColor
            //
            txtColor.Location = new System.Drawing.Point(200, 162);
            txtColor.Size = new System.Drawing.Size(320, 23);
            txtColor.TabIndex = 9;
            txtColor.MaxLength = 60;
            //
            // lblNacimiento
            //
            lblNacimiento.AutoSize = true;
            lblNacimiento.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblNacimiento.Location = new System.Drawing.Point(20, 202);
            lblNacimiento.Text = "Fecha de nacimiento";
            //
            // dtpNacimiento
            //
            dtpNacimiento.CustomFormat = "dd/MM/yyyy";
            dtpNacimiento.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpNacimiento.Location = new System.Drawing.Point(200, 198);
            dtpNacimiento.Size = new System.Drawing.Size(140, 23);
            dtpNacimiento.TabIndex = 11;
            dtpNacimiento.ShowCheckBox = true;
            dtpNacimiento.Checked = false;
            //
            // lblMadre
            //
            lblMadre.AutoSize = true;
            lblMadre.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblMadre.Location = new System.Drawing.Point(20, 238);
            lblMadre.Text = "Madre (arete)";
            //
            // cboMadre
            //
            cboMadre.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            cboMadre.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            cboMadre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            cboMadre.Location = new System.Drawing.Point(200, 234);
            cboMadre.Size = new System.Drawing.Size(320, 23);
            cboMadre.TabIndex = 13;
            //
            // lblPadre
            //
            lblPadre.AutoSize = true;
            lblPadre.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblPadre.Location = new System.Drawing.Point(20, 274);
            lblPadre.Text = "Padre (arete)";
            //
            // cboPadre
            //
            cboPadre.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            cboPadre.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            cboPadre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            cboPadre.Location = new System.Drawing.Point(200, 270);
            cboPadre.Size = new System.Drawing.Size(320, 23);
            cboPadre.TabIndex = 15;
            //
            // lblEstado
            //
            lblEstado.AutoSize = true;
            lblEstado.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblEstado.Location = new System.Drawing.Point(20, 310);
            lblEstado.Text = "Estado *";
            //
            // cboEstado
            //
            cboEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboEstado.Items.AddRange(new object[] {"Activa", "Vendida", "Fallecida", "Perdida"});
            cboEstado.Location = new System.Drawing.Point(200, 306);
            cboEstado.Size = new System.Drawing.Size(320, 23);
            cboEstado.TabIndex = 17;
            //
            // lblObservacion
            //
            lblObservacion.AutoSize = true;
            lblObservacion.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblObservacion.Location = new System.Drawing.Point(20, 346);
            lblObservacion.Text = "Observación";
            //
            // txtObservacion
            //
            txtObservacion.Location = new System.Drawing.Point(200, 342);
            txtObservacion.Size = new System.Drawing.Size(320, 66);
            txtObservacion.TabIndex = 19;
            txtObservacion.Multiline = true;
            txtObservacion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            //
            // FormAlpacaEditar
            //
            Name = "FormAlpacaEditar";
            ClientSize = new System.Drawing.Size(560, 538);
            lblTituloEdicion.Text = "Nueva alpaca";
            Text = "SIGCA - Nueva alpaca";
            pnlCampos.ResumeLayout(false);
            pnlCampos.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblArete;
        private System.Windows.Forms.TextBox txtArete;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblSexo;
        private System.Windows.Forms.ComboBox cboSexo;
        private System.Windows.Forms.Label lblRaza;
        private System.Windows.Forms.ComboBox cboRaza;
        private System.Windows.Forms.Label lblColor;
        private System.Windows.Forms.TextBox txtColor;
        private System.Windows.Forms.Label lblNacimiento;
        private System.Windows.Forms.DateTimePicker dtpNacimiento;
        private System.Windows.Forms.Label lblMadre;
        private System.Windows.Forms.ComboBox cboMadre;
        private System.Windows.Forms.Label lblPadre;
        private System.Windows.Forms.ComboBox cboPadre;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ComboBox cboEstado;
        private System.Windows.Forms.Label lblObservacion;
        private System.Windows.Forms.TextBox txtObservacion;
    }
}
