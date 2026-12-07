using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NexusJuegoForms.Services;

namespace NexusJuegoForms.Forms;

public interface IPanelNexus
{
    string Titulo { get; }
    void Actualizar(JuegoService juego);
}

public sealed class VentanaMdiNexus : Form
{
    private readonly JuegoService juego;
    private readonly ToolStripStatusLabel estadoActivo = new("Selecciona un panel.");
    private readonly List<IPanelNexus> paneles = new();

    public VentanaMdiNexus(JuegoService juego)
    {
        this.juego = juego ?? throw new ArgumentNullException(nameof(juego));
        Text = "NEXUS | Centro de análisis MDI";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(820, 560);
        Size = new Size(1050, 700);
        AutoScaleMode = AutoScaleMode.Dpi;
        IsMdiContainer = true;
        BackColor = Color.FromArgb(12, 20, 36);

        MenuStrip menu = CrearMenu();
        MainMenuStrip = menu;
        Controls.Add(menu);

        StatusStrip estado = new();
        estado.Items.Add(estadoActivo);
        Controls.Add(estado);

        MdiChildActivate += (_, _) => ActualizarPanelActivo();
        AbrirEstado();
        AbrirMisiones();
    }

    private MenuStrip CrearMenu()
    {
        MenuStrip menu = new();
        ToolStripMenuItem panelesMenu = new("Paneles");
        panelesMenu.DropDownItems.Add("Estado del explorador", null, (_, _) => AbrirEstado());
        panelesMenu.DropDownItems.Add("Campaña de misiones", null, (_, _) => AbrirMisiones());

        ToolStripMenuItem ventanaMenu = new("Ventana");
        ventanaMenu.DropDownItems.Add("Actualizar panel activo", null, (_, _) => ActualizarPanelActivo());
        ventanaMenu.DropDownItems.Add("Actualizar todos los paneles", null, (_, _) => ActualizarTodos());
        ventanaMenu.DropDownItems.Add(new ToolStripSeparator());
        ventanaMenu.DropDownItems.Add("Cascada", null, (_, _) => LayoutMdi(MdiLayout.Cascade));
        ventanaMenu.DropDownItems.Add("Mosaico horizontal", null, (_, _) => LayoutMdi(MdiLayout.TileHorizontal));
        ventanaMenu.DropDownItems.Add("Cerrar panel activo", null, (_, _) => ActiveMdiChild?.Close());

        menu.Items.Add(panelesMenu);
        menu.Items.Add(ventanaMenu);
        return menu;
    }

    private void AbrirEstado() => AbrirPanel(new VentanaEstadoNexus(juego));

    private void AbrirMisiones() => AbrirPanel(new VentanaMisionesNexus(juego));

    private void AbrirPanel(Form ventana)
    {
        ventana.MdiParent = this;
        if (ventana is IPanelNexus panel)
        {
            paneles.Add(panel);
            panel.Actualizar(juego);
            ventana.FormClosed += (_, _) => paneles.Remove(panel);
        }

        ventana.Show();
        ActualizarPanelActivo();
    }

    private void ActualizarTodos()
    {
        foreach (IPanelNexus panel in paneles.ToArray())
            panel.Actualizar(juego);
        ActualizarPanelActivo();
    }

    private void ActualizarPanelActivo()
    {
        if (ActiveMdiChild is IPanelNexus panel)
        {
            estadoActivo.Text = $"Panel activo: {panel.Titulo}";
            panel.Actualizar(juego);
        }
        else
        {
            estadoActivo.Text = "Selecciona un panel.";
        }
    }
}

internal sealed class VentanaEstadoNexus : Form, IPanelNexus
{
    private readonly TextBox contenido = new();

    public string Titulo => "Estado del explorador";

    public VentanaEstadoNexus(JuegoService juego)
    {
        Text = Titulo;
        StartPosition = FormStartPosition.Manual;
        Location = new Point(24, 32);
        Size = new Size(470, 300);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(18, 32, 53);
        ForeColor = Color.White;

        contenido.Dock = DockStyle.Fill;
        contenido.Multiline = true;
        contenido.ReadOnly = true;
        contenido.BorderStyle = BorderStyle.None;
        contenido.BackColor = BackColor;
        contenido.ForeColor = ForeColor;
        contenido.Font = new Font("Segoe UI", 12);
        contenido.Padding = new Padding(16);
        Controls.Add(contenido);
        Actualizar(juego);
    }

    public void Actualizar(JuegoService juego)
    {
        var misionActual = juego.MisionActual;
        string mision = misionActual is null
            ? "Campaña completada"
            : $"{misionActual.Codigo} — {misionActual.Nombre}";

        contenido.Text = $"Cadete: {juego.Cadete.Nombre}\r\n" +
            $"Realidad: {juego.Cadete.RealidadActual}\r\n" +
            $"Sector: {juego.Partida.PosicionActual}\r\n" +
            $"Energía: {juego.Cadete.Energia}%\r\n" +
            $"Estabilidad: {juego.Cadete.Estabilidad}%\r\n" +
            $"Misión: {mision}";
    }
}

internal sealed class VentanaMisionesNexus : Form, IPanelNexus
{
    private readonly ListBox lista = new();

    public string Titulo => "Campaña de misiones";

    public VentanaMisionesNexus(JuegoService juego)
    {
        Text = Titulo;
        StartPosition = FormStartPosition.Manual;
        Location = new Point(520, 32);
        Size = new Size(460, 380);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(18, 32, 53);

        lista.Dock = DockStyle.Fill;
        lista.BackColor = Color.FromArgb(18, 32, 53);
        lista.ForeColor = Color.White;
        lista.Font = new Font("Segoe UI", 11);
        Controls.Add(lista);
        Actualizar(juego);
    }

    public void Actualizar(JuegoService juego)
    {
        lista.BeginUpdate();
        lista.Items.Clear();
        foreach (string linea in juego.Partida.Misiones
                     .Select(mision => $"{mision.Codigo} | {mision.Nombre} | {mision.Estado}")
                     .OrderBy(texto => texto, StringComparer.Ordinal))
        {
            lista.Items.Add(linea);
        }
        lista.EndUpdate();
    }
}
