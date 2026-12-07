using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NexusJuegoForms.Audio;
using NexusJuegoForms.Controls;
using NexusJuegoForms.Data;
using NexusJuegoForms.Models;
using NexusJuegoForms.Services;

namespace NexusJuegoForms.Forms;

public class FormularioPrincipal : Form
{
    private static readonly Color Fondo = Color.FromArgb(12, 20, 36);
    private static readonly Color FondoPanel = Color.FromArgb(24, 39, 62);
    private static readonly Color PanelClaro = Color.FromArgb(34, 55, 82);
    private static readonly Color Cian = Color.FromArgb(77, 211, 219);
    private static readonly Color Texto = Color.FromArgb(236, 244, 252);
    private static readonly Color TextoSuave = Color.FromArgb(166, 187, 207);
    private static readonly Color Verde = Color.FromArgb(72, 190, 145);

    private readonly Panel panelMenu = new();
    private readonly Panel panelJuego = new();
    private FondoMenuControl? fondoMenu;
    private readonly Label lblIris = new();

    private readonly TextBox txtNombre = new();
    private readonly ComboBox cmbRealidad = new();
    private readonly ComboBox cmbRanura = new();
    private readonly Label lblInfoRanura = new();

    private readonly TabControl pestanas = new();
    private readonly Label lblCadete = new();
    private readonly Label lblRecursos = new();
    private readonly Label lblZonaSeleccionada = new();
    private readonly Label lblEstadoExplorador = new();
    private readonly Label lblResumenMision = new();
    private readonly Label lblInventarioAyuda = new();
    private readonly MapaExploracionControl mapaExploracion = new();

    private readonly TextBox txtDetalleMision = new();
    private readonly NumericUpDown numFrecuencia = new();
    private readonly ListBox listaInventario = new();

    private Button btnEscanear = new();
    private Button btnRecargar = new();
    private Button btnPurgar = new();
    private Button btnCambiarRealidad = new();
    private Button btnSiguienteMision = new();
    private Button btnUsarCelda = new();
    private BotonNeon btnMenuIniciar = new();
    private BotonNeon btnMenuAventura = new();
    private BotonNeon btnMenuContinuar = new();
    private BotonNeon btnMenuRealidad = new();
    private BotonNeon btnMenuAjustes = new();
    private BotonNeon btnMenuAudio = new();
    private BotonNeon btnMenuAcerca = new();
    private BotonNeon btnMenuEliminar = new();
    private BotonNeon btnMenuSalir = new();

    private JuegoService? juego;
    private int zonaSeleccionada = 1;

    private int RanuraElegida =>
        int.TryParse(cmbRanura.SelectedItem?.ToString(), out int ranura) ? ranura : 1;

    public FormularioPrincipal()
    {
        Text = "NEXUS | Exploration / Reality System";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1000, 700);
        Size = new Size(1180, 790);
        WindowState = FormWindowState.Maximized;
        BackColor = Fondo;
        ForeColor = Texto;
        Font = new Font("Segoe UI", 10);
        AutoScaleMode = AutoScaleMode.Dpi;

        AudioNexus.Inicializar();
        FormClosed += (_, _) => AudioNexus.Liberar();

        CrearEstructuraPrincipal();
        CrearMenuPrincipal();
        CrearInterfazJuego();

        mapaExploracion.SectorSeleccionado += SeleccionarZona;
        mapaExploracion.MovimientoSolicitado += ViajarA;
        panelMenu.SizeChanged += (_, _) => AjustarMenuPrincipal();

