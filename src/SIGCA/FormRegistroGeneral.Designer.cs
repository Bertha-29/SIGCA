#nullable disable
namespace SIGCA
{
    partial class FormRegistroGeneral
    {
        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblArete = new System.Windows.Forms.Label();
            txtArete = new System.Windows.Forms.TextBox();
            lblNombre = new System.Windows.Forms.Label();
            txtNombre = new System.Windows.Forms.TextBox();
            lblSexo = new System.Windows.Forms.Label();
            cboSexo = new System.Windows.Forms.ComboBox();
            lblEstado = new System.Windows.Forms.Label();
            cboEstado = new System.Windows.Forms.ComboBox();
            lblRaza = new System.Windows.Forms.Label();
            cboRaza = new System.Windows.Forms.ComboBox();
            lblColor = new System.Windows.Forms.Label();
            cboColor = new System.Windows.Forms.ComboBox();
            lblEdad = new System.Windows.Forms.Label();
            nudEdadMin = new System.Windows.Forms.NumericUpDown();
            lblEdadA = new System.Windows.Forms.Label();
            nudEdadMax = new System.Windows.Forms.NumericUpDown();
            btnBuscar = new System.Windows.Forms.Button();
            btnMostrarTodos = new System.Windows.Forms.Button();
            pnlBusqueda.SuspendLayout();
            SuspendLayout();
            //
            // pnlBusqueda
            //
            pnlBusqueda.Controls.Add(lblArete);
            pnlBusqueda.Controls.Add(txtArete);
            pnlBusqueda.Controls.Add(lblNombre);
            pnlBusqueda.Controls.Add(txtNombre);
            pnlBusqueda.Controls.Add(lblSexo);
            pnlBusqueda.Controls.Add(cboSexo);
            pnlBusqueda.Controls.Add(lblEstado);
            pnlBusqueda.Controls.Add(cboEstado);
            pnlBusqueda.Controls.Add(lblRaza);
            pnlBusqueda.Controls.Add(cboRaza);
            pnlBusqueda.Controls.Add(lblColor);
            pnlBusqueda.Controls.Add(cboColor);
            pnlBusqueda.Controls.Add(lblEdad);
            pnlBusqueda.Controls.Add(nudEdadMin);
            pnlBusqueda.Controls.Add(lblEdadA);
            pnlBusqueda.Controls.Add(nudEdadMax);
            pnlBusqueda.Controls.Add(btnBuscar);
            pnlBusqueda.Controls.Add(btnMostrarTodos);
            //
            // lblArete
            //
            lblArete.AutoSize = true;
            lblArete.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblArete.Location = new System.Drawing.Point(12, 34);
            lblArete.Text = "Arete o Código:";
            //
            // txtArete
            //
            txtArete.Location = new System.Drawing.Point(12, 53);
            txtArete.Size = new System.Drawing.Size(150, 23);
            //
            // lblNombre
            //
            lblNombre.AutoSize = true;
            lblNombre.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblNombre.Location = new System.Drawing.Point(176, 34);
            lblNombre.Text = "Nombre:";
            //
            // txtNombre
            //
            txtNombre.Location = new System.Drawing.Point(176, 53);
            txtNombre.Size = new System.Drawing.Size(170, 23);
            //
            // lblSexo
            //
            lblSexo.AutoSize = true;
            lblSexo.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblSexo.Location = new System.Drawing.Point(360, 34);
            lblSexo.Text = "Sexo:";
            //
            // cboSexo
            //
            cboSexo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboSexo.Items.AddRange(new object[] {"Todos", "Hembra", "Macho"});
            cboSexo.Location = new System.Drawing.Point(360, 53);
            cboSexo.Size = new System.Drawing.Size(120, 23);
            cboSexo.SelectedIndex = 0;
            //
            // lblEstado
            //
            lblEstado.AutoSize = true;
            lblEstado.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblEstado.Location = new System.Drawing.Point(494, 34);
            lblEstado.Text = "Estado:";
            //
            // cboEstado
            //
            cboEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboEstado.Items.AddRange(new object[] {"Todos", "Activa", "Vendida", "Fallecida", "Perdida"});
            cboEstado.Location = new System.Drawing.Point(494, 53);
            cboEstado.Size = new System.Drawing.Size(120, 23);
            cboEstado.SelectedIndex = 0;
            //
            // lblRaza
            //
            lblRaza.AutoSize = true;
            lblRaza.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblRaza.Location = new System.Drawing.Point(12, 88);
            lblRaza.Text = "Raza:";
            //
            // cboRaza
            //
            cboRaza.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboRaza.Items.AddRange(new object[] {"Todos", "Huacayo", "Suri"});
            cboRaza.Location = new System.Drawing.Point(12, 107);
            cboRaza.Size = new System.Drawing.Size(150, 23);
            cboRaza.SelectedIndex = 0;
            //
            // lblColor
            //
            lblColor.AutoSize = true;
            lblColor.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblColor.Location = new System.Drawing.Point(176, 88);
            lblColor.Text = "Color:";
            //
            // cboColor
            //
            cboColor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboColor.Items.AddRange(new object[] {"Todos"});
            cboColor.Location = new System.Drawing.Point(176, 107);
            cboColor.Size = new System.Drawing.Size(170, 23);
            cboColor.SelectedIndex = 0;
            //
            // lblEdad
            //
            lblEdad.AutoSize = true;
            lblEdad.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblEdad.Location = new System.Drawing.Point(360, 88);
            lblEdad.Text = "Edad (años):";
            //
            // nudEdadMin
            //
            nudEdadMin.Location = new System.Drawing.Point(360, 107);
            nudEdadMin.Size = new System.Drawing.Size(58, 23);
            nudEdadMin.Maximum = new decimal(new int[] {99, 0, 0, 0});
            //
            // lblEdadA
            //
            lblEdadA.AutoSize = true;
            lblEdadA.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblEdadA.Location = new System.Drawing.Point(424, 111);
            lblEdadA.Text = "a";
            //
            // nudEdadMax
            //
            nudEdadMax.Location = new System.Drawing.Point(440, 107);
            nudEdadMax.Size = new System.Drawing.Size(58, 23);
            nudEdadMax.Maximum = new decimal(new int[] {99, 0, 0, 0});
            nudEdadMax.Value = new decimal(new int[] {20, 0, 0, 0});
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
            btnBuscar.Location = new System.Drawing.Point(514, 106);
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
            btnMostrarTodos.Location = new System.Drawing.Point(612, 106);
            btnMostrarTodos.Size = new System.Drawing.Size(120, 26);
            btnMostrarTodos.Text = "Mostrar Todos";
            btnMostrarTodos.TabIndex = 91;
            btnMostrarTodos.Click += btnMostrarTodos_Click;
            //
            // FormRegistroGeneral
            //
            AcceptButton = btnBuscar;
            Name = "FormRegistroGeneral";
            Text = "SIGCA - Registro General de Alpacas";
            lblTitulo.Text = "Registro General de Alpacas";
            lblSubtitulo.Text = "Administra la información de tus alpacas";
            lblBusquedaTitulo.Text = "Buscar Alpaca";
            lblListaTitulo.Text = "Lista de Alpacas";
            pnlBusqueda.Height = 147;
            btnNuevo.Text = "Nuevo Registro";
            pnlBusqueda.ResumeLayout(false);
            pnlBusqueda.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblArete;
        private System.Windows.Forms.TextBox txtArete;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblSexo;
        private System.Windows.Forms.ComboBox cboSexo;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ComboBox cboEstado;
        private System.Windows.Forms.Label lblRaza;
        private System.Windows.Forms.ComboBox cboRaza;
        private System.Windows.Forms.Label lblColor;
        private System.Windows.Forms.ComboBox cboColor;
        private System.Windows.Forms.Label lblEdad;
        private System.Windows.Forms.NumericUpDown nudEdadMin;
        private System.Windows.Forms.Label lblEdadA;
        private System.Windows.Forms.NumericUpDown nudEdadMax;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnMostrarTodos;
    }
}
