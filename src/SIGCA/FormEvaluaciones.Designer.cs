#nullable disable
namespace SIGCA
{
    partial class FormEvaluaciones
    {
        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblHembra = new System.Windows.Forms.Label();
            txtHembra = new System.Windows.Forms.TextBox();
            lblTipo = new System.Windows.Forms.Label();
            cboTipo = new System.Windows.Forms.ComboBox();
            lblResultado = new System.Windows.Forms.Label();
            cboResultado = new System.Windows.Forms.ComboBox();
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
            pnlBusqueda.Controls.Add(lblHembra);
            pnlBusqueda.Controls.Add(txtHembra);
            pnlBusqueda.Controls.Add(lblTipo);
            pnlBusqueda.Controls.Add(cboTipo);
            pnlBusqueda.Controls.Add(lblResultado);
            pnlBusqueda.Controls.Add(cboResultado);
            pnlBusqueda.Controls.Add(lblPeriodo);
            pnlBusqueda.Controls.Add(dtpPeriodoDesde);
            pnlBusqueda.Controls.Add(lblPeriodoHasta);
            pnlBusqueda.Controls.Add(dtpPeriodoHasta);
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
            // lblTipo
            //
            lblTipo.AutoSize = true;
            lblTipo.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblTipo.Location = new System.Drawing.Point(246, 34);
            lblTipo.Text = "Tipo:";
            //
            // cboTipo
            //
            cboTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboTipo.Items.AddRange(new object[] {"Todos", "15_dias", "posterior", "general"});
            cboTipo.Location = new System.Drawing.Point(246, 53);
            cboTipo.Size = new System.Drawing.Size(120, 23);
            cboTipo.SelectedIndex = 0;
            //
            // lblResultado
            //
            lblResultado.AutoSize = true;
            lblResultado.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblResultado.Location = new System.Drawing.Point(380, 34);
            lblResultado.Text = "Resultado:";
            //
            // cboResultado
            //
            cboResultado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboResultado.Items.AddRange(new object[] {"Todos", "Preñada", "Vacia", "Aborto", "Pendiente"});
            cboResultado.Location = new System.Drawing.Point(380, 53);
            cboResultado.Size = new System.Drawing.Size(120, 23);
            cboResultado.SelectedIndex = 0;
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
            // FormEvaluaciones
            //
            AcceptButton = btnBuscar;
            Name = "FormEvaluaciones";
            Text = "SIGCA - Evaluaciones de Empadre";
            lblTitulo.Text = "Evaluaciones de Empadre";
            lblSubtitulo.Text = "Revisiones a los 15 días, posteriores y evaluación general";
            lblBusquedaTitulo.Text = "Buscar Evaluación";
            lblListaTitulo.Text = "Lista de Evaluaciones";
            pnlBusqueda.Height = 147;
            btnNuevo.Text = "Nueva Evaluación";
            pnlBusqueda.ResumeLayout(false);
            pnlBusqueda.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblHembra;
        private System.Windows.Forms.TextBox txtHembra;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.ComboBox cboTipo;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.ComboBox cboResultado;
        private System.Windows.Forms.Label lblPeriodo;
        private System.Windows.Forms.DateTimePicker dtpPeriodoDesde;
        private System.Windows.Forms.Label lblPeriodoHasta;
        private System.Windows.Forms.DateTimePicker dtpPeriodoHasta;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnMostrarTodos;
    }
}
