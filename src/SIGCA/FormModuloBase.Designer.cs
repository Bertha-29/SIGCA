#nullable disable
namespace SIGCA
{
    partial class FormModuloBase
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
            components = new System.ComponentModel.Container();
            timerReloj = new System.Windows.Forms.Timer(components);
            grid = new System.Windows.Forms.DataGridView();
            pnlListaTitulo = new System.Windows.Forms.Panel();
            lblListaTitulo = new System.Windows.Forms.Label();
            pnlEspacio2 = new System.Windows.Forms.Panel();
            pnlBusqueda = new System.Windows.Forms.Panel();
            lblBusquedaTitulo = new System.Windows.Forms.Label();
            pnlEspacio1 = new System.Windows.Forms.Panel();
            pnlBanner = new System.Windows.Forms.Panel();
            lblSubtitulo = new System.Windows.Forms.Label();
            lblTitulo = new System.Windows.Forms.Label();
            pnlBotones = new System.Windows.Forms.TableLayoutPanel();
            btnNuevo = new System.Windows.Forms.Button();
            btnEditar = new System.Windows.Forms.Button();
            btnEliminar = new System.Windows.Forms.Button();
            btnImprimir = new System.Windows.Forms.Button();
            btnReportes = new System.Windows.Forms.Button();
            pnlEstado = new System.Windows.Forms.Panel();
            lblTotal = new System.Windows.Forms.Label();
            lblFecha = new System.Windows.Forms.Label();
            lblHora = new System.Windows.Forms.Label();
            pnlListaTitulo.SuspendLayout();
            pnlBusqueda.SuspendLayout();
            pnlBanner.SuspendLayout();
            pnlBotones.SuspendLayout();
            pnlEstado.SuspendLayout();
            SuspendLayout();
            //
            // timerReloj
            //
            timerReloj.Interval = 1000;
            timerReloj.Tick += timerReloj_Tick;
            //
            // grid
            //
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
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
            grid.CellDoubleClick += grid_CellDoubleClick;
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
            lblListaTitulo.Text = "Lista";
            //
            // pnlEspacio2
            //
            pnlEspacio2.Dock = System.Windows.Forms.DockStyle.Top;
            pnlEspacio2.Size = new System.Drawing.Size(0, 8);
            //
            // pnlBusqueda
            //
            pnlBusqueda.BackColor = System.Drawing.Color.White;
            pnlBusqueda.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlBusqueda.Dock = System.Windows.Forms.DockStyle.Top;
            pnlBusqueda.Size = new System.Drawing.Size(0, 120);
            pnlBusqueda.TabIndex = 1;
            pnlBusqueda.Controls.Add(lblBusquedaTitulo);
            //
            // lblBusquedaTitulo
            //
            lblBusquedaTitulo.BackColor = System.Drawing.Color.FromArgb(0, 89, 33);
            lblBusquedaTitulo.ForeColor = System.Drawing.Color.White;
            lblBusquedaTitulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblBusquedaTitulo.Location = new System.Drawing.Point(0, 0);
            lblBusquedaTitulo.Size = new System.Drawing.Size(190, 26);
            lblBusquedaTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblBusquedaTitulo.Text = "Buscar";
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
            lblSubtitulo.Text = "Subtítulo";
            //
            // lblTitulo
            //
            lblTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            lblTitulo.ForeColor = System.Drawing.Color.FromArgb(0, 89, 33);
            lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblTitulo.Size = new System.Drawing.Size(0, 40);
            lblTitulo.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            lblTitulo.Text = "Título";
            //
            // pnlBotones
            //
            pnlBotones.ColumnCount = 5;
            pnlBotones.RowCount = 1;
            pnlBotones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            pnlBotones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            pnlBotones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            pnlBotones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            pnlBotones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            pnlBotones.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            pnlBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlBotones.Size = new System.Drawing.Size(0, 56);
            pnlBotones.Padding = new System.Windows.Forms.Padding(0, 8, 0, 8);
            pnlBotones.TabIndex = 4;
            pnlBotones.Controls.Add(btnNuevo);
            pnlBotones.Controls.Add(btnEditar);
            pnlBotones.Controls.Add(btnEliminar);
            pnlBotones.Controls.Add(btnImprimir);
            pnlBotones.Controls.Add(btnReportes);
            //
            // btnNuevo
            //
            btnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNuevo.BackColor = System.Drawing.Color.FromArgb(229, 246, 218);
            btnNuevo.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            btnNuevo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(120, 180, 110);
            btnNuevo.FlatAppearance.BorderSize = 1;
            btnNuevo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Cursor = System.Windows.Forms.Cursors.Hand;
            btnNuevo.Dock = System.Windows.Forms.DockStyle.Fill;
            btnNuevo.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            btnNuevo.Text = "Nuevo Registro";
            btnNuevo.TabIndex = 0;
            btnNuevo.Click += btnNuevo_Click;
            //
            // btnEditar
            //
            btnEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEditar.BackColor = System.Drawing.Color.FromArgb(229, 246, 218);
            btnEditar.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            btnEditar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(120, 180, 110);
            btnEditar.FlatAppearance.BorderSize = 1;
            btnEditar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnEditar.Dock = System.Windows.Forms.DockStyle.Fill;
            btnEditar.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            btnEditar.Text = "Editar";
            btnEditar.TabIndex = 1;
            btnEditar.Click += btnEditar_Click;
            //
            // btnEliminar
            //
            btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEliminar.BackColor = System.Drawing.Color.FromArgb(229, 246, 218);
            btnEliminar.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            btnEliminar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(120, 180, 110);
            btnEliminar.FlatAppearance.BorderSize = 1;
            btnEliminar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnEliminar.Dock = System.Windows.Forms.DockStyle.Fill;
            btnEliminar.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            btnEliminar.Text = "Eliminar";
            btnEliminar.TabIndex = 2;
            btnEliminar.Click += btnEliminar_Click;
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
            btnImprimir.TabIndex = 3;
            btnImprimir.Click += btnImprimir_Click;
            //
            // btnReportes
            //
            btnReportes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnReportes.BackColor = System.Drawing.Color.FromArgb(229, 246, 218);
            btnReportes.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            btnReportes.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(120, 180, 110);
            btnReportes.FlatAppearance.BorderSize = 1;
            btnReportes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            btnReportes.UseVisualStyleBackColor = false;
            btnReportes.Cursor = System.Windows.Forms.Cursors.Hand;
            btnReportes.Dock = System.Windows.Forms.DockStyle.Fill;
            btnReportes.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            btnReportes.Text = "Reportes";
            btnReportes.TabIndex = 4;
            btnReportes.Click += btnReportes_Click;
            //
            // pnlEstado
            //
            pnlEstado.BackColor = System.Drawing.Color.FromArgb(222, 243, 206);
            pnlEstado.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlEstado.Size = new System.Drawing.Size(0, 28);
            pnlEstado.Controls.Add(lblTotal);
            pnlEstado.Controls.Add(lblFecha);
            pnlEstado.Controls.Add(lblHora);
            //
            // lblTotal
            //
            lblTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            lblTotal.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblTotal.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblTotal.Text = "Total de registros: 0";
            //
            // lblFecha
            //
            lblFecha.Dock = System.Windows.Forms.DockStyle.Right;
            lblFecha.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblFecha.Size = new System.Drawing.Size(150, 28);
            lblFecha.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblFecha.Text = "Fecha:";
            //
            // lblHora
            //
            lblHora.Dock = System.Windows.Forms.DockStyle.Right;
            lblHora.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            lblHora.Size = new System.Drawing.Size(130, 28);
            lblHora.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblHora.Text = "Hora:";
            //
            // FormModuloBase
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(250, 253, 248);
            Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            ClientSize = new System.Drawing.Size(1000, 640);
            Name = "FormModuloBase";
            Padding = new System.Windows.Forms.Padding(12, 12, 12, 12);
            Text = "SIGCA";
            Controls.Add(grid);
            Controls.Add(pnlListaTitulo);
            Controls.Add(pnlEspacio2);
            Controls.Add(pnlBusqueda);
            Controls.Add(pnlEspacio1);
            Controls.Add(pnlBanner);
            Controls.Add(pnlBotones);
            Controls.Add(pnlEstado);
            pnlListaTitulo.ResumeLayout(false);
            pnlListaTitulo.PerformLayout();
            pnlBusqueda.ResumeLayout(false);
            pnlBusqueda.PerformLayout();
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

