#nullable disable
namespace SIGCA
{
    partial class FormVentasAlpacas
    {
        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblAnimal = new System.Windows.Forms.Label();
            txtAnimal = new System.Windows.Forms.TextBox();
            lblModalidad = new System.Windows.Forms.Label();
            cboModalidad = new System.Windows.Forms.ComboBox();
            lblPeriodo = new System.Windows.Forms.Label();
            dtpPeriodoDesde = new System.Windows.Forms.DateTimePicker();
            lblPeriodoHasta = new System.Windows.Forms.Label();
            dtpPeriodoHasta = new System.Windows.Forms.DateTimePicker();
            btnBuscar = new System.Windows.Forms.Button();
            btnMostrarTodos = new System.Windows.Forms.Button();
            pnlBusqueda.SuspendLayout();
            SuspendLayout();
            //
            // pnlBusqueda
            //
            pnlBusqueda.Controls.Add(lblAnimal);
            pnlBusqueda.Controls.Add(txtAnimal);
            pnlBusqueda.Controls.Add(lblModalidad);
            pnlBusqueda.Controls.Add(cboModalidad);
            pnlBusqueda.Controls.Add(lblPeriodo);
            pnlBusqueda.Controls.Add(dtpPeriodoDesde);
            pnlBusqueda.Controls.Add(lblPeriodoHasta);
            pnlBusqueda.Controls.Add(dtpPeriodoHasta);
            pnlBusqueda.Controls.Add(btnBuscar);
            pnlBusqueda.Controls.Add(btnMostrarTodos);
            //
            // lblAnimal
            //
            lblAnimal.AutoSize = true;
            lblAnimal.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblAnimal.Location = new System.Drawing.Point(12, 34);
            lblAnimal.Text = "Arete o nombre:";
            //
            // txtAnimal
            //
            txtAnimal.Location = new System.Drawing.Point(12, 53);
            txtAnimal.Size = new System.Drawing.Size(200, 23);
            //
            // lblModalidad
            //
            lblModalidad.AutoSize = true;
            lblModalidad.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblModalidad.Location = new System.Drawing.Point(226, 34);
            lblModalidad.Text = "Modalidad:";
            //
            // cboModalidad
            //
            cboModalidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboModalidad.Items.AddRange(new object[] {"Todos", "Parado", "Para carne"});
            cboModalidad.Location = new System.Drawing.Point(226, 53);
            cboModalidad.Size = new System.Drawing.Size(120, 23);
            cboModalidad.SelectedIndex = 0;
            //
            // lblPeriodo
            //
            lblPeriodo.AutoSize = true;
            lblPeriodo.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblPeriodo.Location = new System.Drawing.Point(360, 34);
            lblPeriodo.Text = "Fecha desde:";
            //
            // dtpPeriodoDesde
            //
            dtpPeriodoDesde.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpPeriodoDesde.CustomFormat = "dd/MM/yyyy";
            dtpPeriodoDesde.ShowCheckBox = true;
            dtpPeriodoDesde.Checked = false;
            dtpPeriodoDesde.Location = new System.Drawing.Point(360, 53);
            dtpPeriodoDesde.Size = new System.Drawing.Size(118, 23);
            //
            // lblPeriodoHasta
            //
            lblPeriodoHasta.AutoSize = true;
            lblPeriodoHasta.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblPeriodoHasta.Location = new System.Drawing.Point(486, 34);
            lblPeriodoHasta.Text = "Hasta:";
            //
            // dtpPeriodoHasta
            //
            dtpPeriodoHasta.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpPeriodoHasta.CustomFormat = "dd/MM/yyyy";
            dtpPeriodoHasta.ShowCheckBox = true;
            dtpPeriodoHasta.Checked = false;
            dtpPeriodoHasta.Location = new System.Drawing.Point(486, 53);
            dtpPeriodoHasta.Size = new System.Drawing.Size(118, 23);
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
            btnBuscar.Location = new System.Drawing.Point(618, 52);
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
            btnMostrarTodos.Location = new System.Drawing.Point(716, 52);
            btnMostrarTodos.Size = new System.Drawing.Size(120, 26);
            btnMostrarTodos.Text = "Mostrar Todos";
            btnMostrarTodos.TabIndex = 91;
            btnMostrarTodos.Click += btnMostrarTodos_Click;
            //
            // FormVentasAlpacas
            //
            AcceptButton = btnBuscar;
            Name = "FormVentasAlpacas";
            Text = "SIGCA - Ventas de Alpacas";
            lblTitulo.Text = "Ventas de Alpacas";
            lblSubtitulo.Text = "Venta de alpacas: animal, modalidad, peso y monto (tabla ventas_alpacas)";
            lblBusquedaTitulo.Text = "Buscar Venta";
            lblListaTitulo.Text = "Lista de Ventas de Alpacas";
            pnlBusqueda.Height = 93;
            btnNuevo.Text = "Nueva Venta";
            pnlBusqueda.ResumeLayout(false);
            pnlBusqueda.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblAnimal;
        private System.Windows.Forms.TextBox txtAnimal;
        private System.Windows.Forms.Label lblModalidad;
        private System.Windows.Forms.ComboBox cboModalidad;
        private System.Windows.Forms.Label lblPeriodo;
        private System.Windows.Forms.DateTimePicker dtpPeriodoDesde;
        private System.Windows.Forms.Label lblPeriodoHasta;
        private System.Windows.Forms.DateTimePicker dtpPeriodoHasta;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnMostrarTodos;
    }
}
