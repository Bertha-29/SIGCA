#nullable disable
namespace SIGCA
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitulo = new System.Windows.Forms.Label();
            lblSubtitulo = new System.Windows.Forms.Label();
            lblUsuario = new System.Windows.Forms.Label();
            txtUsuario = new System.Windows.Forms.TextBox();
            lblClave = new System.Windows.Forms.Label();
            txtClave = new System.Windows.Forms.TextBox();
            btnIngresar = new System.Windows.Forms.Button();
            SuspendLayout();
            //
            // lblTitulo
            //
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new System.Drawing.Font("Segoe UI", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblTitulo.ForeColor = System.Drawing.Color.FromArgb(0, 89, 33);
            lblTitulo.Location = new System.Drawing.Point(165, 28);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new System.Drawing.Size(110, 46);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "SIGCA";
            //
            // lblSubtitulo
            //
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.ForeColor = System.Drawing.Color.DimGray;
            lblSubtitulo.Location = new System.Drawing.Point(76, 82);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new System.Drawing.Size(240, 15);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Sistema de Gestión y Control de Alpacas";
            //
            // lblUsuario
            //
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new System.Drawing.Point(75, 135);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new System.Drawing.Size(47, 15);
            lblUsuario.TabIndex = 2;
            lblUsuario.Text = "Usuario";
            //
            // txtUsuario
            //
            txtUsuario.Location = new System.Drawing.Point(75, 158);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new System.Drawing.Size(250, 23);
            txtUsuario.TabIndex = 3;
            //
            // lblClave
            //
            lblClave.AutoSize = true;
            lblClave.Location = new System.Drawing.Point(75, 198);
            lblClave.Name = "lblClave";
            lblClave.Size = new System.Drawing.Size(67, 15);
            lblClave.TabIndex = 4;
            lblClave.Text = "Contraseña";
            //
            // txtClave
            //
            txtClave.Location = new System.Drawing.Point(75, 221);
            txtClave.Name = "txtClave";
            txtClave.Size = new System.Drawing.Size(250, 23);
            txtClave.TabIndex = 5;
            txtClave.UseSystemPasswordChar = true;
            //
            // btnIngresar
            //
            btnIngresar.BackColor = System.Drawing.Color.FromArgb(0, 89, 33);
            btnIngresar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnIngresar.ForeColor = System.Drawing.Color.White;
            btnIngresar.Location = new System.Drawing.Point(75, 267);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new System.Drawing.Size(250, 36);
            btnIngresar.TabIndex = 6;
            btnIngresar.Text = "Ingresar";
            btnIngresar.UseVisualStyleBackColor = false;
            btnIngresar.Click += Ingresar;
            //
            // FormLogin
            //
            AcceptButton = btnIngresar;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(250, 253, 248);
            ClientSize = new System.Drawing.Size(440, 330);
            Controls.Add(lblTitulo);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblUsuario);
            Controls.Add(txtUsuario);
            Controls.Add(lblClave);
            Controls.Add(txtClave);
            Controls.Add(btnIngresar);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormLogin";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "SIGCA - Iniciar sesión";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.Label lblClave;
        private System.Windows.Forms.TextBox txtClave;
        private System.Windows.Forms.Button btnIngresar;
    }
}