        protected System.Windows.Forms.Timer timerReloj;
        protected System.Windows.Forms.DataGridView grid;
        protected System.Windows.Forms.Panel pnlListaTitulo;
        protected System.Windows.Forms.Label lblListaTitulo;
        protected System.Windows.Forms.Panel pnlEspacio2;
        protected System.Windows.Forms.Panel pnlBusqueda;
        protected System.Windows.Forms.Label lblBusquedaTitulo;
        protected System.Windows.Forms.Panel pnlEspacio1;
        protected System.Windows.Forms.Panel pnlBanner;
        protected System.Windows.Forms.Label lblSubtitulo;
        protected System.Windows.Forms.Label lblTitulo;
        protected System.Windows.Forms.TableLayoutPanel pnlBotones;
        protected System.Windows.Forms.Button btnNuevo;
        protected System.Windows.Forms.Button btnEditar;
        protected System.Windows.Forms.Button btnEliminar;
        protected System.Windows.Forms.Button btnImprimir;
        protected System.Windows.Forms.Button btnReportes;
        protected System.Windows.Forms.Panel pnlEstado;
        protected System.Windows.Forms.Label lblTotal;
        protected System.Windows.Forms.Label lblFecha;
        protected System.Windows.Forms.Label lblHora;
    }
}
