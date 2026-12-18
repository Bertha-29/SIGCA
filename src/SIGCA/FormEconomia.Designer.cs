#nullable disable
namespace SIGCA
{
    partial class FormEconomia
    {
        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTexto = new System.Windows.Forms.Label();
            txtTexto = new System.Windows.Forms.TextBox();
            lblTipo = new System.Windows.Forms.Label();
            cboTipo = new System.Windows.Forms.ComboBox();
            lblCategoria = new System.Windows.Forms.Label();
            cboCategoria = new System.Windows.Forms.ComboBox();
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
            pnlBusqueda.Controls.Add(lblTexto);
            pnlBusqueda.Controls.Add(txtTexto);
            pnlBusqueda.Controls.Add(lblTipo);
            pnlBusqueda.Controls.Add(cboTipo);
            pnlBusqueda.Controls.Add(lblCategoria);
            pnlBusqueda.Controls.Add(cboCategoria);
            pnlBusqueda.Controls.Add(lblPeriodo);
            pnlBusqueda.Controls.Add(dtpPeriodoDesde);
            pnlBusqueda.Controls.Add(lblPeriodoHasta);
            pnlBusqueda.Controls.Add(dtpPeriodoHasta);
            pnlBusqueda.Controls.Add(btnBuscar);
            pnlBusqueda.Controls.Add(btnMostrarTodos);
            //
            // lblTexto
            //
            lblTexto.AutoSize = true;
            lblTexto.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblTexto.Location = new System.Drawing.Point(12, 34);
            lblTexto.Text = "Descripción:";
            //
            // txtTexto
            //
            txtTexto.Location = new System.Drawing.Point(12, 53);
            txtTexto.Size = new System.Drawing.Size(200, 23);
            //
            // lblTipo
            //
            lblTipo.AutoSize = true;
            lblTipo.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblTipo.Location = new System.Drawing.Point(226, 34);
            lblTipo.Text = "Tipo:";
            //
            // cboTipo
            //
            cboTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboTipo.Items.AddRange(new object[] {"Todos", "Ingreso", "Egreso"});
            cboTipo.Location = new System.Drawing.Point(226, 53);
            cboTipo.Size = new System.Drawing.Size(110, 23);
            cboTipo.SelectedIndex = 0;
            //
            // lblCategoria
            //
            lblCategoria.AutoSize = true;
            lblCategoria.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblCategoria.Location = new System.Drawing.Point(350, 34);
            lblCategoria.Text = "Categoría:";
            //
            // cboCategoria
            //
            cboCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboCategoria.Items.AddRange(new object[] {"Todos", "Medicamento", "Compra de alpaca", "Venta de alpaca", "Venta de fibra", "Otros"});
            cboCategoria.Location = new System.Drawing.Point(350, 53);
            cboCategoria.Size = new System.Drawing.Size(150, 23);
            cboCategoria.SelectedIndex = 0;
            //
            // lblPeriodo
            //
            lblPeriodo.AutoSize = true;
            lblPeriodo.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblPeriodo.Location = new System.Drawing.Point(514, 34);
            lblPeriodo.Text = "Fecha desde:";
            //
            // dtpPeriodoDesde
            //
            dtpPeriodoDesde.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpPeriodoDesde.CustomFormat = "dd/MM/yyyy";
            dtpPeriodoDesde.ShowCheckBox = true;
            dtpPeriodoDesde.Checked = false;
            dtpPeriodoDesde.Location = new System.Drawing.Point(514, 53);
            dtpPeriodoDesde.Size = new System.Drawing.Size(118, 23);
            //
            // lblPeriodoHasta
            //
            lblPeriodoHasta.AutoSize = true;
            lblPeriodoHasta.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblPeriodoHasta.Location = new System.Drawing.Point(640, 34);
            lblPeriodoHasta.Text = "Hasta:";
            //
            // dtpPeriodoHasta
            //
            dtpPeriodoHasta.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpPeriodoHasta.CustomFormat = "dd/MM/yyyy";
            dtpPeriodoHasta.ShowCheckBox = true;
            dtpPeriodoHasta.Checked = false;
            dtpPeriodoHasta.Location = new System.Drawing.Point(640, 53);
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
            btnBuscar.Location = new System.Drawing.Point(12, 106);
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
            btnMostrarTodos.Location = new System.Drawing.Point(110, 106);
            btnMostrarTodos.Size = new System.Drawing.Size(120, 26);
            btnMostrarTodos.Text = "Mostrar Todos";
            btnMostrarTodos.TabIndex = 91;
            btnMostrarTodos.Click += btnMostrarTodos_Click;
            //
            // FormEconomia
            //
            AcceptButton = btnBuscar;
            Name = "FormEconomia";
            Text = "SIGCA - Registro de Economía";
            lblTitulo.Text = "Registro de Economía";
            lblSubtitulo.Text = "Ingresos, egresos, ventas de alpacas y ventas de fibra";
            lblBusquedaTitulo.Text = "Buscar Movimiento";
            lblListaTitulo.Text = "Lista de Movimientos Económicos";
            pnlBusqueda.Height = 147;
            btnNuevo.Text = "Nuevo Movimiento";
            pnlBusqueda.ResumeLayout(false);
            pnlBusqueda.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTexto;
        private System.Windows.Forms.TextBox txtTexto;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.ComboBox cboTipo;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.ComboBox cboCategoria;
        private System.Windows.Forms.Label lblPeriodo;
        private System.Windows.Forms.DateTimePicker dtpPeriodoDesde;
        private System.Windows.Forms.Label lblPeriodoHasta;
        private System.Windows.Forms.DateTimePicker dtpPeriodoHasta;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnMostrarTodos;
    }
}
