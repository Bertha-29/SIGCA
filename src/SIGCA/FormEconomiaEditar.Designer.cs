#nullable disable
namespace SIGCA
{
    partial class FormEconomiaEditar
    {
        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblFecha = new System.Windows.Forms.Label();
            dtpFecha = new System.Windows.Forms.DateTimePicker();
            lblTipo = new System.Windows.Forms.Label();
            cboTipo = new System.Windows.Forms.ComboBox();
            lblCategoria = new System.Windows.Forms.Label();
            cboCategoria = new System.Windows.Forms.ComboBox();
            lblMonto = new System.Windows.Forms.Label();
            txtMonto = new System.Windows.Forms.TextBox();
            lblDescripcion = new System.Windows.Forms.Label();
            txtDescripcion = new System.Windows.Forms.TextBox();
            pnlVentaAlpaca = new System.Windows.Forms.Panel();
            lblVentaAlpaca = new System.Windows.Forms.Label();
            cboVentaAlpaca = new System.Windows.Forms.ComboBox();
            lblModalidad = new System.Windows.Forms.Label();
            cboModalidad = new System.Windows.Forms.ComboBox();
            lblPesoVenta = new System.Windows.Forms.Label();
            txtPesoVenta = new System.Windows.Forms.TextBox();
            pnlVentaFibra = new System.Windows.Forms.Panel();
            lblKg = new System.Windows.Forms.Label();
            txtKg = new System.Windows.Forms.TextBox();
            lblLibras = new System.Windows.Forms.Label();
            txtLibras = new System.Windows.Forms.TextBox();
            pnlCampos.SuspendLayout();
            pnlVentaAlpaca.SuspendLayout();
            pnlVentaFibra.SuspendLayout();
            SuspendLayout();
            //
            // pnlCampos
            //
            pnlCampos.Controls.Add(lblFecha);
            pnlCampos.Controls.Add(dtpFecha);
            pnlCampos.Controls.Add(lblTipo);
            pnlCampos.Controls.Add(cboTipo);
            pnlCampos.Controls.Add(lblCategoria);
            pnlCampos.Controls.Add(cboCategoria);
            pnlCampos.Controls.Add(lblMonto);
            pnlCampos.Controls.Add(txtMonto);
            pnlCampos.Controls.Add(lblDescripcion);
            pnlCampos.Controls.Add(txtDescripcion);
            pnlCampos.Controls.Add(pnlVentaAlpaca);
            pnlCampos.Controls.Add(pnlVentaFibra);
            //
            // lblFecha
            //
            lblFecha.AutoSize = true;
            lblFecha.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblFecha.Location = new System.Drawing.Point(20, 22);
            lblFecha.Text = "Fecha del movimiento *";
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
            lblTipo.Text = "Tipo *";
            //
            // cboTipo
            //
            cboTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboTipo.Items.AddRange(new object[] {"", "Ingreso", "Egreso"});
            cboTipo.Location = new System.Drawing.Point(200, 54);
            cboTipo.Size = new System.Drawing.Size(160, 23);
            cboTipo.TabIndex = 3;
            //
            // lblCategoria
            //
            lblCategoria.AutoSize = true;
            lblCategoria.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblCategoria.Location = new System.Drawing.Point(20, 94);
            lblCategoria.Text = "Categoría *";
            //
            // cboCategoria
            //
            cboCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboCategoria.Items.AddRange(new object[] {"", "Medicamento", "Compra de alpaca", "Venta de alpaca", "Venta de fibra", "Otros"});
            cboCategoria.Location = new System.Drawing.Point(200, 90);
            cboCategoria.Size = new System.Drawing.Size(200, 23);
            cboCategoria.TabIndex = 5;
            cboCategoria.SelectedIndexChanged += cboCategoria_SelectedIndexChanged;
            //
            // lblMonto
            //
            lblMonto.AutoSize = true;
            lblMonto.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblMonto.Location = new System.Drawing.Point(20, 130);
            lblMonto.Text = "Monto (S/) *";
            //
            // txtMonto
            //
            txtMonto.Location = new System.Drawing.Point(200, 126);
            txtMonto.Size = new System.Drawing.Size(120, 23);
            txtMonto.TabIndex = 7;
            //
            // lblDescripcion
            //
            lblDescripcion.AutoSize = true;
            lblDescripcion.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblDescripcion.Location = new System.Drawing.Point(20, 166);
            lblDescripcion.Text = "Descripción";
            //
            // txtDescripcion
            //
            txtDescripcion.Location = new System.Drawing.Point(200, 162);
            txtDescripcion.Size = new System.Drawing.Size(320, 66);
            txtDescripcion.TabIndex = 9;
            txtDescripcion.Multiline = true;
            txtDescripcion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            //
            // pnlVentaAlpaca
            //
            pnlVentaAlpaca.Location = new System.Drawing.Point(20, 242);
            pnlVentaAlpaca.Size = new System.Drawing.Size(520, 120);
            pnlVentaAlpaca.Visible = false;
            pnlVentaAlpaca.Controls.Add(lblVentaAlpaca);
            pnlVentaAlpaca.Controls.Add(cboVentaAlpaca);
            pnlVentaAlpaca.Controls.Add(lblModalidad);
            pnlVentaAlpaca.Controls.Add(cboModalidad);
            pnlVentaAlpaca.Controls.Add(lblPesoVenta);
            pnlVentaAlpaca.Controls.Add(txtPesoVenta);
            //
            // lblVentaAlpaca
            //
            lblVentaAlpaca.AutoSize = true;
            lblVentaAlpaca.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblVentaAlpaca.Location = new System.Drawing.Point(0, 4);
            lblVentaAlpaca.Text = "Alpaca vendida *";
            //
            // cboVentaAlpaca
            //
            cboVentaAlpaca.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            cboVentaAlpaca.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            cboVentaAlpaca.Location = new System.Drawing.Point(180, 0);
            cboVentaAlpaca.Size = new System.Drawing.Size(320, 23);
            //
            // lblModalidad
            //
            lblModalidad.AutoSize = true;
            lblModalidad.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblModalidad.Location = new System.Drawing.Point(0, 40);
            lblModalidad.Text = "Modalidad *";
            //
            // cboModalidad
            //
            cboModalidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboModalidad.Items.AddRange(new object[] {"", "Parado", "Para carne"});
            cboModalidad.Location = new System.Drawing.Point(180, 36);
            cboModalidad.Size = new System.Drawing.Size(160, 23);
            //
            // lblPesoVenta
            //
            lblPesoVenta.AutoSize = true;
            lblPesoVenta.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblPesoVenta.Location = new System.Drawing.Point(0, 76);
            lblPesoVenta.Text = "Peso del animal (kg)";
            //
            // txtPesoVenta
            //
            txtPesoVenta.Location = new System.Drawing.Point(180, 72);
            txtPesoVenta.Size = new System.Drawing.Size(100, 23);
            //
            // pnlVentaFibra
            //
            pnlVentaFibra.Location = new System.Drawing.Point(20, 242);
            pnlVentaFibra.Size = new System.Drawing.Size(520, 80);
            pnlVentaFibra.Visible = false;
            pnlVentaFibra.Controls.Add(lblKg);
            pnlVentaFibra.Controls.Add(txtKg);
            pnlVentaFibra.Controls.Add(lblLibras);
            pnlVentaFibra.Controls.Add(txtLibras);
            //
            // lblKg
            //
            lblKg.AutoSize = true;
            lblKg.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblKg.Location = new System.Drawing.Point(0, 4);
            lblKg.Text = "Cantidad vendida (kg) *";
            //
            // txtKg
            //
            txtKg.Location = new System.Drawing.Point(180, 0);
            txtKg.Size = new System.Drawing.Size(100, 23);
            txtKg.TextChanged += txtKg_TextChanged;
            //
            // lblLibras
            //
            lblLibras.AutoSize = true;
            lblLibras.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblLibras.Location = new System.Drawing.Point(0, 40);
            lblLibras.Text = "Cantidad en libras";
            //
            // txtLibras
            //
            txtLibras.Location = new System.Drawing.Point(180, 36);
            txtLibras.Size = new System.Drawing.Size(100, 23);
            txtLibras.ReadOnly = true;
            //
            // FormEconomiaEditar
            //
            Name = "FormEconomiaEditar";
            ClientSize = new System.Drawing.Size(580, 488);
            lblTituloEdicion.Text = "Nuevo movimiento económico";
            Text = "SIGCA - Nuevo movimiento económico";
            pnlCampos.ResumeLayout(false);
            pnlCampos.PerformLayout();
            pnlVentaAlpaca.ResumeLayout(false);
            pnlVentaAlpaca.PerformLayout();
            pnlVentaFibra.ResumeLayout(false);
            pnlVentaFibra.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.ComboBox cboTipo;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.ComboBox cboCategoria;
        private System.Windows.Forms.Label lblMonto;
        private System.Windows.Forms.TextBox txtMonto;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Panel pnlVentaAlpaca;
        private System.Windows.Forms.Label lblVentaAlpaca;
        private System.Windows.Forms.ComboBox cboVentaAlpaca;
        private System.Windows.Forms.Label lblModalidad;
        private System.Windows.Forms.ComboBox cboModalidad;
        private System.Windows.Forms.Label lblPesoVenta;
        private System.Windows.Forms.TextBox txtPesoVenta;
        private System.Windows.Forms.Panel pnlVentaFibra;
        private System.Windows.Forms.Label lblKg;
        private System.Windows.Forms.TextBox txtKg;
        private System.Windows.Forms.Label lblLibras;
        private System.Windows.Forms.TextBox txtLibras;
    }
}
