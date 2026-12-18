#nullable disable
namespace SIGCA
{
    partial class FormRecordatorioEditar
    {
        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitulo = new System.Windows.Forms.Label();
            txtTitulo = new System.Windows.Forms.TextBox();
            lblFecha = new System.Windows.Forms.Label();
            dtpFecha = new System.Windows.Forms.DateTimePicker();
            lblEstado = new System.Windows.Forms.Label();
            cboEstado = new System.Windows.Forms.ComboBox();
            lblAlpaca = new System.Windows.Forms.Label();
            cboAlpaca = new System.Windows.Forms.ComboBox();
            lblDescripcion = new System.Windows.Forms.Label();
            txtDescripcion = new System.Windows.Forms.TextBox();
            pnlCampos.SuspendLayout();
            SuspendLayout();
            //
            // pnlCampos
            //
            pnlCampos.Controls.Add(lblTitulo);
            pnlCampos.Controls.Add(txtTitulo);
            pnlCampos.Controls.Add(lblFecha);
            pnlCampos.Controls.Add(dtpFecha);
            pnlCampos.Controls.Add(lblEstado);
            pnlCampos.Controls.Add(cboEstado);
            pnlCampos.Controls.Add(lblAlpaca);
            pnlCampos.Controls.Add(cboAlpaca);
            pnlCampos.Controls.Add(lblDescripcion);
            pnlCampos.Controls.Add(txtDescripcion);
            //
            // lblTitulo
            //
            lblTitulo.AutoSize = true;
            lblTitulo.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblTitulo.Location = new System.Drawing.Point(20, 22);
            lblTitulo.Text = "Título *";
            //
            // txtTitulo
            //
            txtTitulo.Location = new System.Drawing.Point(200, 18);
            txtTitulo.Size = new System.Drawing.Size(320, 23);
            txtTitulo.TabIndex = 1;
            txtTitulo.MaxLength = 120;
            //
            // lblFecha
            //
            lblFecha.AutoSize = true;
            lblFecha.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblFecha.Location = new System.Drawing.Point(20, 58);
            lblFecha.Text = "Fecha programada *";
            //
            // dtpFecha
            //
            dtpFecha.CustomFormat = "dd/MM/yyyy";
            dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpFecha.Location = new System.Drawing.Point(200, 54);
            dtpFecha.Size = new System.Drawing.Size(140, 23);
            dtpFecha.TabIndex = 3;
            //
            // lblEstado
            //
            lblEstado.AutoSize = true;
            lblEstado.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblEstado.Location = new System.Drawing.Point(20, 94);
            lblEstado.Text = "Estado *";
            //
            // cboEstado
            //
            cboEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboEstado.Items.AddRange(new object[] {"Pendiente", "Realizado", "Cancelado"});
            cboEstado.Location = new System.Drawing.Point(200, 90);
            cboEstado.Size = new System.Drawing.Size(160, 23);
            cboEstado.TabIndex = 5;
            //
            // lblAlpaca
            //
            lblAlpaca.AutoSize = true;
            lblAlpaca.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblAlpaca.Location = new System.Drawing.Point(20, 130);
            lblAlpaca.Text = "Alpaca (opcional)";
            //
            // cboAlpaca
            //
            cboAlpaca.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            cboAlpaca.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            cboAlpaca.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            cboAlpaca.Location = new System.Drawing.Point(200, 126);
            cboAlpaca.Size = new System.Drawing.Size(320, 23);
            cboAlpaca.TabIndex = 7;
            //
            // lblDescripcion
            //
            lblDescripcion.AutoSize = true;
            lblDescripcion.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblDescripcion.Location = new System.Drawing.Point(20, 166);
            lblDescripcion.Text = "Descripción";
            //
            // txtDescripcion
            //
            txtDescripcion.Location = new System.Drawing.Point(200, 162);
            txtDescripcion.Size = new System.Drawing.Size(320, 66);
            txtDescripcion.TabIndex = 9;
            txtDescripcion.Multiline = true;
            txtDescripcion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            //
            // FormRecordatorioEditar
            //
            Name = "FormRecordatorioEditar";
            ClientSize = new System.Drawing.Size(560, 358);
            lblTituloEdicion.Text = "Nuevo recordatorio";
            Text = "SIGCA - Nuevo recordatorio";
            pnlCampos.ResumeLayout(false);
            pnlCampos.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ComboBox cboEstado;
        private System.Windows.Forms.Label lblAlpaca;
        private System.Windows.Forms.ComboBox cboAlpaca;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.TextBox txtDescripcion;
    }
}