        panelJuego.Visible = false;
        panelMenu.Visible = true;
        panelMenu.BringToFront();
        CargarInformacionRanura();
    }

    private void CrearEstructuraPrincipal()
    {
        Panel zonaContenido = new()
        {
            Dock = DockStyle.Fill,
            BackColor = Fondo
        };

        panelMenu.Dock = DockStyle.Fill;
        panelJuego.Dock = DockStyle.Fill;

        zonaContenido.Controls.Add(panelJuego);
        zonaContenido.Controls.Add(panelMenu);

        lblIris.Dock = DockStyle.Bottom;
        lblIris.Height = 48;
        lblIris.BackColor = FondoPanel;
        lblIris.ForeColor = Cian;
        lblIris.TextAlign = ContentAlignment.MiddleLeft;
        lblIris.Padding = new Padding(18, 4, 12, 4);
        lblIris.Text = "IRIS  |  Sistema de apoyo listo.";

        Controls.Add(zonaContenido);
        Controls.Add(lblIris);
        lblIris.BringToFront();
    }

    private void CrearMenuPrincipal()
    {
        panelMenu.Controls.Clear();

        fondoMenu = new FondoMenuControl
        {
            Dock = DockStyle.Fill,
            TabStop = false
        };
        panelMenu.BackColor = Color.FromArgb(3, 12, 25);
        panelMenu.Controls.Add(fondoMenu);

        Label lblCadete = CrearEtiqueta("IDENTIFICACIÓN DEL CADETE", 9);
        lblCadete.ForeColor = Color.FromArgb(173, 243, 250);
        lblCadete.BackColor = Color.Transparent;
        lblCadete.AutoSize = true;
        fondoMenu.Controls.Add(lblCadete);

        txtNombre.MaxLength = 35;
        txtNombre.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        txtNombre.BackColor = Color.FromArgb(5, 29, 48);
        txtNombre.ForeColor = Texto;
        txtNombre.BorderStyle = BorderStyle.FixedSingle;
        txtNombre.Text = "";
        txtNombre.TextChanged += (_, _) => CargarInformacionRanura();
        fondoMenu.Controls.Add(txtNombre);

        Label lblRealidad = CrearEtiqueta("REALIDAD", 9);
        lblRealidad.ForeColor = Color.FromArgb(173, 243, 250);
        lblRealidad.BackColor = Color.Transparent;
        fondoMenu.Controls.Add(lblRealidad);

        cmbRealidad.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRealidad.Items.Clear();
        cmbRealidad.Items.AddRange(new object[] { "Alfa", "Beta" });
        cmbRealidad.SelectedIndex = 0;
        cmbRealidad.BackColor = Color.FromArgb(5, 29, 48);
        cmbRealidad.ForeColor = Texto;
        fondoMenu.Controls.Add(cmbRealidad);

        Label lblRanura = CrearEtiqueta("RANURA", 9);
        lblRanura.ForeColor = Color.FromArgb(173, 243, 250);
        lblRanura.BackColor = Color.Transparent;
        fondoMenu.Controls.Add(lblRanura);

        cmbRanura.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRanura.Items.Clear();
        cmbRanura.Items.AddRange(new object[] { "1", "2", "3" });
        cmbRanura.SelectedIndex = 0;
        cmbRanura.BackColor = Color.FromArgb(5, 29, 48);
        cmbRanura.ForeColor = Texto;
        cmbRanura.SelectedIndexChanged += (_, _) => CargarInformacionRanura();
        fondoMenu.Controls.Add(cmbRanura);

        lblInfoRanura.ForeColor = Color.FromArgb(168, 219, 232);
        lblInfoRanura.BackColor = Color.Transparent;
        lblInfoRanura.Font = new Font("Segoe UI", 8.5f);
        fondoMenu.Controls.Add(lblInfoRanura);

        btnMenuAventura = CrearBotonMenu("INICIAR AVENTURA CINEMÁTICA", AbrirAventuraCinematica, true);
        btnMenuIniciar = CrearBotonMenu("EXPLORAR REALIDADES", NuevaPartida);
        btnMenuContinuar = CrearBotonMenu("CONTINUAR PARTIDA");
        btnMenuContinuar.Click += (_, _) => ContinuarPartida();
        btnMenuRealidad = CrearBotonMenu("SELECCIONAR REALIDAD");
        btnMenuRealidad.Click += (_, _) => cmbRealidad.DroppedDown = true;
        btnMenuAjustes = CrearBotonMenu("AJUSTES / SQL SERVER");
        btnMenuAjustes.Click += (_, _) => ConfigurarSqlServer();
        btnMenuAudio = CrearBotonMenu("SONIDO: ACTIVADO", AlternarSonido);
        btnMenuAcerca = CrearBotonMenu("ACERCA DE NEXUS");
        btnMenuAcerca.Click += (_, _) => MostrarAcercaDe();
        btnMenuEliminar = CrearBotonMenu("ELIMINAR PARTIDA");
        btnMenuEliminar.Click += (_, _) => EliminarPartida();
        btnMenuSalir = CrearBotonMenu("SALIR DEL JUEGO");
        btnMenuSalir.Click += (_, _) => Salir();

        fondoMenu.Controls.AddRange(new Control[]
        {
            btnMenuAventura, btnMenuIniciar, btnMenuContinuar, btnMenuRealidad,
            btnMenuAjustes, btnMenuAudio, btnMenuAcerca, btnMenuEliminar, btnMenuSalir
        });

        AjustarMenuPrincipal();
        CargarInformacionRanura();
    }

    private BotonNeon CrearBotonMenu(string texto, Action? accion = null, bool destacado = false)
    {
        BotonNeon boton = new()
        {
            Text = texto,
            ColorNeon = destacado ? Color.FromArgb(255, 213, 42) : Cian,
            Destacado = destacado,
            Height = 54,
            Width = 330,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };

        boton.Click += (_, _) => AudioNexus.Reproducir(EfectoAudio.Interfaz);
        if (accion != null)
            boton.Click += (_, _) => accion();

        return boton;
    }

    private void AlternarSonido()
    {
        bool activo = AudioNexus.Alternar();
        btnMenuAudio.Text = activo ? "SONIDO: ACTIVADO" : "SONIDO: SILENCIADO";
        MostrarIris(activo ? "Audio ambiental y efectos activados." : "Audio silenciado.");
    }

    private void AjustarMenuPrincipal()
    {
        if (fondoMenu == null || fondoMenu.Controls.Count == 0)
            return;

        int w = fondoMenu.ClientSize.Width;
        int h = fondoMenu.ClientSize.Height;
        if (w < 200 || h < 200)
            return;

        int izquierda = (int)(w * .065f);
        int anchoEntrada = Math.Clamp((int)(w * .30f), 270, 430);
        int yEntrada = (int)(h * .665f);
        int xMenu = (int)(w * .70f);
        int anchoMenu = Math.Clamp((int)(w * .265f), 250, 390);
        Control? nombreLabel = fondoMenu.Controls.Cast<Control>()
            .FirstOrDefault(x => x is Label l && l.Text == "IDENTIFICACIÓN DEL CADETE");
        Control? realidadLabel = fondoMenu.Controls.Cast<Control>()
            .FirstOrDefault(x => x is Label l && l.Text == "REALIDAD");
        Control? ranuraLabel = fondoMenu.Controls.Cast<Control>()
            .FirstOrDefault(x => x is Label l && l.Text == "RANURA");

        nombreLabel?.SetBounds(izquierda, yEntrada - 27, anchoEntrada, 22);
        txtNombre.SetBounds(izquierda, yEntrada, anchoEntrada, 35);

        int selectorY = yEntrada + 52;
        realidadLabel?.SetBounds(izquierda, selectorY, anchoEntrada / 2 - 8, 18);
        ranuraLabel?.SetBounds(izquierda + anchoEntrada / 2 + 6, selectorY, anchoEntrada / 2 - 6, 18);
        cmbRealidad.SetBounds(izquierda, selectorY + 21, anchoEntrada / 2 - 12, 34);
        cmbRanura.SetBounds(izquierda + anchoEntrada / 2 + 4, selectorY + 21, anchoEntrada / 2 - 4, 34);
        lblInfoRanura.SetBounds(izquierda, selectorY + 63, anchoEntrada, 34);

        BotonNeon[] botones =
        {
            btnMenuAventura, btnMenuIniciar, btnMenuContinuar, btnMenuRealidad,
            btnMenuAjustes, btnMenuAudio, btnMenuAcerca, btnMenuEliminar, btnMenuSalir
        };

        int inicioY = Math.Max(42, (int)(h * .11f));
        int espacio = Math.Clamp((int)(h * .012f), 6, 12);
        int alto = Math.Clamp((h - inicioY - 32 - (botones.Length - 1) * espacio) / botones.Length, 40, 56);
        for (int i = 0; i < botones.Length; i++)
        {
            botones[i].SetBounds(xMenu, inicioY + i * (alto + espacio), anchoMenu, alto);
        }
        fondoMenu.Invalidate();
    }

    private void AbrirAventuraCinematica()
    {
        if (juego == null)
        {
            NuevaPartida();
            if (juego == null)
                return;
        }

        using AventuraCinematicaForm aventura = new(juego.Partida);
        aventura.ShowDialog(this);
        zonaSeleccionada = juego.Partida.PosicionActual;
        ActualizarInterfaz();
        CargarInformacionRanura();
        MostrarIris("Aventura cinemática cerrada. El cadete y su progreso se conservaron.");
    }

    private void MostrarAcercaDe()
    {
        MessageBox.Show(
            "NEXUS — Exploration / Reality System\n\n" +
            "Año 2297. Un cadete explora realidades alternativas, investiga anomalías y protege la estabilidad dimensional con la ayuda de IRIS.\n\n" +
            "Controles de exploración:\n" +
            "• Flechas o W A S D para caminar a un sector vecino.\n" +
            "• Clic en un sector conectado para desplazarte.\n" +
            "• Usa el panel de misión para analizar, recuperar recursos y volver a la base.",
            "Acerca de NEXUS",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void CrearInterfazJuego()
    {
        TableLayoutPanel layout = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(12),
            BackColor = Fondo
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        FlowLayoutPanel encabezado = new()
        {
            Dock = DockStyle.Fill,
            BackColor = FondoPanel,
            Padding = new Padding(12, 9, 8, 5),
            WrapContents = false
        };

        lblCadete.Width = 230;
        lblCadete.Height = 50;
        lblCadete.ForeColor = Cian;
        lblCadete.TextAlign = ContentAlignment.MiddleLeft;
        encabezado.Controls.Add(lblCadete);

        lblRecursos.Width = 345;
        lblRecursos.Height = 50;
        lblRecursos.ForeColor = Texto;
        lblRecursos.TextAlign = ContentAlignment.MiddleLeft;
        encabezado.Controls.Add(lblRecursos);

        Button btnMenu = CrearBoton("MENÚ PRINCIPAL", VolverAlMenu, 150, 38);
        btnMenu.Margin = new Padding(10, 6, 5, 5);
        encabezado.Controls.Add(btnMenu);

        Button btnMdi = CrearBoton("VENTANAS MDI", AbrirVentanasMdi, 145, 38);
        btnMdi.Margin = new Padding(4, 6, 5, 5);
        encabezado.Controls.Add(btnMdi);

        pestanas.Dock = DockStyle.Fill;
        pestanas.Controls.Add(CrearPaginaExploracion());
        pestanas.Controls.Add(CrearPaginaMisiones());
        pestanas.Controls.Add(CrearPaginaInventario());

        layout.Controls.Add(encabezado, 0, 0);
        layout.Controls.Add(pestanas, 0, 1);
        panelJuego.Controls.Add(layout);
    }

    private TabPage CrearPaginaExploracion()
    {
        TabPage pagina = new("Exploración")
        {
            BackColor = Fondo,
            Padding = new Padding(8)
        };

        SplitContainer split = new()
        {
            Dock = DockStyle.Fill,
            Size = new Size(1000, 600),
            Orientation = Orientation.Vertical,
            SplitterDistance = 560,
            BackColor = Fondo
        };

        TableLayoutPanel panelMapa = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(5),
            BackColor = Fondo
        };
        panelMapa.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        panelMapa.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panelMapa.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));

        Label tituloMapa = CrearEtiqueta("MAPA DE SECTORES", 15);
        tituloMapa.Font = new Font("Segoe UI", 15, FontStyle.Bold);
        panelMapa.Controls.Add(tituloMapa, 0, 0);

        mapaExploracion.Dock = DockStyle.Fill;
        mapaExploracion.Margin = new Padding(2);
        mapaExploracion.MinimumSize = new Size(300, 250);
        panelMapa.Controls.Add(mapaExploracion, 0, 1);

        FlowLayoutPanel filaSeleccion = new()
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(3, 10, 2, 2)
        };

        lblZonaSeleccionada.Width = 300;
        lblZonaSeleccionada.Height = 48;
        lblZonaSeleccionada.ForeColor = Texto;
        lblZonaSeleccionada.TextAlign = ContentAlignment.MiddleLeft;
        filaSeleccion.Controls.Add(lblZonaSeleccionada);
        filaSeleccion.Controls.Add(CrearBoton("VIAJAR A ZONA", ViajarSeleccionado, 150, 40, true));
        panelMapa.Controls.Add(filaSeleccion, 0, 2);

        split.Panel1.Controls.Add(panelMapa);

        FlowLayoutPanel acciones = new()
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(15, 8, 5, 5),
            BackColor = Fondo
        };

        Label tituloEstado = CrearEtiqueta("ESTADO DEL EXPLORADOR", 13);
        tituloEstado.Font = new Font("Segoe UI", 13, FontStyle.Bold);
        acciones.Controls.Add(tituloEstado);

        lblEstadoExplorador.AutoSize = false;
        lblEstadoExplorador.Width = 390;
        lblEstadoExplorador.Height = 95;
        lblEstadoExplorador.BackColor = FondoPanel;
        lblEstadoExplorador.Padding = new Padding(10);
        acciones.Controls.Add(lblEstadoExplorador);

        Label tituloResumen = CrearEtiqueta("MISIÓN ACTIVA", 12);
        tituloResumen.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        acciones.Controls.Add(tituloResumen);

        lblResumenMision.AutoSize = false;
        lblResumenMision.Width = 390;
        lblResumenMision.Height = 115;
        lblResumenMision.BackColor = FondoPanel;
        lblResumenMision.Padding = new Padding(10);
        acciones.Controls.Add(lblResumenMision);

        acciones.Controls.Add(CrearEtiqueta("Frecuencia del escáner", 10));
        numFrecuencia.Minimum = 1;
        numFrecuencia.Maximum = 100;
        numFrecuencia.Value = 60;
        numFrecuencia.Width = 100;
        acciones.Controls.Add(numFrecuencia);

        btnEscanear = CrearBoton("ESCANEAR ANOMALÍA", Escanear, 215, 40, true);
        btnRecargar = CrearBoton("RECARGAR EN LA BASE", Recargar, 215, 40);
        btnPurgar = CrearBoton("PURGAR NÚCLEO", Purgar, 215, 40);
        btnCambiarRealidad = CrearBoton("CAMBIAR REALIDAD", CambiarRealidad, 215, 40);
        Button btnGuardar = CrearBoton("GUARDAR PARTIDA", GuardarPartida, 215, 40);

        acciones.Controls.Add(btnEscanear);
        acciones.Controls.Add(btnRecargar);
        acciones.Controls.Add(btnPurgar);
        acciones.Controls.Add(btnCambiarRealidad);
        acciones.Controls.Add(btnGuardar);

        split.Panel2.Controls.Add(acciones);
        pagina.Controls.Add(split);
        return pagina;
    }

    private TabPage CrearPaginaMisiones()
    {
        TabPage pagina = new("Misiones")
        {
            BackColor = Fondo,
            Padding = new Padding(22)
        };

        TableLayoutPanel layout = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Fondo
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));

        Label titulo = CrearEtiqueta("REGISTRO DE CAMPAÑA", 18);
        titulo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
        layout.Controls.Add(titulo, 0, 0);

        txtDetalleMision.Dock = DockStyle.Fill;
        txtDetalleMision.Multiline = true;
        txtDetalleMision.ReadOnly = true;
        txtDetalleMision.BackColor = FondoPanel;
        txtDetalleMision.ForeColor = Texto;
        txtDetalleMision.BorderStyle = BorderStyle.None;
        txtDetalleMision.Font = new Font("Segoe UI", 12);
        txtDetalleMision.ScrollBars = ScrollBars.Vertical;
        txtDetalleMision.Padding = new Padding(12);
        layout.Controls.Add(txtDetalleMision, 0, 1);

        FlowLayoutPanel botones = new()
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(2, 12, 2, 2)
        };
        btnSiguienteMision = CrearBoton("SIGUIENTE MISIÓN", SiguienteMision, 220, 42, true);
        botones.Controls.Add(btnSiguienteMision);
        botones.Controls.Add(CrearBoton("VOLVER A EXPLORACIÓN", () => pestanas.SelectedIndex = 0, 220, 42));
        layout.Controls.Add(botones, 0, 2);

        pagina.Controls.Add(layout);
        return pagina;
    }

    private TabPage CrearPaginaInventario()
    {
        TabPage pagina = new("Inventario")
        {
            BackColor = Fondo,
            Padding = new Padding(22)
        };

        TableLayoutPanel layout = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Fondo
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78));

        Label titulo = CrearEtiqueta("INVENTARIO DEL CADETE", 18);
        titulo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
        layout.Controls.Add(titulo, 0, 0);

        listaInventario.Dock = DockStyle.Fill;
        listaInventario.BackColor = FondoPanel;
        listaInventario.ForeColor = Texto;
        listaInventario.Font = new Font("Segoe UI", 11);
        listaInventario.SelectedIndexChanged += (_, _) => ActualizarEstadoBotonInventario();
        layout.Controls.Add(listaInventario, 0, 1);

        FlowLayoutPanel fila = new()
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(2, 10, 2, 2)
        };
        btnUsarCelda = CrearBoton("USAR OBJETO SELECCIONADO", UsarCelda, 240, 42, true);
        fila.Controls.Add(btnUsarCelda);

        lblInventarioAyuda.Width = 500;
        lblInventarioAyuda.Height = 48;
        lblInventarioAyuda.ForeColor = TextoSuave;
        lblInventarioAyuda.TextAlign = ContentAlignment.MiddleLeft;
        fila.Controls.Add(lblInventarioAyuda);

        layout.Controls.Add(fila, 0, 2);
        pagina.Controls.Add(layout);
        return pagina;
    }

    private Label CrearEtiqueta(string texto, int tamano)
    {
        return new Label
        {
            Text = texto,
            AutoSize = true,
            ForeColor = Texto,
            Font = new Font("Segoe UI", tamano),
            Margin = new Padding(5, 7, 5, 5)
        };
    }

    private Button CrearBoton(string texto, Action accion, int ancho, int alto, bool destacado = false)
    {
        Button boton = new()
        {
            Text = texto,
            Width = ancho,
            Height = alto,
            BackColor = destacado ? Color.FromArgb(27, 106, 119) : PanelClaro,
            ForeColor = Texto,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Margin = new Padding(4)
        };
        boton.FlatAppearance.BorderColor = destacado ? Cian : Color.FromArgb(65, 92, 120);
        boton.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 85, 112);
        boton.Click += (_, _) => AudioNexus.Reproducir(EfectoAudio.Interfaz);
        boton.Click += (_, _) => accion();
        return boton;
    }

    private void NuevaPartida()
    {
        string nombre = txtNombre.Text.Trim();

        if (string.IsNullOrWhiteSpace(nombre))
        {
            MostrarIris("Debes escribir el nombre del cadete.");
            txtNombre.Focus();
            return;
        }

        int ranura = RanuraElegida;

        if (GuardadoLocal.ExistePartida(ranura))
        {
            DialogResult respuesta = MessageBox.Show(
                $"La ranura {ranura} ya contiene una partida. ¿Quieres reemplazarla?",
                "Confirmar nueva partida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (respuesta != DialogResult.Yes)
                return;
        }

        Partida partida = new()
        {
            NumeroRanura = ranura,
            Cadete = new Explorador
            {
                Nombre = nombre,
                RealidadActual = cmbRealidad.SelectedItem?.ToString() ?? "Alfa"
            },
            Misiones = CampanaService.CrearCampana(),
            ProgresoAlfa = new ProgresoMapa(),
            ProgresoBeta = new ProgresoMapa()
        };

        juego = new JuegoService(partida);
        zonaSeleccionada = 1;
        AbrirJuego();
        AudioNexus.Reproducir(EfectoAudio.Portal);
        GuardarAutomaticamente();
        MostrarIris($"Bienvenido, {nombre}. MIS-001 está activa. IRIS te guiará durante la exploración.");
    }

    private async void ContinuarPartida()
    {
        try
        {
            Partida? partida = GuardadoLocal.Cargar(RanuraElegida);

            if (partida == null && SqlServerRepository.EstaConfigurado &&
                !string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                var repositorioSql = new SqlServerRepository();
                partida = await repositorioSql.CargarAsync(txtNombre.Text.Trim(), RanuraElegida);
            }

            if (partida == null)
            {
                MostrarIris("No hay una partida en esta ranura local ni en SQL Server (si está configurado).");
                return;
            }

            juego = new JuegoService(partida);
            zonaSeleccionada = juego.Partida.PosicionActual;
            AbrirJuego();
            AudioNexus.Reproducir(EfectoAudio.Portal);
            MostrarIris($"Partida de {juego.Cadete.Nombre} recuperada correctamente.");
        }
        catch (Exception)
        {
            MostrarIris("No se pudo leer esta partida. El archivo puede estar dañado.");
        }
    }

    private void AbrirJuego()
    {
        panelMenu.Visible = false;
        panelJuego.Visible = true;
        panelJuego.BringToFront();
        pestanas.SelectedIndex = 0;
        ActualizarInterfaz();
        mapaExploracion.Focus();
    }

    private void VolverAlMenu()
    {
        if (juego != null)
            GuardarAutomaticamente();

        panelJuego.Visible = false;
        panelMenu.Visible = true;
        panelMenu.BringToFront();
        CargarInformacionRanura();
        MostrarIris("Estás en el centro de acceso. Tu progreso se conserva en la ranura seleccionada.");
    }

    private void AbrirVentanasMdi()
    {
        if (juego == null)
            return;

        new VentanaMdiNexus(juego).Show(this);
    }

    private async void CargarInformacionRanura()
    {
        if (cmbRanura.SelectedItem == null)
            return;

        int ranura = RanuraElegida;
        string nombre = txtNombre.Text.Trim();
        bool existeLocal = GuardadoLocal.ExistePartida(ranura);

        try
        {
            lblInfoRanura.Text = existeLocal
                ? GuardadoLocal.ObtenerDescripcionRanura(ranura)
                : $"Ranura {ranura} — Vacía localmente";
        }
        catch
        {
            lblInfoRanura.Text = "No se pudo leer la información de la ranura.";
            return;
        }

        if (existeLocal || !SqlServerRepository.EstaConfigurado || string.IsNullOrWhiteSpace(nombre))
            return;

        lblInfoRanura.Text += " — Consultando SQL Server…";
        try
        {
            string? resumen = await new SqlServerRepository().ObtenerResumenAsync(nombre, ranura);
            if (RanuraElegida != ranura || txtNombre.Text.Trim() != nombre)
                return;

            lblInfoRanura.Text = resumen ?? $"Ranura {ranura} — Sin partida local ni remota";
        }
        catch
        {
            if (RanuraElegida == ranura && txtNombre.Text.Trim() == nombre)
                lblInfoRanura.Text = $"Ranura {ranura} — SQL Server no disponible";
        }
    }

    private async void EliminarPartida()
    {
        int ranura = RanuraElegida;
        string nombre = txtNombre.Text.Trim();
        bool existeLocal = GuardadoLocal.ExistePartida(ranura);

        try
        {
            if (existeLocal && string.IsNullOrWhiteSpace(nombre))
                nombre = GuardadoLocal.Cargar(ranura)?.Cadete.Nombre ?? "";

            bool sqlDisponible = SqlServerRepository.EstaConfigurado;
            if (!existeLocal && !sqlDisponible)
            {
                MostrarIris($"La ranura {ranura} está vacía.");
                return;
            }

            if (sqlDisponible && string.IsNullOrWhiteSpace(nombre))
            {
                MostrarIris("Escribe el nombre del cadete para borrar su partida de SQL Server.");
                txtNombre.Focus();
                return;
            }

            string jugador = string.IsNullOrWhiteSpace(nombre) ? "el cadete" : nombre;
            if (MessageBox.Show(
                    $"¿Eliminar la partida de {jugador} en la ranura {ranura}, tanto local como en SQL Server si está configurado?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            bool eliminadaSql = false;
            if (sqlDisponible)
                eliminadaSql = await new SqlServerRepository().EliminarAsync(nombre, ranura);

            bool eliminadaLocal = GuardadoLocal.Eliminar(ranura);
            CargarInformacionRanura();

            MostrarIris(eliminadaLocal || eliminadaSql
                ? $"Partida eliminada de la ranura {ranura}."
                : $"No se encontró una partida de {jugador} en la ranura {ranura}.");
        }
        catch (Exception error)
        {
            MostrarIris("No se pudo eliminar la partida. " + error.Message);
        }
    }

    private void MostrarAyuda()
    {
        MessageBox.Show(
            "NEXUS — Ayuda rápida\n\n" +
            "1. Escribe el nombre del cadete y elige una ranura.\n" +
            "2. Inicia una partida o continúa una guardada.\n" +
            "3. Selecciona un sector vecino y pulsa VIAJAR A ZONA.\n" +
            "4. Recupera recursos y analiza las anomalías indicadas por la misión.\n" +
            "5. Vuelve a la base para recargar, purgar el núcleo y completar objetivos.\n" +
            "6. Usa SIGUIENTE MISIÓN para avanzar en la campaña.\n\n" +
            "Cada viaje cuesta 10 puntos de energía. Los análisis normales cuestan 5 y los críticos 20.",
            "Ayuda de NEXUS",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private async void ConfigurarSqlServer()
    {
        if (!SqlServerRepository.EstaConfigurado)
        {
            MessageBox.Show(
                "SQL Server todavía no está configurado en esta computadora.\n\n" +
                "1. Ejecuta database/01-esquema.sql en SQL Server Management Studio.\n" +
                "2. Configura la variable de entorno NEXUS_SQLSERVER_CONNECTION.\n" +
                "3. Abre Visual Studio desde una terminal que tenga esa variable.\n\n" +
                "La partida local seguirá funcionando sin SQL Server.",
                "Configuración de SQL Server",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        try
        {
            var repositorio = new SqlServerRepository();
            await repositorio.ProbarConexionAsync();
            MessageBox.Show("Conexión con SQL Server correcta.", "NEXUS",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception error)
        {
            MessageBox.Show("No se pudo conectar con SQL Server:\n" + error.Message,
                "NEXUS - Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void Salir()
    {
        if (MessageBox.Show("¿Deseas cerrar NEXUS?", "Salir",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            if (juego != null)
                GuardarAutomaticamente();
            Close();
        }
    }

    private void SeleccionarZona(int indice)
    {
        if (juego == null)
            return;

        zonaSeleccionada = indice;
        ActualizarInterfaz();
    }

    private void ViajarSeleccionado()
    {
        ViajarA(zonaSeleccionada);
    }

    private void ViajarA(int destino)
    {
        if (juego == null)
            return;

        int origen = juego.Partida.PosicionActual;
        ResultadoAccion resultado = juego.Viajar(destino);

        if (resultado.Exito && destino != origen)
        {
            AudioNexus.Reproducir(EfectoAudio.Viaje);
            zonaSeleccionada = destino;
            ActualizarInterfaz();
            mapaExploracion.AnimarMovimiento(origen, destino);
        }
        else
        {
            MostrarIris(resultado.Mensaje);
            ActualizarInterfaz();
        }

        if (resultado.Exito)
            GuardarAutomaticamente();
    }

    private void Escanear()
    {
        EjecutarAccion(() => juego!.Escanear((int)numFrecuencia.Value), EfectoAudio.Escaneo);
    }

    private void Recargar()
    {
        EjecutarAccion(() => juego!.Recargar(), EfectoAudio.Recarga);
    }

    private void Purgar()
    {
        EjecutarAccion(() => juego!.PurgarNucleo(), EfectoAudio.Recarga);
    }

    private void CambiarRealidad()
    {
        EjecutarAccion(() => juego!.CambiarRealidad(), EfectoAudio.Portal);
    }

    private void SiguienteMision()
    {
        if (juego == null)
            return;

        ResultadoAccion resultado = juego.AvanzarMision();
        MostrarIris(resultado.Mensaje);
        ActualizarInterfaz();

        if (resultado.Exito)
        {
            AudioNexus.Reproducir(EfectoAudio.Mision);
            GuardarAutomaticamente();
        }
    }

    private void UsarCelda()
    {
        if (listaInventario.SelectedItem is not ObjetoInventario objeto)
        {
            MostrarIris("Selecciona un objeto del inventario primero.");
            return;
        }

        EjecutarAccion(() => juego!.UsarObjeto(objeto.Nombre), EfectoAudio.Recurso);
    }

    private void ActualizarEstadoBotonInventario()
    {
        if (juego == null || btnUsarCelda == null)
            return;

        bool seleccionUsable = listaInventario.SelectedItem is ObjetoInventario objeto &&
            objeto.Nombre == "Celda de energía" && objeto.Cantidad > 0 &&
            juego.Cadete.Energia < 100;

        btnUsarCelda.Enabled = seleccionUsable;
    }

    private void EjecutarAccion(Func<ResultadoAccion> accion, EfectoAudio efecto)
    {
        if (juego == null)
            return;

        ResultadoAccion resultado = accion();
        MostrarIris(resultado.Mensaje);
        ActualizarInterfaz();

        if (resultado.Exito)
        {
            AudioNexus.Reproducir(efecto);
            GuardarAutomaticamente();
        }
    }

    private async void GuardarPartida()
    {
        if (juego == null)
        {
            MostrarIris("No existe una partida activa para guardar.");
            return;
        }

        try
        {
            GuardadoLocal.Guardar(juego.Partida);

            if (SqlServerRepository.EstaConfigurado)
            {
                var repositorioSql = new SqlServerRepository();
                await repositorioSql.GuardarAsync(juego.Partida);
                MostrarIris($"Partida guardada en este equipo y en SQL Server (ranura {juego.Partida.NumeroRanura}).");
            }
            else
            {
                MostrarIris($"Partida guardada localmente en la ranura {juego.Partida.NumeroRanura}. SQL Server no está configurado en este equipo.");
            }
        }
        catch
        {
            MostrarIris("No se pudo guardar. Comprueba los permisos de la carpeta de datos de usuario.");
        }
    }

    private void GuardarAutomaticamente()
    {
        if (juego == null)
            return;

        try
        {
            GuardadoLocal.Guardar(juego.Partida);
        }
        catch
        {
            MostrarIris("No se pudo guardar automáticamente. Usa el botón Guardar partida.");
        }
    }

    private void ActualizarInterfaz()
    {
        if (juego == null)
            return;

        Explorador cadete = juego.Cadete;
        Mision? mision = juego.MisionActual;

        lblCadete.Text = $"NEXUS  /  {cadete.Nombre}\nREALIDAD {cadete.RealidadActual.ToUpperInvariant()}";
        lblRecursos.Text =
            $"ENERGÍA  {cadete.Energia}/100     ESTABILIDAD  {cadete.Estabilidad}/100\n" +
            $"NIVEL {cadete.NivelAcceso}     NÚCLEO {(cadete.NucleoInestable ? "INESTABLE" : "NORMAL")}";

        if (mision == null)
        {
            lblEstadoExplorador.Text = "Campaña completada. Puedes revisar el inventario o iniciar otra partida.";
            lblResumenMision.Text = "Todas las misiones de la campaña inicial están completadas.";
            txtDetalleMision.Text = "¡Felicidades, cadete! Has completado la campaña inicial de NEXUS.";
            btnEscanear.Enabled = false;
            btnRecargar.Enabled = juego.Partida.PosicionActual == 0;
            btnPurgar.Enabled = false;
            btnCambiarRealidad.Enabled = false;
            btnSiguienteMision.Enabled = false;
        }
        else
        {
            lblEstadoExplorador.Text =
                $"Cadete: {cadete.Nombre}\n" +
                $"Realidad: {cadete.RealidadActual} | Nivel de acceso: {cadete.NivelAcceso}\n" +
                $"Energía: {cadete.Energia}/100 | Estabilidad: {cadete.Estabilidad}/100\n" +
                $"Núcleo: {(cadete.NucleoInestable ? "Inestable" : "Normal")}";

            lblResumenMision.Text =
                $"{mision.Codigo} — {mision.Nombre}\n" +
                $"Realidad requerida: {mision.RealidadObjetivo}\n" +
                $"{JuegoService.ResumenObjetivos(mision)}\n" +
                $"Estado: {mision.Estado}";

            btnSiguienteMision.Enabled = mision.Completada;
            btnEscanear.Enabled =
                juego.MapaActual[juego.Partida.PosicionActual].Tipo == TipoZona.Anomalia &&
                !juego.Partida.ZonasExploradas[juego.Partida.PosicionActual];
            btnRecargar.Enabled = juego.Partida.PosicionActual == 0 &&
                (cadete.Energia < 100 || cadete.Estabilidad < 100);
            btnPurgar.Enabled = juego.Partida.PosicionActual == 0 && cadete.NucleoInestable;
            btnCambiarRealidad.Enabled = juego.Partida.PosicionActual == 0 &&
                cadete.RealidadActual != mision.RealidadObjetivo;

            var lineas = juego.Partida.Misiones.Select((item, indice) =>
                $"{item.Codigo} — {item.Nombre}\r\n" +
                $"Estado: {(indice < juego.Partida.IndiceMisionActual ? "Completada" : item.Estado)}\r\n" +
                $"Realidad: {item.RealidadObjetivo}\r\n" +
                $"Objetivo: {item.Descripcion}\r\n" +
                $"Recompensa: {item.Recompensa}\r\n");

            txtDetalleMision.Text =
                string.Join("\r\n------------------------------\r\n", lineas) +
                $"\r\n\r\nMISIÓN ACTUAL: {mision.Codigo}\r\n" +
                JuegoService.ResumenObjetivos(mision);
        }

        mapaExploracion.Actualizar(juego, zonaSeleccionada);
        ZonaInfo seleccion = juego.MapaActual[zonaSeleccionada];
        lblZonaSeleccionada.Text =
            $"Seleccionada: {seleccion.Nombre}\nEstado: {juego.ObtenerEstadoZona(zonaSeleccionada)}";

        listaInventario.Items.Clear();
        foreach (ObjetoInventario objeto in cadete.Inventario.Where(item => item.Cantidad > 0))
            listaInventario.Items.Add(objeto);

        ActualizarEstadoBotonInventario();
        lblInventarioAyuda.Text = listaInventario.Items.Count == 0
            ? "Todavía no encontraste objetos."
            : "Selecciona una celda de energía para recuperar 25 puntos. Las muestras son materiales de investigación.";
    }

    private void MostrarIris(string mensaje)
    {
        lblIris.Text = "IRIS  |  " + mensaje;
    }
}


