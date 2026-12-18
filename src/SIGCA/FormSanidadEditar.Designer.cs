#nullable disable
namespace SIGCA
{
    partial class FormSanidadEditar
    {
        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblFecha = new System.Windows.Forms.Label();
            dtpFecha = new System.Windows.Forms.DateTimePicker();
            lblTipo = new System.Windows.Forms.Label();
            cboTipo = new System.Windows.Forms.ComboBox();
            lblMotivo = new System.Windows.Forms.Label();
            txtMotivo = new System.Windows.Forms.TextBox();
            lblProducto = new System.Windows.Forms.Label();
            txtProducto = new System.Windows.Forms.TextBox();
            lblResponsable = new System.Windows.Forms.Label();
            txtResponsable = new System.Windows.Forms.TextBox();
            lblObservacion = new System.Windows.Forms.Label();
            txtObservacion = new System.Windows.Forms.TextBox();
            lblAlpacas = new System.Windows.Forms.Label();
            txtFiltro = new System.Windows.Forms.TextBox();
            lblFiltro = new System.Windows.Forms.Label();
            clbAlpacas = new System.Windows.Forms.CheckedListBox();
            lblCuenta = new System.Windows.Forms.Label();
            pnlCampos.SuspendLayout();
            SuspendLayout();
            //
            // pnlCampos
            //
            pnlCampos.Controls.Add(lblFecha);
            pnlCampos.Controls.Add(dtpFecha);
            pnlCampos.Controls.Add(lblTipo);
            pnlCampos.Controls.Add(cboTipo);
            pnlCampos.Controls.Add(lblMotivo);
            pnlCampos.Controls.Add(txtMotivo);
            pnlCampos.Controls.Add(lblProducto);
            pnlCampos.Controls.Add(txtProducto);
            pnlCampos.Controls.Add(lblResponsable);
            pnlCampos.Controls.Add(txtResponsable);
            pnlCampos.Controls.Add(lblObservacion);
            pnlCampos.Controls.Add(txtObservacion);
            pnlCampos.Controls.Add(lblAlpacas);
            pnlCampos.Controls.Add(txtFiltro);
            pnlCampos.Controls.Add(lblFiltro);
            pnlCampos.Controls.Add(clbAlpacas);
            pnlCampos.Controls.Add(lblCuenta);
            //
            // lblFecha
            //
            lblFecha.AutoSize = true;
            lblFecha.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblFecha.Location = new System.Drawing.Point(20, 22);
            lblFecha.Text = "Fecha de atención *";
            //
            // dtpFecha
            //
            dtpFecha.CustomFormat = "dd/MM/yyyy";
            dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpFecha.Location = new System.Drawing.Point(200, 18);
            dtpFecha.Size = new System.Drawing.Size(140, 23);
            dtpFecha.TabIndex = 1;
            //
            // lblTipo
            //
            lblTipo.AutoSize = true;
            lblTipo.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblTipo.Location = new System.Drawing.Point(20, 58);
            lblTipo.Text = "Tipo de atención *";
            //
            // cboTipo
            //
            cboTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboTipo.Items.AddRange(new object[] {"", "Grupal", "Individual"});
            cboTipo.Location = new System.Drawing.Point(200, 54);
            cboTipo.Size = new System.Drawing.Size(160, 23);
            cboTipo.TabIndex = 3;
            //
            // lblMotivo
            //
            lblMotivo.AutoSize = true;
            lblMotivo.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblMotivo.Location = new System.Drawing.Point(20, 94);
            lblMotivo.Text = "Motivo o diagnóstico *";
            //
            // txtMotivo
            //
            txtMotivo.Location = new System.Drawing.Point(200, 90);
            txtMotivo.Size = new System.Drawing.Size(320, 23);
            txtMotivo.TabIndex = 5;
            txtMotivo.MaxLength = 150;
            //
            // lblProducto
            //
            lblProducto.AutoSize = true;
            lblProducto.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblProducto.Location = new System.Drawing.Point(20, 130);
            lblProducto.Text = "Producto o medicamento";
            //
            // txtProducto
            //
            txtProducto.Location = new System.Drawing.Point(200, 126);
            txtProducto.Size = new System.Drawing.Size(320, 23);
            txtProducto.TabIndex = 7;
            txtProducto.MaxLength = 150;
            //
            // lblResponsable
            //
            lblResponsable.AutoSize = true;
            lblResponsable.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblResponsable.Location = new System.Drawing.Point(20, 166);
            lblResponsable.Text = "Responsable";
            //
            // txtResponsable
            //
            txtResponsable.Location = new System.Drawing.Point(200, 162);
            txtResponsable.Size = new System.Drawing.Size(320, 23);
            txtResponsable.TabIndex = 9;
            txtResponsable.MaxLength = 100;
            //
            // lblObservacion
            //
            lblObservacion.AutoSize = true;
            lblObservacion.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblObservacion.Location = new System.Drawing.Point(20, 202);
            lblObservacion.Text = "Observaciones";
            //
            // txtObservacion
            //
            txtObservacion.Location = new System.Drawing.Point(200, 198);
            txtObservacion.Size = new System.Drawing.Size(320, 66);
            txtObservacion.TabIndex = 11;
            txtObservacion.Multiline = true;
            txtObservacion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            //
            // lblAlpacas
            //
            lblAlpacas.AutoSize = true;
            lblAlpacas.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblAlpacas.Location = new System.Drawing.Point(20, 282);
            lblAlpacas.Text = "Alpacas atendidas *";
            //
            // txtFiltro
            //
            txtFiltro.Location = new System.Drawing.Point(200, 278);
            txtFiltro.Size = new System.Drawing.Size(320, 23);
            txtFiltro.TextChanged += txtFiltro_TextChanged;
            //
            // lblFiltro
            //
            lblFiltro.AutoSize = true;
            lblFiltro.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblFiltro.Location = new System.Drawing.Point(20, 306);
            lblFiltro.Text = "(escribe para filtrar)";
            lblFiltro.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            //
            // clbAlpacas
            //
            clbAlpacas.CheckOnClick = true;
            clbAlpacas.IntegralHeight = false;
            clbAlpacas.Location = new System.Drawing.Point(200, 308);
            clbAlpacas.Size = new System.Drawing.Size(320, 170);
            clbAlpacas.ItemCheck += clbAlpacas_ItemCheck;
            //
            // lblCuenta
            //
            lblCuenta.AutoSize = true;
            lblCuenta.ForeColor = System.Drawing.Color.FromArgb(0, 89, 33);
            lblCuenta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblCuenta.Location = new System.Drawing.Point(200, 484);
            lblCuenta.Text = "Seleccionadas: 0";
            //
            // FormSanidadEditar
            //
            Name = "FormSanidadEditar";
            ClientSize = new System.Drawing.Size(580, 630);
            lblTituloEdicion.Text = "Nueva atención sanitaria";
            Text = "SIGCA - Nueva atención sanitaria";
            pnlCampos.ResumeLayout(false);
            pnlCampos.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.ComboBox cboTipo;
        private System.Windows.Forms.Label lblMotivo;
        private System.Windows.Forms.TextBox txtMotivo;
        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.TextBox txtProducto;
        private System.Windows.Forms.Label lblResponsable;
        private System.Windows.Forms.TextBox txtResponsable;
        private System.Windows.Forms.Label lblObservacion;
        private System.Windows.Forms.TextBox txtObservacion;
        private System.Windows.Forms.Label lblAlpacas;
        private System.Windows.Forms.TextBox txtFiltro;
        private System.Windows.Forms.Label lblFiltro;
        private System.Windows.Forms.CheckedListBox clbAlpacas;
        private System.Windows.Forms.Label lblCuenta;
    }
}
