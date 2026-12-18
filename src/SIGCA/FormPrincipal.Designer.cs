#nullable disable
namespace SIGCA
{
    partial class FormPrincipal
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
            pnlContenido = new System.Windows.Forms.Panel();
            pnlLateral = new System.Windows.Forms.Panel();
            btnUsuarios = new System.Windows.Forms.Button();
            btnReportes = new System.Windows.Forms.Button();
            btnVentasFibra = new System.Windows.Forms.Button();
            btnVentasAlpacas = new System.Windows.Forms.Button();
            btnEconomia = new System.Windows.Forms.Button();
            btnEsquila = new System.Windows.Forms.Button();
            btnSanidad = new System.Windows.Forms.Button();
            btnParicion = new System.Windows.Forms.Button();
            btnEvaluacion = new System.Windows.Forms.Button();
            btnServicios = new System.Windows.Forms.Button();
            btnEmpadres = new System.Windows.Forms.Button();
            btnRegistroGeneral = new System.Windows.Forms.Button();
            btnAlertas = new System.Windows.Forms.Button();
            btnInicio = new System.Windows.Forms.Button();
            lblSub = new System.Windows.Forms.Label();
            lblMarca = new System.Windows.Forms.Label();
            lblUsuario = new System.Windows.Forms.Label();
            btnCerrarSesion = new System.Windows.Forms.Button();
            timerAlertas = new System.Windows.Forms.Timer(components);
            pnlLateral.SuspendLayout();
            SuspendLayout();
            //
            // pnlContenido
            //
            pnlContenido.BackColor = System.Drawing.Color.FromArgb(250, 253, 248);
            pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlContenido.TabIndex = 1;
            //
            // pnlLateral
            //
            pnlLateral.AutoScroll = true;
            pnlLateral.BackColor = System.Drawing.Color.FromArgb(0, 89, 33);
            pnlLateral.Dock = System.Windows.Forms.DockStyle.Left;
            pnlLateral.Size = new System.Drawing.Size(200, 0);
            pnlLateral.TabIndex = 0;
            pnlLateral.Controls.Add(btnUsuarios);
            pnlLateral.Controls.Add(btnReportes);
            pnlLateral.Controls.Add(btnVentasFibra);
            pnlLateral.Controls.Add(btnVentasAlpacas);
            pnlLateral.Controls.Add(btnEconomia);
            pnlLateral.Controls.Add(btnEsquila);
            pnlLateral.Controls.Add(btnSanidad);
            pnlLateral.Controls.Add(btnParicion);
            pnlLateral.Controls.Add(btnEvaluacion);
            pnlLateral.Controls.Add(btnServicios);
            pnlLateral.Controls.Add(btnEmpadres);
            pnlLateral.Controls.Add(btnRegistroGeneral);
            pnlLateral.Controls.Add(btnAlertas);
            pnlLateral.Controls.Add(btnInicio);
            pnlLateral.Controls.Add(lblSub);
            pnlLateral.Controls.Add(lblMarca);
            pnlLateral.Controls.Add(lblUsuario);
            pnlLateral.Controls.Add(btnCerrarSesion);
            //
            // btnUsuarios
            //
            btnUsuarios.BackColor = System.Drawing.Color.FromArgb(0, 89, 33);
            btnUsuarios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnUsuarios.FlatAppearance.BorderSize = 0;
            btnUsuarios.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 45);
            btnUsuarios.ForeColor = System.Drawing.Color.White;
            btnUsuarios.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            btnUsuarios.Dock = System.Windows.Forms.DockStyle.Top;
            btnUsuarios.Size = new System.Drawing.Size(0, 36);
            btnUsuarios.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            btnUsuarios.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnUsuarios.Cursor = System.Windows.Forms.Cursors.Hand;
            btnUsuarios.Tag = "Usuarios";
            btnUsuarios.Text = "Usuarios";
            btnUsuarios.UseVisualStyleBackColor = false;
            btnUsuarios.Click += AbrirModulo;
            //
            // btnReportes
            //
            btnReportes.BackColor = System.Drawing.Color.FromArgb(0, 89, 33);
            btnReportes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnReportes.FlatAppearance.BorderSize = 0;
            btnReportes.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 45);
            btnReportes.ForeColor = System.Drawing.Color.White;
            btnReportes.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            btnReportes.Dock = System.Windows.Forms.DockStyle.Top;
            btnReportes.Size = new System.Drawing.Size(0, 36);
            btnReportes.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            btnReportes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnReportes.Cursor = System.Windows.Forms.Cursors.Hand;
            btnReportes.Tag = "Reportes";
            btnReportes.Text = "Reportes";
            btnReportes.UseVisualStyleBackColor = false;
            btnReportes.Click += AbrirModulo;
            //
            // btnVentasFibra
            //
            btnVentasFibra.BackColor = System.Drawing.Color.FromArgb(0, 89, 33);
            btnVentasFibra.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnVentasFibra.FlatAppearance.BorderSize = 0;
            btnVentasFibra.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 45);
            btnVentasFibra.ForeColor = System.Drawing.Color.White;
            btnVentasFibra.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            btnVentasFibra.Dock = System.Windows.Forms.DockStyle.Top;
            btnVentasFibra.Size = new System.Drawing.Size(0, 36);
            btnVentasFibra.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            btnVentasFibra.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnVentasFibra.Cursor = System.Windows.Forms.Cursors.Hand;
            btnVentasFibra.Tag = "Ventas Fibra";
            btnVentasFibra.Text = "Ventas Fibra";
            btnVentasFibra.UseVisualStyleBackColor = false;
            btnVentasFibra.Click += AbrirModulo;
            //
            // btnVentasAlpacas
            //
            btnVentasAlpacas.BackColor = System.Drawing.Color.FromArgb(0, 89, 33);
            btnVentasAlpacas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnVentasAlpacas.FlatAppearance.BorderSize = 0;
            btnVentasAlpacas.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 45);
            btnVentasAlpacas.ForeColor = System.Drawing.Color.White;
            btnVentasAlpacas.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            btnVentasAlpacas.Dock = System.Windows.Forms.DockStyle.Top;
            btnVentasAlpacas.Size = new System.Drawing.Size(0, 36);
            btnVentasAlpacas.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            btnVentasAlpacas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnVentasAlpacas.Cursor = System.Windows.Forms.Cursors.Hand;
            btnVentasAlpacas.Tag = "Ventas Alpacas";
            btnVentasAlpacas.Text = "Ventas Alpacas";
            btnVentasAlpacas.UseVisualStyleBackColor = false;
            btnVentasAlpacas.Click += AbrirModulo;
            //
            // btnEconomia
            //
            btnEconomia.BackColor = System.Drawing.Color.FromArgb(0, 89, 33);
            btnEconomia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEconomia.FlatAppearance.BorderSize = 0;
            btnEconomia.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 45);
            btnEconomia.ForeColor = System.Drawing.Color.White;
            btnEconomia.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            btnEconomia.Dock = System.Windows.Forms.DockStyle.Top;
            btnEconomia.Size = new System.Drawing.Size(0, 36);
            btnEconomia.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            btnEconomia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnEconomia.Cursor = System.Windows.Forms.Cursors.Hand;
            btnEconomia.Tag = "Economía";
            btnEconomia.Text = "Economía";
            btnEconomia.UseVisualStyleBackColor = false;
            btnEconomia.Click += AbrirModulo;
            //
            // btnEsquila
            //
            btnEsquila.BackColor = System.Drawing.Color.FromArgb(0, 89, 33);
            btnEsquila.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEsquila.FlatAppearance.BorderSize = 0;
            btnEsquila.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 45);
            btnEsquila.ForeColor = System.Drawing.Color.White;
            btnEsquila.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            btnEsquila.Dock = System.Windows.Forms.DockStyle.Top;
            btnEsquila.Size = new System.Drawing.Size(0, 36);
            btnEsquila.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            btnEsquila.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnEsquila.Cursor = System.Windows.Forms.Cursors.Hand;
            btnEsquila.Tag = "Esquila";
            btnEsquila.Text = "Esquila";
            btnEsquila.UseVisualStyleBackColor = false;
            btnEsquila.Click += AbrirModulo;
            //
            // btnSanidad
            //
            btnSanidad.BackColor = System.Drawing.Color.FromArgb(0, 89, 33);
            btnSanidad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSanidad.FlatAppearance.BorderSize = 0;
            btnSanidad.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 45);
            btnSanidad.ForeColor = System.Drawing.Color.White;
            btnSanidad.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            btnSanidad.Dock = System.Windows.Forms.DockStyle.Top;
            btnSanidad.Size = new System.Drawing.Size(0, 36);
            btnSanidad.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            btnSanidad.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnSanidad.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSanidad.Tag = "Sanidad";
            btnSanidad.Text = "Sanidad";
            btnSanidad.UseVisualStyleBackColor = false;
            btnSanidad.Click += AbrirModulo;
            //
            // btnParicion
            //
            btnParicion.BackColor = System.Drawing.Color.FromArgb(0, 89, 33);
            btnParicion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnParicion.FlatAppearance.BorderSize = 0;
            btnParicion.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 45);
            btnParicion.ForeColor = System.Drawing.Color.White;
            btnParicion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            btnParicion.Dock = System.Windows.Forms.DockStyle.Top;
            btnParicion.Size = new System.Drawing.Size(0, 36);
            btnParicion.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            btnParicion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnParicion.Cursor = System.Windows.Forms.Cursors.Hand;
            btnParicion.Tag = "Parición";
            btnParicion.Text = "Parición";
            btnParicion.UseVisualStyleBackColor = false;
            btnParicion.Click += AbrirModulo;
            //
            // btnEvaluacion
            //
            btnEvaluacion.BackColor = System.Drawing.Color.FromArgb(0, 89, 33);
            btnEvaluacion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEvaluacion.FlatAppearance.BorderSize = 0;
            btnEvaluacion.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 45);
            btnEvaluacion.ForeColor = System.Drawing.Color.White;
            btnEvaluacion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            btnEvaluacion.Dock = System.Windows.Forms.DockStyle.Top;
            btnEvaluacion.Size = new System.Drawing.Size(0, 36);
            btnEvaluacion.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            btnEvaluacion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnEvaluacion.Cursor = System.Windows.Forms.Cursors.Hand;
            btnEvaluacion.Tag = "Evaluación";
            btnEvaluacion.Text = "Evaluación";
            btnEvaluacion.UseVisualStyleBackColor = false;
            btnEvaluacion.Click += AbrirModulo;
            //
            // btnServicios
            //
            btnServicios.BackColor = System.Drawing.Color.FromArgb(0, 89, 33);
            btnServicios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnServicios.FlatAppearance.BorderSize = 0;
            btnServicios.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 45);
            btnServicios.ForeColor = System.Drawing.Color.White;
            btnServicios.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            btnServicios.Dock = System.Windows.Forms.DockStyle.Top;
            btnServicios.Size = new System.Drawing.Size(0, 36);
            btnServicios.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            btnServicios.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnServicios.Cursor = System.Windows.Forms.Cursors.Hand;
            btnServicios.Tag = "Servicios";
            btnServicios.Text = "Servicios";
            btnServicios.UseVisualStyleBackColor = false;
            btnServicios.Click += AbrirModulo;
            //
            // btnEmpadres
            //
            btnEmpadres.BackColor = System.Drawing.Color.FromArgb(0, 89, 33);
            btnEmpadres.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEmpadres.FlatAppearance.BorderSize = 0;
            btnEmpadres.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 45);
            btnEmpadres.ForeColor = System.Drawing.Color.White;
            btnEmpadres.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            btnEmpadres.Dock = System.Windows.Forms.DockStyle.Top;
            btnEmpadres.Size = new System.Drawing.Size(0, 36);
            btnEmpadres.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            btnEmpadres.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnEmpadres.Cursor = System.Windows.Forms.Cursors.Hand;
            btnEmpadres.Tag = "Empadres";
            btnEmpadres.Text = "Empadres";
            btnEmpadres.UseVisualStyleBackColor = false;
            btnEmpadres.Click += AbrirModulo;
            //
            // btnRegistroGeneral
            //
            btnRegistroGeneral.BackColor = System.Drawing.Color.FromArgb(0, 89, 33);
            btnRegistroGeneral.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRegistroGeneral.FlatAppearance.BorderSize = 0;
            btnRegistroGeneral.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 45);
            btnRegistroGeneral.ForeColor = System.Drawing.Color.White;
            btnRegistroGeneral.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            btnRegistroGeneral.Dock = System.Windows.Forms.DockStyle.Top;
            btnRegistroGeneral.Size = new System.Drawing.Size(0, 36);
            btnRegistroGeneral.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            btnRegistroGeneral.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnRegistroGeneral.Cursor = System.Windows.Forms.Cursors.Hand;
            btnRegistroGeneral.Tag = "Registro General";
            btnRegistroGeneral.Text = "Registro General";
            btnRegistroGeneral.UseVisualStyleBackColor = false;
            btnRegistroGeneral.Click += AbrirModulo;
            //
            // btnAlertas
            //
            btnAlertas.BackColor = System.Drawing.Color.FromArgb(0, 89, 33);
            btnAlertas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAlertas.FlatAppearance.BorderSize = 0;
            btnAlertas.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 45);
            btnAlertas.ForeColor = System.Drawing.Color.White;
            btnAlertas.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            btnAlertas.Dock = System.Windows.Forms.DockStyle.Top;
            btnAlertas.Size = new System.Drawing.Size(0, 36);
            btnAlertas.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            btnAlertas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnAlertas.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAlertas.Tag = "Alertas";
            btnAlertas.Text = "Alertas";
            btnAlertas.UseVisualStyleBackColor = false;
            btnAlertas.Click += AbrirModulo;
            //
            // btnInicio
            //
            btnInicio.BackColor = System.Drawing.Color.FromArgb(0, 89, 33);
            btnInicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnInicio.FlatAppearance.BorderSize = 0;
            btnInicio.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 45);
            btnInicio.ForeColor = System.Drawing.Color.White;
            btnInicio.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            btnInicio.Dock = System.Windows.Forms.DockStyle.Top;
            btnInicio.Size = new System.Drawing.Size(0, 36);
            btnInicio.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            btnInicio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnInicio.Cursor = System.Windows.Forms.Cursors.Hand;
            btnInicio.Tag = "Inicio";
            btnInicio.Text = "Inicio";
            btnInicio.UseVisualStyleBackColor = false;
            btnInicio.Click += AbrirModulo;
            //
            // lblSub
            //
            lblSub.Dock = System.Windows.Forms.DockStyle.Top;
            lblSub.ForeColor = System.Drawing.Color.White;
            lblSub.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            lblSub.Size = new System.Drawing.Size(0, 46);
            lblSub.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            lblSub.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            lblSub.Text = "Sistema de Gestión de Alpacas";
            //
            // lblMarca
            //
            lblMarca.Dock = System.Windows.Forms.DockStyle.Top;
            lblMarca.ForeColor = System.Drawing.Color.White;
            lblMarca.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblMarca.Size = new System.Drawing.Size(0, 62);
            lblMarca.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            lblMarca.Text = "SIGCA";
            //
            // lblUsuario
            //
            lblUsuario.Dock = System.Windows.Forms.DockStyle.Bottom;
            lblUsuario.ForeColor = System.Drawing.Color.FromArgb(200, 230, 200);
            lblUsuario.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            lblUsuario.Size = new System.Drawing.Size(0, 40);
            lblUsuario.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblUsuario.Text = "Usuario";
            //
            // btnCerrarSesion
            //
            btnCerrarSesion.BackColor = System.Drawing.Color.FromArgb(0, 89, 33);
            btnCerrarSesion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCerrarSesion.FlatAppearance.BorderSize = 0;
            btnCerrarSesion.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 120, 45);
            btnCerrarSesion.ForeColor = System.Drawing.Color.White;
            btnCerrarSesion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            btnCerrarSesion.Dock = System.Windows.Forms.DockStyle.Bottom;
            btnCerrarSesion.Size = new System.Drawing.Size(0, 40);
            btnCerrarSesion.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            btnCerrarSesion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnCerrarSesion.Cursor = System.Windows.Forms.Cursors.Hand;
            btnCerrarSesion.Tag = "Cerrar";
            btnCerrarSesion.Text = "Cerrar Sesión";
            btnCerrarSesion.UseVisualStyleBackColor = false;
            btnCerrarSesion.Click += AbrirModulo;
            //
            // timerAlertas
            //
            timerAlertas.Interval = 20000;
            timerAlertas.Enabled = true;
            timerAlertas.Tick += timerAlertas_Tick;
            //
            // FormPrincipal
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(250, 253, 248);
            Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            ClientSize = new System.Drawing.Size(1200, 760);
            MinimumSize = new System.Drawing.Size(1050, 680);
            Name = "FormPrincipal";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "SIGCA - Sistema de Gestión de Alpacas";
            Controls.Add(pnlContenido);
            Controls.Add(pnlLateral);
            pnlLateral.ResumeLayout(false);
            pnlLateral.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.Panel pnlLateral;
        private System.Windows.Forms.Button btnUsuarios;
        private System.Windows.Forms.Button btnReportes;
        private System.Windows.Forms.Button btnVentasFibra;
        private System.Windows.Forms.Button btnVentasAlpacas;
        private System.Windows.Forms.Button btnEconomia;
        private System.Windows.Forms.Button btnEsquila;
        private System.Windows.Forms.Button btnSanidad;
        private System.Windows.Forms.Button btnParicion;
        private System.Windows.Forms.Button btnEvaluacion;
        private System.Windows.Forms.Button btnServicios;
        private System.Windows.Forms.Button btnEmpadres;
        private System.Windows.Forms.Button btnRegistroGeneral;
        private System.Windows.Forms.Button btnAlertas;
        private System.Windows.Forms.Button btnInicio;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Button btnCerrarSesion;
        private System.Windows.Forms.Timer timerAlertas;
    }
}
