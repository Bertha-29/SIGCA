#nullable disable
namespace SIGCA
{
    partial class FormEmpadreEditar
    {
        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblOrden = new System.Windows.Forms.Label();
            txtOrden = new System.Windows.Forms.TextBox();
            lblHembra = new System.Windows.Forms.Label();
            cboHembra = new System.Windows.Forms.ComboBox();
            lblTemporada = new System.Windows.Forms.Label();
            txtTemporada = new System.Windows.Forms.TextBox();
            lblObservacion = new System.Windows.Forms.Label();
            txtObservacion = new System.Windows.Forms.TextBox();
            pnlCampos.SuspendLayout();
            SuspendLayout();
            //
            // pnlCampos
            //
            pnlCampos.Controls.Add(lblOrden);
            pnlCampos.Controls.Add(txtOrden);
            pnlCampos.Controls.Add(lblHembra);
            pnlCampos.Controls.Add(cboHembra);
            pnlCampos.Controls.Add(lblTemporada);
            pnlCampos.Controls.Add(txtTemporada);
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
            // lblHembra
            //
            lblHembra.AutoSize = true;
            lblHembra.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblHembra.Location = new System.Drawing.Point(20, 58);
            lblHembra.Text = "Hembra (arete) *";
            //
            // cboHembra
            //
            cboHembra.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            cboHembra.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            cboHembra.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            cboHembra.Location = new System.Drawing.Point(200, 54);
            cboHembra.Size = new System.Drawing.Size(320, 23);
            cboHembra.TabIndex = 3;
            //
            // lblTemporada
            //
            lblTemporada.AutoSize = true;
            lblTemporada.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblTemporada.Location = new System.Drawing.Point(20, 94);
            lblTemporada.Text = "Temporada (año) *";
            //
            // txtTemporada
            //
            txtTemporada.Location = new System.Drawing.Point(200, 90);
            txtTemporada.Size = new System.Drawing.Size(100, 23);
            txtTemporada.TabIndex = 5;
            txtTemporada.MaxLength = 4;
            //
            // lblObservacion
            //
            lblObservacion.AutoSize = true;
            lblObservacion.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblObservacion.Location = new System.Drawing.Point(20, 130);
            lblObservacion.Text = "Observación";
            //
            // txtObservacion
            //
            txtObservacion.Location = new System.Drawing.Point(200, 126);
            txtObservacion.Size = new System.Drawing.Size(320, 66);
            txtObservacion.TabIndex = 7;
            txtObservacion.Multiline = true;
            txtObservacion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            //
            // FormEmpadreEditar
            //
            Name = "FormEmpadreEditar";
            ClientSize = new System.Drawing.Size(560, 322);
            lblTituloEdicion.Text = "Nuevo empadre";
            Text = "SIGCA - Nuevo empadre";
            pnlCampos.ResumeLayout(false);
            pnlCampos.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblOrden;
        private System.Windows.Forms.TextBox txtOrden;
        private System.Windows.Forms.Label lblHembra;
        private System.Windows.Forms.ComboBox cboHembra;
        private System.Windows.Forms.Label lblTemporada;
        private System.Windows.Forms.TextBox txtTemporada;
        private System.Windows.Forms.Label lblObservacion;
        private System.Windows.Forms.TextBox txtObservacion;
    }
}
