#nullable disable
namespace SIGCA
{
    partial class FormParicionEditar
    {
        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblOrden = new System.Windows.Forms.Label();
            txtOrden = new System.Windows.Forms.TextBox();
            lblMadre = new System.Windows.Forms.Label();
            cboMadre = new System.Windows.Forms.ComboBox();
            lblPadre = new System.Windows.Forms.Label();
            cboPadre = new System.Windows.Forms.ComboBox();
            lblCria = new System.Windows.Forms.Label();
            cboCria = new System.Windows.Forms.ComboBox();
            lblFecha = new System.Windows.Forms.Label();
            dtpFecha = new System.Windows.Forms.DateTimePicker();
            lblCollar = new System.Windows.Forms.Label();
            txtCollar = new System.Windows.Forms.TextBox();
            lblPeso = new System.Windows.Forms.Label();
            txtPeso = new System.Windows.Forms.TextBox();
            lblObservacion = new System.Windows.Forms.Label();
            txtObservacion = new System.Windows.Forms.TextBox();
            pnlCampos.SuspendLayout();
            SuspendLayout();
            //
            // pnlCampos
            //
            pnlCampos.Controls.Add(lblOrden);
            pnlCampos.Controls.Add(txtOrden);
            pnlCampos.Controls.Add(lblMadre);
            pnlCampos.Controls.Add(cboMadre);
            pnlCampos.Controls.Add(lblPadre);
            pnlCampos.Controls.Add(cboPadre);
            pnlCampos.Controls.Add(lblCria);
            pnlCampos.Controls.Add(cboCria);
            pnlCampos.Controls.Add(lblFecha);
            pnlCampos.Controls.Add(dtpFecha);
            pnlCampos.Controls.Add(lblCollar);
            pnlCampos.Controls.Add(txtCollar);
            pnlCampos.Controls.Add(lblPeso);
            pnlCampos.Controls.Add(txtPeso);
            pnlCampos.Controls.Add(lblObservacion);
            pnlCampos.Controls.Add(txtObservacion);
            //
            // lblOrden
            //
            lblOrden.AutoSize = true;
            lblOrden.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblOrden.Location = new System.Drawing.Point(20, 22);
            lblOrden.Text = "N.º de orden";
            //
            // txtOrden
            //
            txtOrden.Location = new System.Drawing.Point(200, 18);
            txtOrden.Size = new System.Drawing.Size(100, 23);
            txtOrden.TabIndex = 1;
            //
            // lblMadre
            //
            lblMadre.AutoSize = true;
            lblMadre.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblMadre.Location = new System.Drawing.Point(20, 58);
            lblMadre.Text = "Madre (arete) *";
            //
            // cboMadre
            //
            cboMadre.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            cboMadre.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            cboMadre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            cboMadre.Location = new System.Drawing.Point(200, 54);
            cboMadre.Size = new System.Drawing.Size(320, 23);
            cboMadre.TabIndex = 3;
            //
            // lblPadre
            //
            lblPadre.AutoSize = true;
            lblPadre.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblPadre.Location = new System.Drawing.Point(20, 94);
            lblPadre.Text = "Padre (arete) *";
            //
            // cboPadre
            //
            cboPadre.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            cboPadre.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            cboPadre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            cboPadre.Location = new System.Drawing.Point(200, 90);
            cboPadre.Size = new System.Drawing.Size(320, 23);
            cboPadre.TabIndex = 5;
            //
            // lblCria
            //
            lblCria.AutoSize = true;
            lblCria.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblCria.Location = new System.Drawing.Point(20, 130);
            lblCria.Text = "Cría (ficha del inventario) *";
            //
            // cboCria
            //
            cboCria.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            cboCria.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            cboCria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            cboCria.Location = new System.Drawing.Point(200, 126);
            cboCria.Size = new System.Drawing.Size(320, 23);
            cboCria.TabIndex = 7;
            //
            // lblFecha
            //
            lblFecha.AutoSize = true;
            lblFecha.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblFecha.Location = new System.Drawing.Point(20, 166);
            lblFecha.Text = "Fecha de parición *";
            //
            // dtpFecha
            //
            dtpFecha.CustomFormat = "dd/MM/yyyy";
            dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpFecha.Location = new System.Drawing.Point(200, 162);
            dtpFecha.Size = new System.Drawing.Size(140, 23);
            dtpFecha.TabIndex = 9;
            //
            // lblCollar
            //
            lblCollar.AutoSize = true;
            lblCollar.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblCollar.Location = new System.Drawing.Point(20, 202);
            lblCollar.Text = "Collar temporal (2000-2099)";
            //
            // txtCollar
            //
            txtCollar.Location = new System.Drawing.Point(200, 198);
            txtCollar.Size = new System.Drawing.Size(100, 23);
            txtCollar.TabIndex = 11;
            txtCollar.MaxLength = 4;
            //
            // lblPeso
            //
            lblPeso.AutoSize = true;
            lblPeso.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblPeso.Location = new System.Drawing.Point(20, 238);
            lblPeso.Text = "Peso de la cría (kg)";
            //
            // txtPeso
            //
            txtPeso.Location = new System.Drawing.Point(200, 234);
            txtPeso.Size = new System.Drawing.Size(100, 23);
            txtPeso.TabIndex = 13;
            //
            // lblObservacion
            //
            lblObservacion.AutoSize = true;
            lblObservacion.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblObservacion.Location = new System.Drawing.Point(20, 274);
            lblObservacion.Text = "Observaciones";
            //
            // txtObservacion
            //
            txtObservacion.Location = new System.Drawing.Point(200, 270);
            txtObservacion.Size = new System.Drawing.Size(320, 66);
            txtObservacion.TabIndex = 15;
            txtObservacion.Multiline = true;
            txtObservacion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            //
            // FormParicionEditar
            //
            Name = "FormParicionEditar";
            ClientSize = new System.Drawing.Size(560, 466);
            lblTituloEdicion.Text = "Nueva parición";
            Text = "SIGCA - Nueva parición";
            pnlCampos.ResumeLayout(false);
            pnlCampos.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblOrden;
        private System.Windows.Forms.TextBox txtOrden;
        private System.Windows.Forms.Label lblMadre;
        private System.Windows.Forms.ComboBox cboMadre;
        private System.Windows.Forms.Label lblPadre;
        private System.Windows.Forms.ComboBox cboPadre;
        private System.Windows.Forms.Label lblCria;
        private System.Windows.Forms.ComboBox cboCria;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblCollar;
        private System.Windows.Forms.TextBox txtCollar;
        private System.Windows.Forms.Label lblPeso;
        private System.Windows.Forms.TextBox txtPeso;
        private System.Windows.Forms.Label lblObservacion;
        private System.Windows.Forms.TextBox txtObservacion;
    }
}
