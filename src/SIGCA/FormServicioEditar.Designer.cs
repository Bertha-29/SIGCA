#nullable disable
namespace SIGCA
{
    partial class FormServicioEditar
    {
        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblEmpadre = new System.Windows.Forms.Label();
            cboEmpadre = new System.Windows.Forms.ComboBox();
            lblNumero = new System.Windows.Forms.Label();
            cboNumero = new System.Windows.Forms.ComboBox();
            lblMacho = new System.Windows.Forms.Label();
            cboMacho = new System.Windows.Forms.ComboBox();
            lblFecha = new System.Windows.Forms.Label();
            dtpFecha = new System.Windows.Forms.DateTimePicker();
            lblGestacion = new System.Windows.Forms.Label();
            lblObservacion = new System.Windows.Forms.Label();
            txtObservacion = new System.Windows.Forms.TextBox();
            pnlCampos.SuspendLayout();
            SuspendLayout();
            //
            // pnlCampos
            //
            pnlCampos.Controls.Add(lblEmpadre);
            pnlCampos.Controls.Add(cboEmpadre);
            pnlCampos.Controls.Add(lblNumero);
            pnlCampos.Controls.Add(cboNumero);
            pnlCampos.Controls.Add(lblMacho);
            pnlCampos.Controls.Add(cboMacho);
            pnlCampos.Controls.Add(lblFecha);
            pnlCampos.Controls.Add(dtpFecha);
            pnlCampos.Controls.Add(lblGestacion);
            pnlCampos.Controls.Add(lblObservacion);
            pnlCampos.Controls.Add(txtObservacion);
            //
            // lblEmpadre
            //
            lblEmpadre.AutoSize = true;
            lblEmpadre.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblEmpadre.Location = new System.Drawing.Point(20, 22);
            lblEmpadre.Text = "Empadre (n.º, año, hembra) *";
            //
            // cboEmpadre
            //
            cboEmpadre.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            cboEmpadre.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            cboEmpadre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            cboEmpadre.Location = new System.Drawing.Point(200, 18);
            cboEmpadre.Size = new System.Drawing.Size(320, 23);
            cboEmpadre.TabIndex = 1;
            //
            // lblNumero
            //
            lblNumero.AutoSize = true;
            lblNumero.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblNumero.Location = new System.Drawing.Point(20, 58);
            lblNumero.Text = "N.º de servicio *";
            //
            // cboNumero
            //
            cboNumero.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboNumero.Items.AddRange(new object[] {"", "1", "2", "3"});
            cboNumero.Location = new System.Drawing.Point(200, 54);
            cboNumero.Size = new System.Drawing.Size(100, 23);
            cboNumero.TabIndex = 3;
            //
            // lblMacho
            //
            lblMacho.AutoSize = true;
            lblMacho.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblMacho.Location = new System.Drawing.Point(20, 94);
            lblMacho.Text = "Macho (arete) *";
            //
            // cboMacho
            //
            cboMacho.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            cboMacho.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            cboMacho.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            cboMacho.Location = new System.Drawing.Point(200, 90);
            cboMacho.Size = new System.Drawing.Size(320, 23);
            cboMacho.TabIndex = 5;
            //
            // lblFecha
            //
            lblFecha.AutoSize = true;
            lblFecha.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblFecha.Location = new System.Drawing.Point(20, 130);
            lblFecha.Text = "Fecha del servicio *";
            //
            // dtpFecha
            //
            dtpFecha.CustomFormat = "dd/MM/yyyy";
            dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpFecha.Location = new System.Drawing.Point(200, 126);
            dtpFecha.Size = new System.Drawing.Size(140, 23);
            dtpFecha.TabIndex = 7;
            dtpFecha.ValueChanged += dtpFecha_ValueChanged;
            //
            // lblGestacion
            //
            lblGestacion.AutoSize = false;
            lblGestacion.ForeColor = System.Drawing.Color.FromArgb(0, 89, 33);
            lblGestacion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblGestacion.Location = new System.Drawing.Point(20, 162);
            lblGestacion.Size = new System.Drawing.Size(500, 36);
            lblGestacion.Text = "";
            //
            // lblObservacion
            //
            lblObservacion.AutoSize = true;
            lblObservacion.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblObservacion.Location = new System.Drawing.Point(20, 212);
            lblObservacion.Text = "Observación";
            //
            // txtObservacion
            //
            txtObservacion.Location = new System.Drawing.Point(200, 208);
            txtObservacion.Size = new System.Drawing.Size(320, 66);
            txtObservacion.TabIndex = 10;
            txtObservacion.Multiline = true;
            txtObservacion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            //
            // FormServicioEditar
            //
            Name = "FormServicioEditar";
            ClientSize = new System.Drawing.Size(560, 404);
            lblTituloEdicion.Text = "Nuevo servicio";
            Text = "SIGCA - Nuevo servicio";
            pnlCampos.ResumeLayout(false);
            pnlCampos.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblEmpadre;
        private System.Windows.Forms.ComboBox cboEmpadre;
        private System.Windows.Forms.Label lblNumero;
        private System.Windows.Forms.ComboBox cboNumero;
        private System.Windows.Forms.Label lblMacho;
        private System.Windows.Forms.ComboBox cboMacho;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblGestacion;
        private System.Windows.Forms.Label lblObservacion;
        private System.Windows.Forms.TextBox txtObservacion;
    }
}
