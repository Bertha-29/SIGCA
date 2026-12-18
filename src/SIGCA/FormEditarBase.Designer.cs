#nullable disable
namespace SIGCA
{
    partial class FormEditarBase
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
            pnlCampos = new System.Windows.Forms.Panel();
            pnlTitulo = new System.Windows.Forms.Panel();
            lblTituloEdicion = new System.Windows.Forms.Label();
            pnlBotones = new System.Windows.Forms.FlowLayoutPanel();
            btnGuardar = new System.Windows.Forms.Button();
            btnCancelar = new System.Windows.Forms.Button();
            pnlTitulo.SuspendLayout();
            pnlBotones.SuspendLayout();
            SuspendLayout();
            //
            // pnlCampos
            //
            pnlCampos.AutoScroll = true;
            pnlCampos.BackColor = System.Drawing.Color.FromArgb(250, 253, 248);
            pnlCampos.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlCampos.TabIndex = 0;
            //
            // pnlTitulo
            //
            pnlTitulo.BackColor = System.Drawing.Color.FromArgb(214, 238, 198);
            pnlTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            pnlTitulo.Size = new System.Drawing.Size(0, 50);
            pnlTitulo.Controls.Add(lblTituloEdicion);
            //
            // lblTituloEdicion
            //
            lblTituloEdicion.Dock = System.Windows.Forms.DockStyle.Fill;
            lblTituloEdicion.ForeColor = System.Drawing.Color.FromArgb(0, 89, 33);
            lblTituloEdicion.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblTituloEdicion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblTituloEdicion.Text = "Registro";
            //
            // pnlBotones
            //
            pnlBotones.BackColor = System.Drawing.Color.FromArgb(222, 243, 206);
            pnlBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlBotones.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            pnlBotones.Padding = new System.Windows.Forms.Padding(10, 9, 10, 9);
            pnlBotones.Size = new System.Drawing.Size(0, 56);
            pnlBotones.TabIndex = 1;
            pnlBotones.Controls.Add(btnGuardar);
            pnlBotones.Controls.Add(btnCancelar);
            //
            // btnGuardar
            //
            btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGuardar.BackColor = System.Drawing.Color.FromArgb(229, 246, 218);
            btnGuardar.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            btnGuardar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(120, 180, 110);
            btnGuardar.FlatAppearance.BorderSize = 1;
            btnGuardar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnGuardar.Size = new System.Drawing.Size(120, 34);
            btnGuardar.Text = "Guardar";
            btnGuardar.TabIndex = 0;
            btnGuardar.Click += btnGuardar_Click;
            //
            // btnCancelar
            //
            btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCancelar.BackColor = System.Drawing.Color.FromArgb(229, 246, 218);
            btnCancelar.ForeColor = System.Drawing.Color.FromArgb(0, 70, 25);
            btnCancelar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(120, 180, 110);
            btnCancelar.FlatAppearance.BorderSize = 1;
            btnCancelar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnCancelar.Size = new System.Drawing.Size(120, 34);
            btnCancelar.Text = "Cancelar";
            btnCancelar.TabIndex = 1;
            btnCancelar.Click += btnCancelar_Click;
            //
            // FormEditarBase
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(250, 253, 248);
            Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            AcceptButton = btnGuardar;
            CancelButton = btnCancelar;
            ClientSize = new System.Drawing.Size(560, 480);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormEditarBase";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "SIGCA";
            Controls.Add(pnlCampos);
            Controls.Add(pnlTitulo);
            Controls.Add(pnlBotones);
            pnlTitulo.ResumeLayout(false);
            pnlTitulo.PerformLayout();
            pnlBotones.ResumeLayout(false);
            pnlBotones.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        protected System.Windows.Forms.Panel pnlCampos;
        protected System.Windows.Forms.Panel pnlTitulo;
        protected System.Windows.Forms.Label lblTituloEdicion;
        protected System.Windows.Forms.FlowLayoutPanel pnlBotones;
        protected System.Windows.Forms.Button btnGuardar;
        protected System.Windows.Forms.Button btnCancelar;
    }
}
