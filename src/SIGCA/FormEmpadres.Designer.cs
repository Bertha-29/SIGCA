#nullable disable
namespace SIGCA
{
    partial class FormEmpadres
    {
        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblHembra = new System.Windows.Forms.Label();
            txtHembra = new System.Windows.Forms.TextBox();
            lblTemporada = new System.Windows.Forms.Label();
            txtTemporada = new System.Windows.Forms.TextBox();
            btnBuscar = new System.Windows.Forms.Button();
            btnMostrarTodos = new System.Windows.Forms.Button();
            pnlBusqueda.SuspendLayout();
            SuspendLayout();
            //
            // pnlBusqueda
            //
            pnlBusqueda.Controls.Add(lblHembra);
            pnlBusqueda.Controls.Add(txtHembra);
            pnlBusqueda.Controls.Add(lblTemporada);
            pnlBusqueda.Controls.Add(txtTemporada);
            pnlBusqueda.Controls.Add(btnBuscar);
            pnlBusqueda.Controls.Add(btnMostrarTodos);
            //
            // lblHembra
            //
            lblHembra.AutoSize = true;
            lblHembra.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblHembra.Location = new System.Drawing.Point(12, 34);
            lblHembra.Text = "Arete o nombre de la hembra:";
            //
            // txtHembra
            //
            txtHembra.Location = new System.Drawing.Point(12, 53);
            txtHembra.Size = new System.Drawing.Size(220, 23);
            //
            // lblTemporada
            //
            lblTemporada.AutoSize = true;
            lblTemporada.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblTemporada.Location = new System.Drawing.Point(246, 34);
            lblTemporada.Text = "Temporada (año):";
            //
            // txtTemporada
            //
            txtTemporada.Location = new System.Drawing.Point(246, 53);
            txtTemporada.Size = new System.Drawing.Size(120, 23);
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
            btnBuscar.Location = new System.Drawing.Point(380, 52);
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
            btnMostrarTodos.Location = new System.Drawing.Point(478, 52);
            btnMostrarTodos.Size = new System.Drawing.Size(120, 26);
            btnMostrarTodos.Text = "Mostrar Todos";
            btnMostrarTodos.TabIndex = 91;
            btnMostrarTodos.Click += btnMostrarTodos_Click;
            //
            // FormEmpadres
            //
            AcceptButton = btnBuscar;
            Name = "FormEmpadres";
            Text = "SIGCA - Registro de Empadres";
            lblTitulo.Text = "Registro de Empadres";
            lblSubtitulo.Text = "Ficha de empadre de cada hembra por temporada";
            lblBusquedaTitulo.Text = "Buscar Empadre";
            lblListaTitulo.Text = "Lista de Empadres";
            pnlBusqueda.Height = 93;
            btnNuevo.Text = "Nuevo Empadre";
            pnlBusqueda.ResumeLayout(false);
            pnlBusqueda.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblHembra;
        private System.Windows.Forms.TextBox txtHembra;
        private System.Windows.Forms.Label lblTemporada;
        private System.Windows.Forms.TextBox txtTemporada;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnMostrarTodos;
    }
}
