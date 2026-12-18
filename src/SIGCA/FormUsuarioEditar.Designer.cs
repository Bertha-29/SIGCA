#nullable disable
namespace SIGCA
{
    partial class FormUsuarioEditar
    {
        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblUsuario = new System.Windows.Forms.Label();
            txtUsuario = new System.Windows.Forms.TextBox();
            lblClave = new System.Windows.Forms.Label();
            txtClave = new System.Windows.Forms.TextBox();
            lblAyudaClave = new System.Windows.Forms.Label();
            lblRol = new System.Windows.Forms.Label();
            cboRol = new System.Windows.Forms.ComboBox();
            lblActivo = new System.Windows.Forms.Label();
            chkActivo = new System.Windows.Forms.CheckBox();
            pnlCampos.SuspendLayout();
            SuspendLayout();
            //
            // pnlCampos
            //
            pnlCampos.Controls.Add(lblUsuario);
            pnlCampos.Controls.Add(txtUsuario);
            pnlCampos.Controls.Add(lblClave);
            pnlCampos.Controls.Add(txtClave);
            pnlCampos.Controls.Add(lblAyudaClave);
            pnlCampos.Controls.Add(lblRol);
            pnlCampos.Controls.Add(cboRol);
            pnlCampos.Controls.Add(lblActivo);
            pnlCampos.Controls.Add(chkActivo);
            //
            // lblUsuario
            //
            lblUsuario.AutoSize = true;
            lblUsuario.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblUsuario.Location = new System.Drawing.Point(20, 22);
            lblUsuario.Text = "Nombre de usuario *";
            //
            // txtUsuario
            //
            txtUsuario.Location = new System.Drawing.Point(200, 18);
            txtUsuario.Size = new System.Drawing.Size(320, 23);
            txtUsuario.TabIndex = 1;
            txtUsuario.MaxLength = 50;
            //
            // lblClave
            //
            lblClave.AutoSize = true;
            lblClave.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblClave.Location = new System.Drawing.Point(20, 58);
            lblClave.Text = "Contraseña";
            //
            // txtClave
            //
            txtClave.Location = new System.Drawing.Point(200, 54);
            txtClave.Size = new System.Drawing.Size(320, 23);
            txtClave.TabIndex = 3;
            txtClave.MaxLength = 72;
            txtClave.UseSystemPasswordChar = true;
            //
            // lblAyudaClave
            //
            lblAyudaClave.AutoSize = true;
            lblAyudaClave.ForeColor = System.Drawing.Color.DimGray;
            lblAyudaClave.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            lblAyudaClave.Location = new System.Drawing.Point(200, 80);
            lblAyudaClave.Text = "(al editar, déjala vacía para conservar la actual)";
            //
            // lblRol
            //
            lblRol.AutoSize = true;
            lblRol.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblRol.Location = new System.Drawing.Point(20, 108);
            lblRol.Text = "Rol *";
            //
            // cboRol
            //
            cboRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboRol.Items.AddRange(new object[] {"Administrador", "Usuario"});
            cboRol.Location = new System.Drawing.Point(200, 104);
            cboRol.Size = new System.Drawing.Size(160, 23);
            cboRol.TabIndex = 6;
            //
            // lblActivo
            //
            lblActivo.AutoSize = true;
            lblActivo.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblActivo.Location = new System.Drawing.Point(20, 144);
            lblActivo.Text = "Estado de la cuenta";
            //
            // chkActivo
            //
            chkActivo.AutoSize = true;
            chkActivo.Checked = true;
            chkActivo.CheckState = System.Windows.Forms.CheckState.Checked;
            chkActivo.Location = new System.Drawing.Point(200, 142);
            chkActivo.Text = "Cuenta activa";
            chkActivo.TabIndex = 8;
            //
            // FormUsuarioEditar
            //
            Name = "FormUsuarioEditar";
            ClientSize = new System.Drawing.Size(540, 292);
            lblTituloEdicion.Text = "Nuevo usuario";
            Text = "SIGCA - Nuevo usuario";
            pnlCampos.ResumeLayout(false);
            pnlCampos.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.Label lblClave;
        private System.Windows.Forms.TextBox txtClave;
        private System.Windows.Forms.Label lblAyudaClave;
        private System.Windows.Forms.Label lblRol;
        private System.Windows.Forms.ComboBox cboRol;
        private System.Windows.Forms.Label lblActivo;
        private System.Windows.Forms.CheckBox chkActivo;
    }
}
