#nullable disable
namespace SIGCA
{
    partial class FormUsuarios
    {
        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblUsuario = new System.Windows.Forms.Label();
            txtUsuario = new System.Windows.Forms.TextBox();
            lblRol = new System.Windows.Forms.Label();
            cboRol = new System.Windows.Forms.ComboBox();
            lblEstado = new System.Windows.Forms.Label();
            cboEstado = new System.Windows.Forms.ComboBox();
            btnBuscar = new System.Windows.Forms.Button();
            btnMostrarTodos = new System.Windows.Forms.Button();
            pnlBusqueda.SuspendLayout();
            SuspendLayout();
            //
            // pnlBusqueda
            //
            pnlBusqueda.Controls.Add(lblUsuario);
            pnlBusqueda.Controls.Add(txtUsuario);
            pnlBusqueda.Controls.Add(lblRol);
            pnlBusqueda.Controls.Add(cboRol);
            pnlBusqueda.Controls.Add(lblEstado);
            pnlBusqueda.Controls.Add(cboEstado);
            pnlBusqueda.Controls.Add(btnBuscar);
            pnlBusqueda.Controls.Add(btnMostrarTodos);
            //
            // lblUsuario
            //
            lblUsuario.AutoSize = true;
            lblUsuario.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblUsuario.Location = new System.Drawing.Point(12, 34);
            lblUsuario.Text = "Usuario:";
            //
            // txtUsuario
            //
            txtUsuario.Location = new System.Drawing.Point(12, 53);
            txtUsuario.Size = new System.Drawing.Size(200, 23);
            //
            // lblRol
            //
            lblRol.AutoSize = true;
            lblRol.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblRol.Location = new System.Drawing.Point(226, 34);
            lblRol.Text = "Rol:";
            //
            // cboRol
            //
            cboRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboRol.Items.AddRange(new object[] {"Todos", "Administrador", "Usuario"});
            cboRol.Location = new System.Drawing.Point(226, 53);
            cboRol.Size = new System.Drawing.Size(140, 23);
            cboRol.SelectedIndex = 0;
            //
            // lblEstado
            //
            lblEstado.AutoSize = true;
            lblEstado.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblEstado.Location = new System.Drawing.Point(380, 34);
            lblEstado.Text = "Estado:";
            //
            // cboEstado
            //
            cboEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboEstado.Items.AddRange(new object[] {"Todos", "Activo", "Inactivo"});
            cboEstado.Location = new System.Drawing.Point(380, 53);
            cboEstado.Size = new System.Drawing.Size(120, 23);
            cboEstado.SelectedIndex = 0;
            //
            // btnBuscar
            //
            btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnBuscar.BackColor = System.Drawing.Color.FromArgb(229, 246, 218);
            btnBuscar.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            btnBuscar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(120, 180, 110);
            btnBuscar.FlatAppearance.BorderSize = 1;
            btnBuscar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnBuscar.Location = new System.Drawing.Point(514, 52);
            btnBuscar.Size = new System.Drawing.Size(90, 26);
            btnBuscar.Text = "Buscar";
            btnBuscar.TabIndex = 90;
            btnBuscar.Click += btnBuscar_Click;
            //
            // btnMostrarTodos
            //
            btnMostrarTodos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnMostrarTodos.BackColor = System.Drawing.Color.FromArgb(229, 246, 218);
            btnMostrarTodos.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            btnMostrarTodos.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(120, 180, 110);
            btnMostrarTodos.FlatAppearance.BorderSize = 1;
            btnMostrarTodos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            btnMostrarTodos.UseVisualStyleBackColor = false;
            btnMostrarTodos.Cursor = System.Windows.Forms.Cursors.Hand;
            btnMostrarTodos.Location = new System.Drawing.Point(612, 52);
            btnMostrarTodos.Size = new System.Drawing.Size(120, 26);
            btnMostrarTodos.Text = "Mostrar Todos";
            btnMostrarTodos.TabIndex = 91;
            btnMostrarTodos.Click += btnMostrarTodos_Click;
            //
            // FormUsuarios
            //
            AcceptButton = btnBuscar;
            Name = "FormUsuarios";
            Text = "SIGCA - Gestión de Usuarios";
            lblTitulo.Text = "Gestión de Usuarios";
            lblSubtitulo.Text = "Cuentas de acceso, roles y estado (solo Administrador)";
            lblBusquedaTitulo.Text = "Buscar Usuario";
            lblListaTitulo.Text = "Lista de Usuarios";
            pnlBusqueda.Height = 93;
            btnNuevo.Text = "Nuevo Usuario";
            btnEliminar.Text = "Activar / Desactivar";
            pnlBusqueda.ResumeLayout(false);
            pnlBusqueda.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.Label lblRol;
        private System.Windows.Forms.ComboBox cboRol;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ComboBox cboEstado;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnMostrarTodos;
    }
}
