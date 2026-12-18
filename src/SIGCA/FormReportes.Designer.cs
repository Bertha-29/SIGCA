#nullable disable
namespace SIGCA
{
    partial class FormReportes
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
            grid = new System.Windows.Forms.DataGridView();
            pnlListaTitulo = new System.Windows.Forms.Panel();
            lblListaTitulo = new System.Windows.Forms.Label();
            pnlEspacio2 = new System.Windows.Forms.Panel();
            pnlFiltros = new System.Windows.Forms.Panel();
            lblFiltrosTitulo = new System.Windows.Forms.Label();
            lblReporte = new System.Windows.Forms.Label();
            cboReporte = new System.Windows.Forms.ComboBox();
            lblDesde = new System.Windows.Forms.Label();
            dtpDesde = new System.Windows.Forms.DateTimePicker();
            lblHasta = new System.Windows.Forms.Label();
            dtpHasta = new System.Windows.Forms.DateTimePicker();
            btnGenerar = new System.Windows.Forms.Button();
            pnlEspacio1 = new System.Windows.Forms.Panel();
            pnlBanner = new System.Windows.Forms.Panel();
            lblSubtitulo = new System.Windows.Forms.Label();
            lblTitulo = new System.Windows.Forms.Label();
            pnlBotones = new System.Windows.Forms.TableLayoutPanel();
            btnImprimir = new System.Windows.Forms.Button();
            btnCerrar = new System.Windows.Forms.Button();
            pnlEstado = new System.Windows.Forms.Panel();
            lblResumen = new System.Windows.Forms.Label();
            pnlListaTitulo.SuspendLayout();
            pnlFiltros.SuspendLayout();
            pnlBanner.SuspendLayout();
            pnlBotones.SuspendLayout();
            pnlEstado.SuspendLayout();
            SuspendLayout();
            //
            // grid
            //
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            grid.BackgroundColor = System.Drawing.Color.White;
            grid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            grid.GridColor = System.Drawing.Color.FromArgb(190, 215, 190);
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 28;
            grid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(204, 229, 187);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(204, 229, 187);
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            grid.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            grid.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(42, 122, 220);
            grid.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            grid.RowHeadersWidth = 22;
            grid.Dock = System.Windows.Forms.DockStyle.Fill;
            grid.TabIndex = 3;
            //
            // pnlListaTitulo
            //
            pnlListaTitulo.BackColor = System.Drawing.Color.FromArgb(0, 89, 33);
            pnlListaTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            pnlListaTitulo.Size = new System.Drawing.Size(0, 28);
            pnlListaTitulo.Controls.Add(lblListaTitulo);
            //
            // lblListaTitulo
            //
            lblListaTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            lblListaTitulo.ForeColor = System.Drawing.Color.White;
            lblListaTitulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblListaTitulo.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            lblListaTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblListaTitulo.Text = "Resultado del reporte";
            //
            // pnlEspacio2
            //
            pnlEspacio2.Dock = System.Windows.Forms.DockStyle.Top;
            pnlEspacio2.Size = new System.Drawing.Size(0, 8);
            //
            // pnlFiltros
            //
            pnlFiltros.BackColor = System.Drawing.Color.White;
            pnlFiltros.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            pnlFiltros.Size = new System.Drawing.Size(0, 100);
            pnlFiltros.TabIndex = 1;
            pnlFiltros.Controls.Add(lblFiltrosTitulo);
            pnlFiltros.Controls.Add(lblReporte);
            pnlFiltros.Controls.Add(cboReporte);
            pnlFiltros.Controls.Add(lblDesde);
            pnlFiltros.Controls.Add(dtpDesde);
            pnlFiltros.Controls.Add(lblHasta);
            pnlFiltros.Controls.Add(dtpHasta);
            pnlFiltros.Controls.Add(btnGenerar);
            //
            // lblFiltrosTitulo
            //
            lblFiltrosTitulo.BackColor = System.Drawing.Color.FromArgb(0, 89, 33);
            lblFiltrosTitulo.ForeColor = System.Drawing.Color.White;
            lblFiltrosTitulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblFiltrosTitulo.Location = new System.Drawing.Point(0, 0);
            lblFiltrosTitulo.Size = new System.Drawing.Size(190, 26);
            lblFiltrosTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblFiltrosTitulo.Text = "Generar Reporte";
            //
            // lblReporte
            //
            lblReporte.AutoSize = true;
            lblReporte.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblReporte.Location = new System.Drawing.Point(12, 34);
            lblReporte.Text = "Reporte:";
            //
            // cboReporte
            //
            cboReporte.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboReporte.Location = new System.Drawing.Point(12, 53);
            cboReporte.Size = new System.Drawing.Size(220, 23);
            //
            // lblDesde
            //
            lblDesde.AutoSize = true;
            lblDesde.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblDesde.Location = new System.Drawing.Point(246, 34);
            lblDesde.Text = "Fecha desde:";
            //
            // dtpDesde
            //
            dtpDesde.CustomFormat = "dd/MM/yyyy";
            dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpDesde.ShowCheckBox = true;
            dtpDesde.Checked = false;
            dtpDesde.Location = new System.Drawing.Point(246, 53);
            dtpDesde.Size = new System.Drawing.Size(125, 23);
            //
            // lblHasta
            //
            lblHasta.AutoSize = true;
            lblHasta.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblHasta.Location = new System.Drawing.Point(385, 34);
            lblHasta.Text = "Hasta:";
            //
            // dtpHasta
            //
            dtpHasta.CustomFormat = "dd/MM/yyyy";
            dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpHasta.ShowCheckBox = true;
            dtpHasta.Checked = false;
            dtpHasta.Location = new System.Drawing.Point(385, 53);
            dtpHasta.Size = new System.Drawing.Size(125, 23);
            //
            // btnGenerar
            //
            btnGenerar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGenerar.BackColor = System.Drawing.Color.FromArgb(229, 246, 218);
            btnGenerar.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            btnGenerar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(120, 180, 110);
            btnGenerar.FlatAppearance.BorderSize = 1;
            btnGenerar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            btnGenerar.UseVisualStyleBackColor = false;
            btnGenerar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnGenerar.Location = new System.Drawing.Point(526, 51);
            btnGenerar.Size = new System.Drawing.Size(100, 27);
            btnGenerar.Text = "Generar";
            btnGenerar.TabIndex = 5;
            btnGenerar.Click += btnGenerar_Click;
            //
            // pnlEspacio1
            //
            pnlEspacio1.Dock = System.Windows.Forms.DockStyle.Top;
            pnlEspacio1.Size = new System.Drawing.Size(0, 8);
            //
            // pnlBanner
            //
            pnlBanner.BackColor = System.Drawing.Color.FromArgb(214, 238, 198);
            pnlBanner.Dock = System.Windows.Forms.DockStyle.Top;
            pnlBanner.Size = new System.Drawing.Size(0, 66);
            pnlBanner.Controls.Add(lblSubtitulo);
            pnlBanner.Controls.Add(lblTitulo);
            //
            // lblSubtitulo
            //
            lblSubtitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            lblSubtitulo.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            lblSubtitulo.Text = "Inventario, reproducción, pariciones, sanidad, esquila y economía";
            //
            // lblTitulo
            //
            lblTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            lblTitulo.ForeColor = System.Drawing.Color.FromArgb(0, 89, 33);
            lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblTitulo.Size = new System.Drawing.Size(0, 40);
            lblTitulo.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            lblTitulo.Text = "Reportes";
            //
            // pnlBotones
            //
            pnlBotones.ColumnCount = 2;
            pnlBotones.RowCount = 1;
            pnlBotones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            pnlBotones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            pnlBotones.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            pnlBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlBotones.Size = new System.Drawing.Size(0, 56);
            pnlBotones.Padding = new System.Windows.Forms.Padding(0, 8, 0, 8);
            pnlBotones.TabIndex = 4;
            pnlBotones.Controls.Add(btnImprimir);
            pnlBotones.Controls.Add(btnCerrar);
            //
            // btnImprimir
            //
            btnImprimir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnImprimir.BackColor = System.Drawing.Color.FromArgb(229, 246, 218);
            btnImprimir.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            btnImprimir.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(120, 180, 110);
            btnImprimir.FlatAppearance.BorderSize = 1;
            btnImprimir.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            btnImprimir.UseVisualStyleBackColor = false;
            btnImprimir.Cursor = System.Windows.Forms.Cursors.Hand;
            btnImprimir.Dock = System.Windows.Forms.DockStyle.Fill;
            btnImprimir.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            btnImprimir.Text = "Imprimir";
            btnImprimir.TabIndex = 0;
            btnImprimir.Click += btnImprimir_Click;
            //
            // btnCerrar
            //
            btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCerrar.BackColor = System.Drawing.Color.FromArgb(229, 246, 218);
            btnCerrar.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            btnCerrar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(120, 180, 110);
            btnCerrar.FlatAppearance.BorderSize = 1;
            btnCerrar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnCerrar.Dock = System.Windows.Forms.DockStyle.Fill;
            btnCerrar.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            btnCerrar.Text = "Cerrar";
            btnCerrar.TabIndex = 1;
            btnCerrar.Click += btnCerrar_Click;
            //
            // pnlEstado
            //
            pnlEstado.BackColor = System.Drawing.Color.FromArgb(222, 243, 206);
            pnlEstado.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlEstado.Size = new System.Drawing.Size(0, 28);
            pnlEstado.Controls.Add(lblResumen);
            //
            // lblResumen
            //
            lblResumen.Dock = System.Windows.Forms.DockStyle.Fill;
            lblResumen.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblResumen.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            lblResumen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblResumen.Text = "Elige un reporte y pulsa Generar.";
            //
            // FormReportes
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(250, 253, 248);
            Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            ClientSize = new System.Drawing.Size(1000, 640);
            Name = "FormReportes";
            Padding = new System.Windows.Forms.Padding(12, 12, 12, 12);
            Text = "SIGCA - Reportes";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Controls.Add(grid);
            Controls.Add(pnlListaTitulo);
            Controls.Add(pnlEspacio2);
            Controls.Add(pnlFiltros);
            Controls.Add(pnlEspacio1);
            Controls.Add(pnlBanner);
            Controls.Add(pnlBotones);
            Controls.Add(pnlEstado);
            pnlListaTitulo.ResumeLayout(false);
            pnlListaTitulo.PerformLayout();
            pnlFiltros.ResumeLayout(false);
            pnlFiltros.PerformLayout();
            pnlBanner.ResumeLayout(false);
            pnlBanner.PerformLayout();
            pnlBotones.ResumeLayout(false);
            pnlBotones.PerformLayout();
            pnlEstado.ResumeLayout(false);
            pnlEstado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Panel pnlListaTitulo;
        private System.Windows.Forms.Label lblListaTitulo;
        private System.Windows.Forms.Panel pnlEspacio2;
        private System.Windows.Forms.Panel pnlFiltros;
        private System.Windows.Forms.Label lblFiltrosTitulo;
        private System.Windows.Forms.Label lblReporte;
        private System.Windows.Forms.ComboBox cboReporte;
        private System.Windows.Forms.Label lblDesde;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private System.Windows.Forms.Label lblHasta;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private System.Windows.Forms.Button btnGenerar;
        private System.Windows.Forms.Panel pnlEspacio1;
        private System.Windows.Forms.Panel pnlBanner;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TableLayoutPanel pnlBotones;
        private System.Windows.Forms.Button btnImprimir;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Panel pnlEstado;
        private System.Windows.Forms.Label lblResumen;
    }
}
