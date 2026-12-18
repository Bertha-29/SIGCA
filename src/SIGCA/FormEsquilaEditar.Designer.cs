#nullable disable
namespace SIGCA
{
    partial class FormEsquilaEditar
    {
        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblAlpaca = new System.Windows.Forms.Label();
            cboAlpaca = new System.Windows.Forms.ComboBox();
            lblFecha = new System.Windows.Forms.Label();
            dtpFecha = new System.Windows.Forms.DateTimePicker();
            lblPeso = new System.Windows.Forms.Label();
            txtPeso = new System.Windows.Forms.TextBox();
            lblLibras = new System.Windows.Forms.Label();
            lblCalidad = new System.Windows.Forms.Label();
            cboCalidad = new System.Windows.Forms.ComboBox();
            lblObservacion = new System.Windows.Forms.Label();
            txtObservacion = new System.Windows.Forms.TextBox();
            pnlCampos.SuspendLayout();
            SuspendLayout();
            //
            // pnlCampos
            //
            pnlCampos.Controls.Add(lblAlpaca);
            pnlCampos.Controls.Add(cboAlpaca);
            pnlCampos.Controls.Add(lblFecha);
            pnlCampos.Controls.Add(dtpFecha);
            pnlCampos.Controls.Add(lblPeso);
            pnlCampos.Controls.Add(txtPeso);
            pnlCampos.Controls.Add(lblLibras);
            pnlCampos.Controls.Add(lblCalidad);
            pnlCampos.Controls.Add(cboCalidad);
            pnlCampos.Controls.Add(lblObservacion);
            pnlCampos.Controls.Add(txtObservacion);
            //
            // lblAlpaca
            //
            lblAlpaca.AutoSize = true;
            lblAlpaca.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblAlpaca.Location = new System.Drawing.Point(20, 22);
            lblAlpaca.Text = "Alpaca (arete) *";
            //
            // cboAlpaca
            //
            cboAlpaca.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            cboAlpaca.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            cboAlpaca.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            cboAlpaca.Location = new System.Drawing.Point(200, 18);
            cboAlpaca.Size = new System.Drawing.Size(320, 23);
            cboAlpaca.TabIndex = 1;
            //
            // lblFecha
            //
            lblFecha.AutoSize = true;
            lblFecha.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblFecha.Location = new System.Drawing.Point(20, 58);
            lblFecha.Text = "Fecha de esquila *";
            //
            // dtpFecha
            //
            dtpFecha.CustomFormat = "dd/MM/yyyy";
            dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpFecha.Location = new System.Drawing.Point(200, 54);
            dtpFecha.Size = new System.Drawing.Size(140, 23);
            dtpFecha.TabIndex = 3;
            //
            // lblPeso
            //
            lblPeso.AutoSize = true;
            lblPeso.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblPeso.Location = new System.Drawing.Point(20, 94);
            lblPeso.Text = "Peso del vellón (kg) *";
            //
            // txtPeso
            //
            txtPeso.Location = new System.Drawing.Point(200, 90);
            txtPeso.Size = new System.Drawing.Size(100, 23);
            txtPeso.TabIndex = 5;
            txtPeso.TextChanged += txtPeso_TextChanged;
            //
            // lblLibras
            //
            lblLibras.AutoSize = true;
            lblLibras.ForeColor = System.Drawing.Color.FromArgb(0, 89, 33);
            lblLibras.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblLibras.Location = new System.Drawing.Point(20, 126);
            lblLibras.Text = "Equivalencia: 0.00 lb";
            //
            // lblCalidad
            //
            lblCalidad.AutoSize = true;
            lblCalidad.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblCalidad.Location = new System.Drawing.Point(20, 162);
            lblCalidad.Text = "Calidad *";
            //
            // cboCalidad
            //
            cboCalidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboCalidad.Items.AddRange(new object[] {"Fino", "Regular", "Malo", "Por ver"});
            cboCalidad.Location = new System.Drawing.Point(200, 158);
            cboCalidad.Size = new System.Drawing.Size(160, 23);
            cboCalidad.TabIndex = 8;
            //
            // lblObservacion
            //
            lblObservacion.AutoSize = true;
            lblObservacion.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblObservacion.Location = new System.Drawing.Point(20, 198);
            lblObservacion.Text = "Observación";
            //
            // txtObservacion
            //
            txtObservacion.Location = new System.Drawing.Point(200, 194);
            txtObservacion.Size = new System.Drawing.Size(320, 66);
            txtObservacion.TabIndex = 10;
            txtObservacion.Multiline = true;
            txtObservacion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            //
            // FormEsquilaEditar
            //
            Name = "FormEsquilaEditar";
            ClientSize = new System.Drawing.Size(560, 390);
            lblTituloEdicion.Text = "Nueva esquila";
            Text = "SIGCA - Nueva esquila";
            pnlCampos.ResumeLayout(false);
            pnlCampos.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblAlpaca;
        private System.Windows.Forms.ComboBox cboAlpaca;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblPeso;
        private System.Windows.Forms.TextBox txtPeso;
        private System.Windows.Forms.Label lblLibras;
        private System.Windows.Forms.Label lblCalidad;
        private System.Windows.Forms.ComboBox cboCalidad;
        private System.Windows.Forms.Label lblObservacion;
        private System.Windows.Forms.TextBox txtObservacion;
    }
}
