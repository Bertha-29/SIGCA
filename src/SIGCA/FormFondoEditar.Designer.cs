#nullable disable
namespace SIGCA
{
    partial class FormFondoEditar
    {
        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblNombre = new System.Windows.Forms.Label();
            txtNombre = new System.Windows.Forms.TextBox();
            lblCampo = new System.Windows.Forms.Label();
            txtCampo = new System.Windows.Forms.TextBox();
            lblComunidad = new System.Windows.Forms.Label();
            txtComunidad = new System.Windows.Forms.TextBox();
            lblDistrito = new System.Windows.Forms.Label();
            txtDistrito = new System.Windows.Forms.TextBox();
            lblDueno = new System.Windows.Forms.Label();
            txtDueno = new System.Windows.Forms.TextBox();
            pnlCampos.SuspendLayout();
            SuspendLayout();
            //
            // pnlCampos
            //
            pnlCampos.Controls.Add(lblNombre);
            pnlCampos.Controls.Add(txtNombre);
            pnlCampos.Controls.Add(lblCampo);
            pnlCampos.Controls.Add(txtCampo);
            pnlCampos.Controls.Add(lblComunidad);
            pnlCampos.Controls.Add(txtComunidad);
            pnlCampos.Controls.Add(lblDistrito);
            pnlCampos.Controls.Add(txtDistrito);
            pnlCampos.Controls.Add(lblDueno);
            pnlCampos.Controls.Add(txtDueno);
            //
            // lblNombre
            //
            lblNombre.AutoSize = true;
            lblNombre.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblNombre.Location = new System.Drawing.Point(20, 22);
            lblNombre.Text = "Nombre del fondo *";
            //
            // txtNombre
            //
            txtNombre.Location = new System.Drawing.Point(200, 18);
            txtNombre.Size = new System.Drawing.Size(320, 23);
            txtNombre.TabIndex = 1;
            txtNombre.MaxLength = 120;
            //
            // lblCampo
            //
            lblCampo.AutoSize = true;
            lblCampo.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblCampo.Location = new System.Drawing.Point(20, 58);
            lblCampo.Text = "Campo";
            //
            // txtCampo
            //
            txtCampo.Location = new System.Drawing.Point(200, 54);
            txtCampo.Size = new System.Drawing.Size(320, 23);
            txtCampo.TabIndex = 3;
            txtCampo.MaxLength = 120;
            //
            // lblComunidad
            //
            lblComunidad.AutoSize = true;
            lblComunidad.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblComunidad.Location = new System.Drawing.Point(20, 94);
            lblComunidad.Text = "Comunidad";
            //
            // txtComunidad
            //
            txtComunidad.Location = new System.Drawing.Point(200, 90);
            txtComunidad.Size = new System.Drawing.Size(320, 23);
            txtComunidad.TabIndex = 5;
            txtComunidad.MaxLength = 120;
            //
            // lblDistrito
            //
            lblDistrito.AutoSize = true;
            lblDistrito.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblDistrito.Location = new System.Drawing.Point(20, 130);
            lblDistrito.Text = "Distrito";
            //
            // txtDistrito
            //
            txtDistrito.Location = new System.Drawing.Point(200, 126);
            txtDistrito.Size = new System.Drawing.Size(320, 23);
            txtDistrito.TabIndex = 7;
            txtDistrito.MaxLength = 120;
            //
            // lblDueno
            //
            lblDueno.AutoSize = true;
            lblDueno.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblDueno.Location = new System.Drawing.Point(20, 166);
            lblDueno.Text = "Nombre del dueño *";
            //
            // txtDueno
            //
            txtDueno.Location = new System.Drawing.Point(200, 162);
            txtDueno.Size = new System.Drawing.Size(320, 23);
            txtDueno.TabIndex = 9;
            txtDueno.MaxLength = 120;
            //
            // FormFondoEditar
            //
            Name = "FormFondoEditar";
            ClientSize = new System.Drawing.Size(540, 314);
            lblTituloEdicion.Text = "Información general del fondo";
            Text = "SIGCA - Información general del fondo";
            pnlCampos.ResumeLayout(false);
            pnlCampos.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblCampo;
        private System.Windows.Forms.TextBox txtCampo;
        private System.Windows.Forms.Label lblComunidad;
        private System.Windows.Forms.TextBox txtComunidad;
        private System.Windows.Forms.Label lblDistrito;
        private System.Windows.Forms.TextBox txtDistrito;
        private System.Windows.Forms.Label lblDueno;
        private System.Windows.Forms.TextBox txtDueno;
    }
}
