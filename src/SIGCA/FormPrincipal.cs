namespace SIGCA;

// El diseño (menú lateral y panel de contenido) está en FormPrincipal.Designer.cs y se edita con el diseñador de Visual Studio.
// Cada módulo es un formulario propio que se muestra dentro del panel de contenido.
public partial class FormPrincipal : Form
{
    private static readonly Color Normal = Color.FromArgb(0, 89, 33);
    private static readonly Color Activo = Color.FromArgb(221, 238, 214);
    private static readonly Color TextoActivo = Color.FromArgb(0, 70, 25);

    public bool CerroSesion { get; private set; }

    public FormPrincipal()
    {
        InitializeComponent();
        lblUsuario.Text = $"{Sesion.Usuario} · {Sesion.Rol}";
        // Solo el Administrador ve el módulo Usuarios.
        btnUsuarios.Visible = Sesion.Rol == "Administrador";
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || DesignMode) return;
        AlertaService.SincronizarSilencioso();
        ActualizarContador();
        Seleccionar(btnInicio);
        Mostrar(new FormInicio());
    }

    // Muestra en el menú cuántas alertas pendientes hay: Alertas (3).
    private void ActualizarContador()
    {
        long n = AlertaService.ContarPendientes();
        btnAlertas.Text = n > 0 ? $"Alertas ({n})" : "Alertas";
    }

    private void timerAlertas_Tick(object? sender, EventArgs e)
    {
        AlertaService.SincronizarSilencioso();
        ActualizarContador();
    }

    private IEnumerable<Button> BotonesMenu() => new[] { btnInicio, btnAlertas, btnRegistroGeneral, btnEmpadres, btnServicios, btnEvaluacion,
        btnParicion, btnSanidad, btnEsquila, btnEconomia, btnVentasAlpacas, btnVentasFibra, btnReportes, btnUsuarios };

    private void Seleccionar(Button activo)
    {
        foreach (var b in BotonesMenu())
        {
            bool sel = b == activo;
            b.BackColor = sel ? Activo : Normal;
            b.ForeColor = sel ? TextoActivo : Color.White;
        }
    }

    private void Mostrar(Form hijo)
    {
        foreach (var f in pnlContenido.Controls.OfType<Form>().ToList()) { f.Close(); f.Dispose(); }
        hijo.TopLevel = false;
        hijo.FormBorderStyle = FormBorderStyle.None;
        hijo.Dock = DockStyle.Fill;
        pnlContenido.Controls.Add(hijo);
        hijo.Show();
    }

    private void AbrirModulo(object? sender, EventArgs e)
    {
        var boton = (Button)sender!;
        string m = boton.Tag!.ToString()!;
        if (m == "Cerrar")
        {
            if (MessageBox.Show("¿Deseas cerrar la sesión?", "SIGCA", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            CerroSesion = true;
            Close();
            return;
        }
        if (m == "Usuarios" && Sesion.Rol != "Administrador")
        { MessageBox.Show("Solo el Administrador puede acceder a Usuarios."); return; }
        Form? f = m switch
        {
            "Inicio" => new FormInicio(),
            "Alertas" => new FormAlertas(),
            "Registro General" => new FormRegistroGeneral(),
            "Empadres" => new FormEmpadres(),
            "Servicios" => new FormServicios(),
            "Evaluación" => new FormEvaluaciones(),
            "Parición" => new FormParicion(),
            "Sanidad" => new FormSanidad(),
            "Esquila" => new FormEsquila(),
            "Economía" => new FormEconomia(),
            "Ventas Alpacas" => new FormVentasAlpacas(),
            "Ventas Fibra" => new FormVentasFibra(),
            "Reportes" => new FormReportes(),
            "Usuarios" => new FormUsuarios(),
            _ => null
        };
        if (f == null) return;
        Seleccionar(boton);
        Mostrar(f);
        ActualizarContador();
    }
}
