#nullable disable
namespace SIGCA
{
    partial class FormEvaluacionEditar
    {
        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblEmpadre = new System.Windows.Forms.Label();
            cboEmpadre = new System.Windows.Forms.ComboBox();
            lblFecha = new System.Windows.Forms.Label();
            dtpFecha = new System.Windows.Forms.DateTimePicker();
            lblTipo = new System.Windows.Forms.Label();
            cboTipo = new System.Windows.Forms.ComboBox();
            lblResultado = new System.Windows.Forms.Label();
            cboResultado = new System.Windows.Forms.ComboBox();
            lblObservacion = new System.Windows.Forms.Label();
            txtObservacion = new System.Windows.Forms.TextBox();
            pnlCampos.SuspendLayout();
            SuspendLayout();
            //
            // pnlCampos
            //
            pnlCampos.Controls.Add(lblEmpadre);
            pnlCampos.Controls.Add(cboEmpadre);
            pnlCampos.Controls.Add(lblFecha);
            pnlCampos.Controls.Add(dtpFecha);
            pnlCampos.Controls.Add(lblTipo);
            pnlCampos.Controls.Add(cboTipo);
            pnlCampos.Controls.Add(lblResultado);
            pnlCampos.Controls.Add(cboResultado);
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
            // lblFecha
            //
            lblFecha.AutoSize = true;
            lblFecha.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblFecha.Location = new System.Drawing.Point(20, 58);
            lblFecha.Text = "Fecha de evaluación *";
            //
            // dtpFecha
            //
            dtpFecha.CustomFormat = "dd/MM/yyyy";
            dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpFecha.Location = new System.Drawing.Point(200, 54);
            dtpFecha.Size = new System.Drawing.Size(140, 23);
            dtpFecha.TabIndex = 3;
            //
            // lblTipo
            //
            lblTipo.AutoSize = true;
            lblTipo.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblTipo.Location = new System.Drawing.Point(20, 94);
            lblTipo.Text = "Tipo de evaluación *";
            //
            // cboTipo
            //
            cboTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboTipo.Items.AddRange(new object[] {"15_dias", "posterior", "general"});
            cboTipo.Location = new System.Drawing.Point(200, 90);
            cboTipo.Size = new System.Drawing.Size(160, 23);
            cboTipo.TabIndex = 5;
            //
            // lblResultado
            //
            lblResultado.AutoSize = true;
            lblResultado.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblResultado.Location = new System.Drawing.Point(20, 130);
            lblResultado.Text = "Resultado *";
            //
            // cboResultado
            //
            cboResultado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboResultado.Items.AddRange(new object[] {"Preñada", "Vacia", "Aborto", "Pendiente"});
            cboResultado.Location = new System.Drawing.Point(200, 126);
            cboResultado.Size = new System.Drawing.Size(160, 23);
            cboResultado.TabIndex = 7;
            //
            // lblObservacion
            //
            lblObservacion.AutoSize = true;
            lblObservacion.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblObservacion.Location = new System.Drawing.Point(20, 166);
            lblObservacion.Text = "Observación";
            //
            // txtObservacion
            //
            txtObservacion.Location = new System.Drawing.Point(200, 162);
            txtObservacion.Size = new System.Drawing.Size(320, 66);
            txtObservacion.TabIndex = 9;
            txtObservacion.Multiline = true;
            txtObservacion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            //
            // FormEvaluacionEditar
            //
            Name = "FormEvaluacionEditar";
            ClientSize = new System.Drawing.Size(560, 358);
            lblTituloEdicion.Text = "Nueva evaluación";
            Text = "SIGCA - Nueva evaluación";
            pnlCampos.ResumeLayout(false);
            pnlCampos.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblEmpadre;
        private System.Windows.Forms.ComboBox cboEmpadre;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.ComboBox cboTipo;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.ComboBox cboResultado;
        private System.Windows.Forms.Label lblObservacion;
        private System.Windows.Forms.TextBox txtObservacion;
    }
}
