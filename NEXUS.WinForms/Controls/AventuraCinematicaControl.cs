using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using NexusJuegoForms.Audio;
using NexusJuegoForms.Models;

namespace NexusJuegoForms.Controls;

/// <summary>
/// Aventura de acción lateral vectorial. Todo el dibujo y la animación son
/// originales; el progreso vive en Partida y se serializa con el guardado actual.
/// </summary>
public sealed class AventuraCinematicaControl : Control
{
    private const float AnchoLogico = 1360f;
    private const float AltoLogico = 760f;
    private const float LongitudMundo = 6200f;
    private const float UmbralJefe = 5300f;
    private const float XJefe = 6120f;
    private const float Suelo = 582f;
    private const float AltoJugador = 82f;
    private static readonly float[] AparicionesEnemigos = { 520f, 1190f, 1840f, 2500f, 3480f, 4240f, 4910f };
    private static readonly (float Inicio, float Fin)[] Fosas =
    {
        (900f, 1080f), (2200f, 2380f), (3720f, 3920f), (4850f, 5030f)
    };

    private readonly System.Windows.Forms.Timer temporizador = new() { Interval = 16 };
    private readonly Stopwatch reloj = Stopwatch.StartNew();
    private readonly HashSet<Keys> teclas = new();
    private readonly List<Enemigo> enemigos = new();
    private readonly List<Proyectil> proyectiles = new();
    private readonly List<Cristal> cristales = new();
    private readonly List<Particula> particulas = new();
    private readonly Partida partida;
    private ProgresoAventura progreso;

    private ModoAventura modo;
    private ModoAventura modoDespuesDeHistoria;
    private List<TarjetaHistoria> tarjetas = new();
    private int tarjetaActual;
    private float jugadorX;
    private float jugadorOffset = -AltoJugador / 2;
    private float velocidadX;
    private float velocidadY;
    private float camaraX;
    private float tiempo;
    private float temporizadorDisparo;
    private float temporizadorSonidoDisparo;
    private float temporizadorDash;
    private float temporizadorGolpe;
    private float temporizadorJefe;
    private float temporizadorGuardado;
    private float mensajeTiempo;
    private float sacudida;
    private float tiempoCombo;
    private float impulsoDash;
    private string mensaje = "";
    private int vidas;
    private int energiaJefe;
    private int combo;
    private bool enSuelo = true;
    private bool miraDerecha = true;
    private bool solicitudSalto;
    private bool solicitudEspecial;
    private bool interludioActivado;
    private bool presentacionJefeActivada;
    private int siguienteAparicion;
    private int ultimaFaseJefe = 1;

    public event EventHandler? GuardarSolicitado;
    public event Action<string>? Aviso;
    public event Action? SolicitarCerrar;

    public AventuraCinematicaControl(Partida partida)
    {
        this.partida = partida ?? throw new ArgumentNullException(nameof(partida));
        this.partida.Normalizar();
        progreso = this.partida.ProgresoAventura;
        vidas = progreso.Vidas;
        energiaJefe = progreso.EnergiaJefe;
        jugadorX = progreso.Distancia;
        temporizador.Tick += (_, _) => Actualizar();

        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                 ControlStyles.Selectable, true);
        BackColor = Color.FromArgb(7, 12, 28);
        TabStop = true;
        Cursor = Cursors.Cross;
        GenerarCristales();
        RestaurarEnemigosPendientes();

        if (progreso.FinalCompletado)
            modo = ModoAventura.Finalizado;
        else if (progreso.JefeDerrotado)
            IniciarHistoria(HistoriaFinal, ModoAventura.Final);
        else if (!progreso.PrologoCompletado)
            IniciarHistoria(HistoriaPrologo, ModoAventura.Jugando);
        else if (jugadorX >= UmbralJefe && !progreso.PresentacionJefeVista)
            IniciarHistoria(HistoriaJefe, ModoAventura.Jefe);
        else
            modo = ModoAventura.Jugando;

        temporizador.Start();
    }

    private static readonly List<TarjetaHistoria> HistoriaPrologo = new()
    {
        new("AÑO 2297  /  EL ÚLTIMO FARO", "IRIS", "Tres realidades han perdido su señal. En el cielo, las estrellas empiezan a apagarse.", "La estación NEXUS está en silencio... salvo por una transmisión que nadie envió.", Color.FromArgb(82, 221, 232)),
        new("UNA VOZ AL OTRO LADO", "NEXUS", "Cadete, el Faro de Cristal se ha abierto desde dentro. Algo está usando nuestras coordenadas.", "Desciende al valle. Recupera los fragmentos de la baliza y no respondas a la voz.", Color.FromArgb(255, 203, 101)),
        new("PROTOCOLO: NO ABANDONAR A NADIE", "CADETE", "Si esa señal viene de otra versión de nosotros, debe haber alguien atrapado allí.", "IRIS, abre el portal. Esta vez no vamos a cerrar la puerta dejando a nadie atrás.", Color.FromArgb(156, 246, 195))
    };

    private static readonly List<TarjetaHistoria> HistoriaInterludio = new()
    {
        new("SECTOR UMBRAL  /  PUNTO DE CONTROL", "IRIS", "La baliza no está rota. Está intentando sostener una puerta entre realidades.", "Cada fragmento recuperado estabiliza el corredor. La señal hostil viene del otro lado.", Color.FromArgb(83, 224, 237)),
        new("LA RESPUESTA", "CADETE", "La voz repite mis recuerdos. No es una copia: es alguien que lleva demasiado tiempo esperando.", "IRIS, mantén abierta la ruta. Voy a llegar hasta el núcleo.", Color.FromArgb(255, 194, 111))
    };

    private static readonly List<TarjetaHistoria> HistoriaJefe = new()
    {
        new("EL CUSTODIO DEL UMBRAL", "EL ECO", "Por fin... alguien recuerda mi nombre. Me llamo NEXUS.", "No vine a destruir tu realidad. Vine a pedirte que no me dejes desaparecer.", Color.FromArgb(206, 119, 255)),
        new("UNA DECISIÓN IMPOSIBLE", "IRIS", "El núcleo está colapsando. Si lo destruimos, esa realidad desaparecerá.", "Cadete: desactiva el arma, no al guardián. Te daré una ventana de tres segundos.", Color.FromArgb(99, 231, 217))
    };

    private static readonly List<TarjetaHistoria> HistoriaFinal = new()
    {
        new("SILENCIO EN EL UMBRAL", "EL ECO", "No recuerdo el sol. Solo recuerdo que prometí mantener la puerta abierta.", "El guardián entrega su núcleo. Por primera vez, la señal deja de sonar como una alarma.", Color.FromArgb(218, 169, 255)),
        new("UN NUEVO FARO", "IRIS", "La baliza vuelve a encenderse. Miles de señales contestan desde el vacío.", "Las dos estaciones NEXUS comparten una sola ruta. Nadie volverá a cruzar a oscuras.", Color.FromArgb(98, 236, 220)),
        new("FIN DEL PRÓLOGO  /  COMIENZA LA RUTA", "CADETE", "No hay que salvar un universo de otro. Hay que construir un puente entre los dos.", "La expedición queda abierta. Las realidades ya saben que pueden llamarnos.", Color.FromArgb(255, 217, 123))
    };

    public void PresionarTecla(Keys tecla)
    {
        bool nueva = teclas.Add(tecla);
        if (!nueva)
            return;

        if (modo is ModoAventura.Prologo or ModoAventura.Interludio or ModoAventura.PresentacionJefe or ModoAventura.Final)
        {
            if (tecla is Keys.Space or Keys.Enter or Keys.J or Keys.X or Keys.Down)
                AvanzarHistoria();
            return;
        }

        if (tecla == Keys.Escape)
        {
            if (modo == ModoAventura.Finalizado)
                SolicitarCerrar?.Invoke();
            else if (modo == ModoAventura.Pausa)
                modo = modoDespuesDeHistoria;
            else if (modo is ModoAventura.Jugando or ModoAventura.Jefe)
            {
                modoDespuesDeHistoria = modo;
                modo = ModoAventura.Pausa;
            }
            Invalidate();
            return;
        }

        if (modo == ModoAventura.Pausa && tecla == Keys.Q)
        {
            SolicitarCerrar?.Invoke();
            return;
        }
        if (modo == ModoAventura.Pausa && tecla == Keys.S)
        {
            PedirGuardado("Guardado manual de aventura.");
            return;
        }
        if (modo == ModoAventura.Finalizado && tecla == Keys.R)
        {
            partida.ProgresoAventura = new ProgresoAventura();
            progreso = partida.ProgresoAventura;
            ReiniciarAventura();
            IniciarHistoria(HistoriaPrologo, ModoAventura.Jugando);
        }

        if (modo is not (ModoAventura.Jugando or ModoAventura.Jefe))
            return;

        if (tecla is Keys.Space or Keys.Up or Keys.W)
            solicitudSalto = true;
        if (tecla is Keys.K or Keys.ShiftKey)
            IniciarDash();
        if (tecla is Keys.E or Keys.L)
            solicitudEspecial = true;
        if (tecla is Keys.J or Keys.X)
            Disparar(forzar: true);
    }

    public void SoltarTecla(Keys tecla) => teclas.Remove(tecla);

    public void Detener() => temporizador.Stop();

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        Focus();
        if (modo is ModoAventura.Prologo or ModoAventura.Interludio or ModoAventura.PresentacionJefe or ModoAventura.Final)
            AvanzarHistoria();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        float escala = Math.Min(ClientSize.Width / AnchoLogico, ClientSize.Height / AltoLogico);
        if (escala <= 0f)
            return;

        float margenX = (ClientSize.Width - AnchoLogico * escala) / 2f;
        float margenY = (ClientSize.Height - AltoLogico * escala) / 2f;
        GraphicsState estado = g.Save();
        g.TranslateTransform(margenX, margenY);
        g.ScaleTransform(escala, escala);
        DibujarMundo(g);

        switch (modo)
        {
            case ModoAventura.Prologo:
            case ModoAventura.Interludio:
            case ModoAventura.PresentacionJefe:
            case ModoAventura.Final:
                DibujarCinematica(g);
                break;
            case ModoAventura.Pausa:
                DibujarPausa(g);
                break;
            case ModoAventura.Finalizado:
                DibujarResumenFinal(g);
                break;
        }
        g.Restore(estado);
    }

    private void Actualizar()
    {
        double ahora = reloj.Elapsed.TotalSeconds;
        double delta = ahora - tiempo;
        tiempo = (float)ahora;
        float dt = (float)Math.Clamp(delta, 0.001, 0.035);
        temporizadorDisparo = Math.Max(0f, temporizadorDisparo - dt);
        temporizadorSonidoDisparo = Math.Max(0f, temporizadorSonidoDisparo - dt);
        temporizadorDash = Math.Max(0f, temporizadorDash - dt);
        temporizadorGolpe = Math.Max(0f, temporizadorGolpe - dt);
        mensajeTiempo = Math.Max(0f, mensajeTiempo - dt);
        sacudida = Math.Max(0f, sacudida - dt * 21f);
        tiempoCombo = Math.Max(0f, tiempoCombo - dt);
        temporizadorGuardado += dt;

        if (modo is ModoAventura.Jugando or ModoAventura.Jefe)
        {
            ActualizarJuego(dt);
            if (temporizadorGuardado >= 12f)
            {
                temporizadorGuardado = 0f;
                PedirGuardado("Progreso de aventura guardado.");
            }
        }

        for (int i = particulas.Count - 1; i >= 0; i--)
        {
            Particula p = particulas[i];
            p.X += p.VX * dt;
            p.Y += p.VY * dt;
            p.VY += 145f * dt;
            p.Vida -= dt;
            if (p.Vida <= 0f)
                particulas.RemoveAt(i);
        }

        Invalidate();
    }

    private void ActualizarJuego(float dt)
    {
        bool izquierda = teclas.Contains(Keys.A) || teclas.Contains(Keys.Left);
        bool derecha = teclas.Contains(Keys.D) || teclas.Contains(Keys.Right);
        int direccion = (derecha ? 1 : 0) - (izquierda ? 1 : 0);

        if (direccion != 0)
        {
            miraDerecha = direccion > 0;
            velocidadX = Math.Clamp(velocidadX + direccion * 1550f * dt, -292f, 292f);
        }
        else if (impulsoDash <= 0f)
            velocidadX *= MathF.Pow(0.0015f, dt);

        if (impulsoDash > 0f)
        {
            velocidadX = miraDerecha ? 790f : -790f;
            impulsoDash = Math.Max(0f, impulsoDash - dt);
        }

        jugadorX += velocidadX * dt;
        if (modo == ModoAventura.Jefe)
            jugadorX = Math.Clamp(jugadorX, UmbralJefe, UmbralJefe + 430f);
        else
            jugadorX = Math.Clamp(jugadorX, 0f, LongitudMundo);

        if (solicitudSalto && enSuelo)
        {
            velocidadY = -610f;
            enSuelo = false;
            AudioNexus.Reproducir(EfectoAudio.Viaje);
            CrearParticulas(jugadorX, -AltoJugador, Color.FromArgb(128, 239, 239), 8);
        }
        solicitudSalto = false;

        if (!enSuelo)
        {
            velocidadY += 1550f * dt;
            jugadorOffset += velocidadY * dt;
            if (!SobreFosa(jugadorX) && jugadorOffset >= -AltoJugador / 2)
            {
                jugadorOffset = -AltoJugador / 2;
                velocidadY = 0f;
                enSuelo = true;
            }
            else if (jugadorOffset > 230f)
            {
                CaerAlVacío();
                return;
            }
        }

        if (teclas.Contains(Keys.J) || teclas.Contains(Keys.X))
            Disparar();
        if (solicitudEspecial)
            DisparoEspecial();
        solicitudEspecial = false;

        if (modo == ModoAventura.Jugando)
        {
            ProcesarApariciones();
            ProcesarPuntosControl();
            if (jugadorX >= 3100f && !progreso.InterludioCompletado && !interludioActivado)
            {
                interludioActivado = true;
                IniciarHistoria(HistoriaInterludio, ModoAventura.Jugando);
                PedirGuardado("Punto de control del Umbral activado.");
                return;
            }
            if (jugadorX >= UmbralJefe)
            {
                jugadorX = UmbralJefe;
                // El encuentro final debe empezar limpio; los centinelas del
                // recorrido no siguen atacando mientras se muestra la historia.
                enemigos.Clear();
                proyectiles.Clear();
                if (!progreso.PresentacionJefeVista && !presentacionJefeActivada)
                {
                    presentacionJefeActivada = true;
                    IniciarHistoria(HistoriaJefe, ModoAventura.Jefe);
                }
                else
                    modo = ModoAventura.Jefe;
                PedirGuardado("El Custodio del Umbral está activo.");
                return;
            }
        }

        ActualizarEnemigos(dt);
        ActualizarProyectiles(dt);
        ActualizarCristales();

        if (modo == ModoAventura.Jefe)
            ActualizarJefe(dt);

        camaraX = Math.Clamp(jugadorX - 470f, 0f, LongitudMundo - AnchoLogico + 70f);
        progreso.Distancia = jugadorX;
        progreso.Vidas = vidas;
        progreso.EnergiaJefe = energiaJefe;
    }

    private void Disparar(bool forzar = false)
    {
        if (!forzar && temporizadorDisparo > 0f)
            return;
        temporizadorDisparo = 0.21f;
        proyectiles.Add(new Proyectil(jugadorX + (miraDerecha ? 23f : -23f), jugadorOffset - 15f,
            miraDerecha ? 830f : -830f, 0f, true, 1, 8f, Color.FromArgb(116, 251, 239)));
        if (temporizadorSonidoDisparo <= 0f)
        {
            AudioNexus.Reproducir(EfectoAudio.Escaneo);
            temporizadorSonidoDisparo = 0.55f;
        }
    }

    private void DisparoEspecial()
    {
        if (partida.Cadete.Energia < 22)
        {
            MostrarAviso("Energía insuficiente: el pulso requiere 22 unidades.");
            return;
        }

        partida.Cadete.Energia -= 22;
        float direccion = miraDerecha ? 1f : -1f;
        proyectiles.Add(new Proyectil(jugadorX + direccion * 24f, jugadorOffset - 11f,
            direccion * 620f, 0f, true, 5, 19f, Color.FromArgb(255, 218, 117)));
        CrearParticulas(jugadorX + direccion * 38f, jugadorOffset - 12f, Color.FromArgb(255, 211, 103), 18);
        AudioNexus.Reproducir(EfectoAudio.Portal);
        MostrarAviso("PULSO IRIS // energía -22");
        PedirGuardado("Pulso especial activado.");
    }

    private void IniciarDash()
    {
        if (temporizadorDash > 0f || modo is not (ModoAventura.Jugando or ModoAventura.Jefe))
            return;
        temporizadorDash = 0.88f;
        impulsoDash = 0.18f;
        temporizadorGolpe = Math.Max(temporizadorGolpe, 0.25f);
        AudioNexus.Reproducir(EfectoAudio.Portal);
        CrearParticulas(jugadorX, jugadorOffset - 28f, Color.FromArgb(92, 228, 255), 15);
    }

    private void ProcesarApariciones()
    {
        while (siguienteAparicion < AparicionesEnemigos.Length &&
               jugadorX + 940f >= AparicionesEnemigos[siguienteAparicion])
        {
            float x = AparicionesEnemigos[siguienteAparicion++];
            enemigos.Add(new Enemigo(x, x % 3 > 1.4f ? TipoEnemigo.Guardia : TipoEnemigo.Vigilia));
        }
    }

    private void RestaurarEnemigosPendientes()
    {
        siguienteAparicion = 0;
        while (siguienteAparicion < AparicionesEnemigos.Length &&
               AparicionesEnemigos[siguienteAparicion] < jugadorX - 100f)
            siguienteAparicion++;
    }

    private void ProcesarPuntosControl()
    {
        int punto = jugadorX >= 4700f ? 3 : jugadorX >= 3100f ? 2 : jugadorX >= 1450f ? 1 : 0;
        if (punto <= progreso.PuntoControl)
            return;
        progreso.PuntoControl = punto;
        if (punto > 0)
        {
            partida.Cadete.Energia = Math.Min(100, partida.Cadete.Energia + 8);
            MostrarAviso($"PUNTO DE CONTROL {punto} // fragmento de energía +8");
            AudioNexus.Reproducir(EfectoAudio.Recurso);
            CrearParticulas(jugadorX, -170f, Color.FromArgb(105, 241, 236), 24);
            PedirGuardado("Punto de control alcanzado.");
        }
    }

    private void ActualizarEnemigos(float dt)
    {
        for (int i = enemigos.Count - 1; i >= 0; i--)
        {
            Enemigo enemigo = enemigos[i];
            enemigo.Fase += dt * 3f;
            enemigo.X += MathF.Sin(enemigo.Fase) * 28f * dt;
            enemigo.TemporizadorDisparo -= dt;

            if (enemigo.TemporizadorDisparo <= 0f && Math.Abs(enemigo.X - jugadorX) < 660f)
            {
                enemigo.TemporizadorDisparo = enemigo.Tipo == TipoEnemigo.Guardia ? 1.36f : 1.8f;
                float direccion = jugadorX < enemigo.X ? -1f : 1f;
                proyectiles.Add(new Proyectil(enemigo.X, -46f, direccion * 230f,
                    (jugadorOffset + 20f) * 0.2f, false, 1, 10f,
                    Color.FromArgb(239, 116, 176)));
            }

            if (Math.Abs(enemigo.X - jugadorX) < 52f && Math.Abs(jugadorOffset + AltoJugador / 2) < 66f)
                RecibirGolpe();

            if (enemigo.Vida <= 0)
            {
                enemigos.RemoveAt(i);
                progreso.EnemigosDerrotados++;
                progreso.Puntuacion += 140 + Math.Min(combo, 12) * 20;
                combo++;
                tiempoCombo = 3.8f;
                CrearParticulas(enemigo.X, -51f, Color.FromArgb(255, 174, 105), 22);
                AudioNexus.Reproducir(EfectoAudio.Mision);
                MostrarAviso(combo >= 3 ? $"RACHA x{combo}  //  +{140 + Math.Min(combo, 12) * 20}" : "SENTINELA DESACTIVADO");
            }
        }
    }

    private void ActualizarProyectiles(float dt)
    {
        for (int i = proyectiles.Count - 1; i >= 0; i--)
        {
            Proyectil p = proyectiles[i];
            p.X += p.VelocidadX * dt;
            p.Y += p.VelocidadY * dt;

            if (p.Amistoso)
            {
                for (int j = enemigos.Count - 1; j >= 0; j--)
                {
                    Enemigo enemy = enemigos[j];
                    if (Math.Abs(enemy.X - p.X) < p.Radio + 20f && Math.Abs(-49f - p.Y) < p.Radio + 37f)
                    {
                        enemy.Vida -= p.Danio;
                        CrearParticulas(p.X, p.Y, p.Color, 7);
                        proyectiles.RemoveAt(i);
                        goto SiguienteProyectil;
                    }
                }

                if (modo == ModoAventura.Jefe && Math.Abs(XJefe - p.X) < 130f && Math.Abs(-151f - p.Y) < 180f)
                {
                    energiaJefe = Math.Max(0, energiaJefe - p.Danio);
                    progreso.EnergiaJefe = energiaJefe;
                    sacudida = Math.Max(sacudida, p.Danio > 1 ? 8f : 3.5f);
                    CrearParticulas(p.X, p.Y, p.Color, p.Danio > 1 ? 24 : 12);
                    AudioNexus.Reproducir(EfectoAudio.Mision);
                    proyectiles.RemoveAt(i);
                    int faseJefe = energiaJefe > 28 ? 1 : energiaJefe > 14 ? 2 : 3;
                    if (faseJefe != ultimaFaseJefe)
                    {
                        ultimaFaseJefe = faseJefe;
                        MostrarAviso($"CUSTODIO // FASE {faseJefe}");
                    }
                    if (energiaJefe <= 0)
                        DerrotarJefe();
                    else if (p.Danio > 1)
                        PedirGuardado("Golpe especial contra el jefe guardado.");
                    goto SiguienteProyectil;
                }
            }
            else if (Math.Abs(p.X - jugadorX) < 34f && Math.Abs(p.Y - jugadorOffset) < 43f)
            {
                if (temporizadorGolpe <= 0f)
                    RecibirGolpe();
                proyectiles.RemoveAt(i);
                goto SiguienteProyectil;
            }

            if (p.X < camaraX - 100f || p.X > camaraX + AnchoLogico + 120f || Math.Abs(p.Y) > 850f)
                proyectiles.RemoveAt(i);

            SiguienteProyectil:;
        }
    }

    private void ActualizarJefe(float dt)
    {
        if (energiaJefe <= 0)
        {
            DerrotarJefe();
            return;
        }

        temporizadorJefe -= dt;
        float frecuencia = energiaJefe > 28 ? 1.55f : energiaJefe > 14 ? 1.08f : 0.74f;
        if (temporizadorJefe > 0f)
            return;

        temporizadorJefe = frecuencia;
        int fase = energiaJefe > 28 ? 1 : energiaJefe > 14 ? 2 : 3;
        int cantidad = fase == 1 ? 1 : fase == 2 ? 2 : 3;
        for (int i = 0; i < cantidad; i++)
        {
            float spread = (i - (cantidad - 1) / 2f) * 0.1f;
            float vx = -280f;
            proyectiles.Add(new Proyectil(XJefe - 115f, -123f + i * 36f,
                vx, spread * 200f, false, 1, fase == 3 ? 14f : 11f,
                fase == 3 ? Color.FromArgb(255, 100, 112) : Color.FromArgb(238, 122, 175)));
        }
        AudioNexus.Reproducir(EfectoAudio.Escaneo);
    }

    private void ActualizarCristales()
    {
        RectangleF jugador = ObtenerCajaJugador();
        for (int i = cristales.Count - 1; i >= 0; i--)
        {
            Cristal cristal = cristales[i];
            if (jugador.IntersectsWith(new RectangleF(cristal.X - 18f, Suelo - 76f, 36f, 48f)))
            {
                cristales.RemoveAt(i);
                progreso.Puntuacion += 90;
                partida.Cadete.Energia = Math.Min(100, partida.Cadete.Energia + 6);
                partida.Cadete.AgregarObjeto("Fragmento del Faro", "Prisma recuperado en el Valle de Cristal.");
                AudioNexus.Reproducir(EfectoAudio.Recurso);
                CrearParticulas(cristal.X, -56f, Color.FromArgb(103, 252, 238), 20);
                MostrarAviso("FRAGMENTO DEL FARO  //  +6 energía");
            }
        }
    }

    private void RecibirGolpe()
    {
        if (temporizadorGolpe > 0f || modo is not (ModoAventura.Jugando or ModoAventura.Jefe))
            return;
        temporizadorGolpe = 1.15f;
        vidas--;
        combo = 0;
        progreso.Vidas = Math.Max(1, vidas);
        sacudida = 13f;
        AudioNexus.Reproducir(EfectoAudio.Escaneo);
        CrearParticulas(jugadorX, jugadorOffset - 32f, Color.FromArgb(255, 101, 123), 18);
        MostrarAviso($"IMPACTO  //  {Math.Max(0, vidas)} vidas");

        if (vidas > 0)
            return;

        progreso.Caidas++;
        vidas = 5;
        float punto = progreso.PuntoControl switch { 0 => 0f, 1 => 1450f, 2 => 3100f, _ => 4700f };
        jugadorX = punto;
        jugadorOffset = -AltoJugador / 2;
        velocidadX = 0f;
        velocidadY = 0f;
        enSuelo = true;
        proyectiles.Clear();
        enemigos.Clear();
        RestaurarEnemigosPendientes();
        if (modo == ModoAventura.Jefe)
            modo = ModoAventura.Jugando;
        MostrarAviso("REPLIEGUE IRIS  //  vuelves al punto de control");
        PedirGuardado("Cadete replegado en un punto de control.");
    }

    private void CaerAlVacío()
    {
        progreso.Caidas++;
        vidas = Math.Max(1, vidas - 1);
        jugadorX = progreso.PuntoControl switch { 0 => 0f, 1 => 1450f, 2 => 3100f, _ => 4700f };
        jugadorOffset = -AltoJugador / 2;
        velocidadY = 0f;
        velocidadX = 0f;
        enSuelo = true;
        proyectiles.Clear();
        MostrarAviso("IRIS TE RECUPERÓ  //  revisa el salto sobre las fosas");
        PedirGuardado("Caída registrada en el punto de control.");
    }

    private void DerrotarJefe()
    {
        if (progreso.JefeDerrotado)
            return;
        progreso.JefeDerrotado = true;
        progreso.EnergiaJefe = 0;
        progreso.Puntuacion += 2500;
        proyectiles.Clear();
        CrearParticulas(XJefe, -160f, Color.FromArgb(145, 250, 234), 90);
        AudioNexus.Reproducir(EfectoAudio.Portal);
        MostrarAviso("CUSTODIO DESACTIVADO // SEÑAL RECUPERADA");
        PedirGuardado("Jefe final derrotado.");
        IniciarHistoria(HistoriaFinal, ModoAventura.Finalizado);
    }

    private void IniciarHistoria(List<TarjetaHistoria> historia, ModoAventura despues)
    {
        tarjetas = historia;
        tarjetaActual = 0;
        modoDespuesDeHistoria = despues;
        if (historia == HistoriaPrologo) modo = ModoAventura.Prologo;
        else if (historia == HistoriaInterludio) modo = ModoAventura.Interludio;
        else if (historia == HistoriaJefe) modo = ModoAventura.PresentacionJefe;
        else modo = ModoAventura.Final;
    }

    private void AvanzarHistoria()
    {
        if (tarjetas.Count == 0)
            return;
        if (tarjetaActual + 1 < tarjetas.Count)
        {
            tarjetaActual++;
            AudioNexus.Reproducir(EfectoAudio.Interfaz);
            return;
        }

        if (modo == ModoAventura.Prologo)
            progreso.PrologoCompletado = true;
        else if (modo == ModoAventura.Interludio)
            progreso.InterludioCompletado = true;
        else if (modo == ModoAventura.PresentacionJefe)
            progreso.PresentacionJefeVista = true;
        else if (modo == ModoAventura.Final)
        {
            progreso.FinalCompletado = true;
            progreso.JefeDerrotado = true;
        }

        modo = modoDespuesDeHistoria;
        tarjetas.Clear();
        if (modo is ModoAventura.Jugando or ModoAventura.Jefe)
            PedirGuardado("Secuencia completada. Progreso guardado.");
        else
        {
            PedirGuardado("Final de NEXUS guardado.");
            modo = ModoAventura.Finalizado;
        }
    }

    private void PedirGuardado(string texto)
    {
        progreso.Distancia = jugadorX;
        progreso.Vidas = Math.Clamp(vidas, 1, 5);
        progreso.EnergiaJefe = progreso.JefeDerrotado ? 0 : Math.Max(1, energiaJefe);
        progreso.Puntuacion = Math.Max(0, progreso.Puntuacion);
        progreso.Normalizar();
        MostrarAviso(texto);
        GuardarSolicitado?.Invoke(this, EventArgs.Empty);
    }

    private void MostrarAviso(string texto)
    {
        mensaje = texto;
        mensajeTiempo = 2.5f;
        Aviso?.Invoke(texto);
    }

    private void ReiniciarAventura()
    {
        vidas = 5;
        energiaJefe = 42;
        jugadorX = 0f;
        jugadorOffset = -AltoJugador / 2;
        velocidadX = 0f;
        velocidadY = 0f;
        camaraX = 0f;
        combo = 0;
        enemigos.Clear();
        proyectiles.Clear();
        cristales.Clear();
        GenerarCristales();
        siguienteAparicion = 0;
        temporizadorJefe = 0f;
        interludioActivado = false;
        presentacionJefeActivada = false;
        RestaurarEnemigosPendientes();
    }

    private void GenerarCristales()
    {
        cristales.AddRange(new[] { 720f, 1580f, 2760f, 4110f, 4510f, 5160f }
            .Where(x => x > jugadorX + 50f).Select(x => new Cristal(x)));
    }

    private static bool SobreFosa(float x) => Fosas.Any(f => x > f.Inicio && x < f.Fin);

    private RectangleF ObtenerCajaJugador() =>
        new(jugadorX - 22f, Suelo + jugadorOffset - AltoJugador / 2f, 44f, AltoJugador);

    private void CrearParticulas(float x, float y, Color color, int cantidad)
    {
        for (int i = 0; i < cantidad; i++)
        {
            float angulo = (float)(i * 2.399963 + tiempo * 1.7);
            float fuerza = 34f + (i % 7) * 16f;
            particulas.Add(new Particula(x, y,
                MathF.Cos(angulo) * fuerza,
                MathF.Sin(angulo) * fuerza - 32f,
                color, 0.35f + (i % 5) * 0.08f,
                2.3f + (i % 4)));
        }
    }

    private void DibujarMundo(Graphics g)
    {
        DibujarCielo(g);
        DibujarEstructurasLejanas(g);
        DibujarSuelo(g);
        DibujarFragmentos(g);
        DibujarEnemigos(g);
        if (modo is ModoAventura.Jefe or ModoAventura.PresentacionJefe or ModoAventura.Final or ModoAventura.Finalizado)
            DibujarJefe(g);
        DibujarProyectiles(g);
        DibujarJugador(g);
        DibujarParticulas(g);
        DibujarHUD(g);
    }

    private void DibujarCielo(Graphics g)
    {
        using LinearGradientBrush cielo = new(new Rectangle(0, 0, 1360, 760),
            Color.FromArgb(8, 15, 39), Color.FromArgb(74, 36, 83), LinearGradientMode.Vertical);
        g.FillRectangle(cielo, 0, 0, 1360, 760);

        using SolidBrush sol = new(Color.FromArgb(35, 136, 209, 215));
        g.FillEllipse(sol, 760f - camaraX * .025f, 107f, 260f, 260f);
        using Pen halo = new(Color.FromArgb(65, 132, 235, 227), 2f);
        for (int i = 0; i < 5; i++)
            g.DrawEllipse(halo, 784f - camaraX * .025f - i * 15, 130f - i * 15, 230f + i * 30, 230f + i * 30);

        for (int i = 0; i < 145; i++)
        {
            float x = (i * 173.7f - camaraX * (.03f + i % 4 * .01f)) % 1510f;
            if (x < -4f) x += 1510f;
            float y = (i * 83.3f) % 410f + 18f;
            float pulso = .6f + .4f * MathF.Sin(tiempo * (1.1f + i % 5) + i);
            using SolidBrush estrella = new(Color.FromArgb((int)(65 + pulso * 160), 190, 235, 255));
            float tam = i % 19 == 0 ? 3.1f : i % 5 == 0 ? 2f : 1.2f;
            g.FillEllipse(estrella, x, y, tam, tam);
        }

        using Pen rayos = new(Color.FromArgb(20, 173, 232, 231), 1f);
        for (int i = 0; i < 12; i++)
        {
            float x = i * 145f - camaraX * .12f % 1600f;
            g.DrawLine(rayos, x, 0, x - 155f, 455f);
        }
    }

    private void DibujarEstructurasLejanas(Graphics g)
    {
        float avanceLejano = camaraX * .19f;
        PointF[] montanas =
        {
            new(-300 - avanceLejano % 900, 468), new(80 - avanceLejano % 900, 270),
            new(285 - avanceLejano % 900, 420), new(570 - avanceLejano % 900, 228),
            new(850 - avanceLejano % 900, 428), new(1120 - avanceLejano % 900, 260),
            new(1480 - avanceLejano % 900, 465), new(1600, 610), new(-300, 610)
        };
        using SolidBrush montana = new(Color.FromArgb(50, 26, 58, 91));
        g.FillPolygon(montana, montanas);

        float ciudad = camaraX * .37f;
        for (int i = 0; i < 14; i++)
        {
            float x = i * 154f - ciudad % 170f - 85f;
            float h = 140f + (i * 71 % 145);
            PointF[] edificio = { new(x, 544 - h), new(x + 54, 544 - h - 32), new(x + 117, 544 - h), new(x + 117, 605), new(x, 605) };
            using SolidBrush sombra = new(Color.FromArgb(130, 15 + i % 3 * 4, 23, 51));
            using Pen filo = new(Color.FromArgb(45, 121, 219, 211), 1.2f);
            g.FillPolygon(sombra, edificio);
            g.DrawPolygon(filo, edificio);
            for (int ventana = 0; ventana < 4; ventana++)
            {
                float wy = 544f - h + 27 + ventana * 24;
                using SolidBrush luz = new(Color.FromArgb(70 + (i * ventana % 80), 241, 183, 111));
                g.FillRectangle(luz, x + 14 + ventana % 2 * 31, wy, 8, 13);
            }
        }

        float torreX = 1020f - camaraX * .52f;
        for (int i = -1; i <= 2; i++)
        {
            float x = torreX + i * 830f;
            if (x < -150 || x > 1530) continue;
            using SolidBrush torre = new(Color.FromArgb(180, 12, 30, 52));
            using Pen borde = new(Color.FromArgb(110, 97, 219, 225), 2f);
            PointF[] figura = { new(x + 28, 548), new(x + 42, 286), new(x + 85, 233), new(x + 128, 286), new(x + 143, 548) };
            g.FillPolygon(torre, figura);
            g.DrawPolygon(borde, figura);
            using Pen haz = new(Color.FromArgb(65, 114, 242, 233), 3f);
            g.DrawLine(haz, x + 85, 270, x + 85, 540);
            using Pen antena = new(Color.FromArgb(145, 120, 237, 226), 2f);
            g.DrawLine(antena, x + 85, 229, x + 85, 185);
            g.DrawEllipse(antena, x + 76, 176, 18, 18);
        }
    }

    private void DibujarSuelo(Graphics g)
    {
        float inicio = (float)Math.Floor(camaraX / 170f) * 170f;
        for (float mundoX = inicio; mundoX < camaraX + AnchoLogico + 170; mundoX += 170f)
        {
            if (SobreFosa(mundoX + 80f))
                continue;
            float x = mundoX - camaraX;
            using LinearGradientBrush terreno = new(new RectangleF(x, Suelo, 172, 178),
                Color.FromArgb(28, 84, 107), Color.FromArgb(8, 20, 40), LinearGradientMode.Vertical);
            g.FillRectangle(terreno, x, Suelo, 172, 178);
            using Pen borde = new(Color.FromArgb(100, 98, 237, 227), 1f);
            g.DrawLine(borde, x, Suelo, x + 170, Suelo);
            using Pen grieta = new(Color.FromArgb(24, 110, 225, 218), 1f);
            for (int j = 0; j < 5; j++)
                g.DrawLine(grieta, x + 20 + j * 37, Suelo + 28, x + 20 + j * 37, 752);
            using Pen veta = new(Color.FromArgb(34, 255, 198, 124), 1f);
            g.DrawLine(veta, x + 20, Suelo + 20 + (mundoX % 3) * 5, x + 65, Suelo + 25 + (mundoX % 3) * 5);
        }

        foreach (var fosa in Fosas)
        {
            float x = fosa.Inicio - camaraX;
            if (x > 1370 || x + fosa.Fin - fosa.Inicio < -20) continue;
            float ancho = fosa.Fin - fosa.Inicio;
            using LinearGradientBrush abismo = new(new RectangleF(x, Suelo, ancho, 180),
                Color.FromArgb(29, 16, 45), Color.FromArgb(2, 5, 17), LinearGradientMode.Vertical);
            g.FillRectangle(abismo, x, Suelo, ancho, 180);
            using Pen borde = new(Color.FromArgb(198, 242, 103, 127), 3f);
            g.DrawLine(borde, x, Suelo, x + 16, Suelo + 8);
            g.DrawLine(borde, x + ancho - 16, Suelo + 8, x + ancho, Suelo);
            for (int i = 0; i < 7; i++)
            {
                float px = x + 16 + (i * 37f) % Math.Max(1, ancho - 32);
                float py = Suelo + 45 + (i * 21f) % 102;
                using SolidBrush brasa = new(Color.FromArgb(54 + i * 13, 255, 75, 115));
                g.FillEllipse(brasa, px, py, 5 + i % 4, 5 + i % 4);
            }
        }
    }

    private void DibujarFragmentos(Graphics g)
    {
        foreach (Cristal cristal in cristales)
        {
            float x = cristal.X - camaraX;
            float y = Suelo - 60f + MathF.Sin(tiempo * 3f + x) * 6f;
            PointF[] piedra = { new(x, y - 19), new(x + 15, y - 2), new(x + 8, y + 16), new(x - 9, y + 13), new(x - 15, y - 2) };
            using SolidBrush luz = new(Color.FromArgb(30, 82, 254, 229));
            using SolidBrush cuerpo = new(Color.FromArgb(160, 51, 224, 209));
            using Pen filo = new(Color.FromArgb(224, 175, 255, 240), 2f);
            g.FillEllipse(luz, x - 23, y - 24, 46, 46);
            g.FillPolygon(cuerpo, piedra);
            g.DrawPolygon(filo, piedra);
            using Pen corte = new(Color.FromArgb(145, 235, 255, 236), 1.3f);
            g.DrawLine(corte, x, y - 16, x + 5, y + 8);
        }
    }

    private void DibujarEnemigos(Graphics g)
    {
        foreach (Enemigo enemigo in enemigos)
        {
            float x = enemigo.X - camaraX;
            if (x < -70 || x > AnchoLogico + 70) continue;
            float y = Suelo - 39 + MathF.Sin(tiempo * 4f + enemigo.Fase) * 3f;
            using SolidBrush sombra = new(Color.FromArgb(120, 0, 3, 16));
            g.FillEllipse(sombra, x - 29, Suelo - 6, 58, 12);
            if (enemigo.Tipo == TipoEnemigo.Vigilia)
                DibujarVigilia(g, x, y, enemigo);
            else
                DibujarGuardia(g, x, y, enemigo);
        }
    }

    private static void DibujarVigilia(Graphics g, float x, float y, Enemigo enemigo)
    {
        using SolidBrush aura = new(Color.FromArgb(28, 211, 112, 231));
        using SolidBrush cuerpo = new(Color.FromArgb(220, 45, 39, 86));
        using Pen filo = new(Color.FromArgb(225, 218, 141, 250), 2.4f);
        g.FillEllipse(aura, x - 33, y - 36, 66, 66);
        g.FillEllipse(cuerpo, x - 24, y - 28, 48, 54);
        g.DrawEllipse(filo, x - 24, y - 28, 48, 54);
        PointF[] ala1 = { new(x - 19, y - 12), new(x - 43, y - 26), new(x - 31, y + 3) };
        PointF[] ala2 = { new(x + 19, y - 12), new(x + 43, y - 26), new(x + 31, y + 3) };
        g.FillPolygon(cuerpo, ala1); g.DrawPolygon(filo, ala1);
        g.FillPolygon(cuerpo, ala2); g.DrawPolygon(filo, ala2);
        using SolidBrush ojo = new(Color.FromArgb(255, 255, 150, 191));
        g.FillEllipse(ojo, x - 8, y - 7, 16, 11);
        using Pen boca = new(Color.FromArgb(180, 237, 201, 255), 1.4f);
        g.DrawArc(boca, x - 10, y + 5, 20, 10, 0, 180);
        DibujarVidaEnemigo(g, x, y - 40, enemigo.Vida);
    }

    private static void DibujarGuardia(Graphics g, float x, float y, Enemigo enemigo)
    {
        using SolidBrush cuerpo = new(Color.FromArgb(215, 72, 47, 42));
        using Pen filo = new(Color.FromArgb(238, 255, 177, 105), 2.5f);
        PointF[] casco = { new(x - 23, y + 1), new(x - 18, y - 22), new(x - 8, y - 32), new(x + 12, y - 29), new(x + 26, y - 8), new(x + 20, y + 12), new(x - 15, y + 12) };
        g.FillPolygon(cuerpo, casco); g.DrawPolygon(filo, casco);
        using SolidBrush visor = new(Color.FromArgb(255, 255, 160, 80));
        g.FillEllipse(visor, x - 12, y - 13, 24, 10);
        using Pen pierna = new(Color.FromArgb(226, 168, 103, 97), 5f);
        float paso = MathF.Sin(enemigo.Fase * 2.2f) * 5f;
        g.DrawLine(pierna, x - 13, y + 7, x - 14 + paso, y + 26);
        g.DrawLine(pierna, x + 12, y + 7, x + 13 - paso, y + 26);
        DibujarVidaEnemigo(g, x, y - 42, enemigo.Vida);
    }

    private static void DibujarVidaEnemigo(Graphics g, float x, float y, int vida)
    {
        using SolidBrush baseVida = new(Color.FromArgb(140, 11, 13, 30));
        using SolidBrush vidaBrush = new(Color.FromArgb(210, 255, 132, 153));
        g.FillRectangle(baseVida, x - 19, y, 38, 4);
        g.FillRectangle(vidaBrush, x - 19, y, 19f * vida, 4);
    }

    private void DibujarJefe(Graphics g)
    {
        float x = XJefe - camaraX;
        float y = Suelo - 170f + MathF.Sin(tiempo * 1.3f) * 9f;
        float enfado = energiaJefe > 28 ? 0f : energiaJefe > 14 ? 1f : 2f;
        Color tono = enfado == 0 ? Color.FromArgb(74, 51, 100) : enfado == 1 ? Color.FromArgb(117, 46, 83) : Color.FromArgb(143, 40, 62);

        using SolidBrush sombra = new(Color.FromArgb(160, 0, 2, 14));
        g.FillEllipse(sombra, x - 128, Suelo - 33, 265, 37);
        using SolidBrush capa = new(Color.FromArgb(235, tono));
        using Pen contorno = new(Color.FromArgb(244, 214, 177, 255), 3.2f);
        PointF[] silueta =
        {
            new(x - 30, y - 76), new(x - 67, y - 114), new(x - 112, y - 108),
            new(x - 95, y - 72), new(x - 133, y - 46), new(x - 86, y - 31),
            new(x - 117, y + 42), new(x - 69, y + 26), new(x - 30, y + 83),
            new(x + 4, y + 45), new(x + 43, y + 85), new(x + 77, y + 34),
            new(x + 116, y + 48), new(x + 88, y - 20), new(x + 132, y - 51),
            new(x + 89, y - 75), new(x + 104, y - 118), new(x + 47, y - 103), new(x + 16, y - 137)
        };
        g.FillPolygon(capa, silueta); g.DrawPolygon(contorno, silueta);

        using Pen filamentos = new(Color.FromArgb(125, 229, 119, 255), 3f);
        for (int i = 0; i < 5; i++)
        {
            float sx = x - 86 + i * 42;
            float sway = MathF.Sin(tiempo * 2f + i) * 18f;
            g.DrawBezier(filamentos, sx, y + 31, sx - 44 + sway, y + 73,
                sx + 38 - sway, y + 116, sx - 21 + sway, Suelo - 12);
        }

        using SolidBrush nucleoSombra = new(Color.FromArgb(55, 0, 0, 0));
        using SolidBrush nucleo = new(Color.FromArgb(255, 244, 231, 255));
        using SolidBrush iris = new(Color.FromArgb(255, 252, 101, 154));
        using Pen irisBorde = new(Color.FromArgb(255, 255, 218, 238), 2f);
        float ojoPulso = 35f + MathF.Sin(tiempo * 6f) * 2f;
        g.FillEllipse(nucleoSombra, x - ojoPulso - 4, y - 48, ojoPulso * 2 + 8, ojoPulso * 2 + 8);
        g.FillEllipse(nucleo, x - ojoPulso, y - 52, ojoPulso * 2, ojoPulso * 2);
        g.FillEllipse(iris, x - 16, y - 45, 32, 31);
        g.DrawEllipse(irisBorde, x - 16, y - 45, 32, 31);
        using SolidBrush pupila = new(Color.FromArgb(255, 45, 24, 57));
        g.FillEllipse(pupila, x - 5, y - 41, 11, 24);
        using Pen corona = new(Color.FromArgb(180, 239, 148, 255), 2f);
        for (int i = 0; i < 8; i++)
        {
            float a = i * MathF.PI / 4f + tiempo * .18f;
            g.DrawLine(corona, x + MathF.Cos(a) * 46, y - 32 + MathF.Sin(a) * 46,
                x + MathF.Cos(a) * 63, y - 32 + MathF.Sin(a) * 63);
        }
    }

    private void DibujarProyectiles(Graphics g)
    {
        foreach (Proyectil p in proyectiles)
        {
            float x = p.X - camaraX;
            float y = Suelo + p.Y;
            using SolidBrush brillo = new(Color.FromArgb(42, p.Color));
            using SolidBrush centro = new(p.Color);
            using Pen estela = new(Color.FromArgb(150, p.Color), p.Amistoso ? 3f : 2f);
            g.FillEllipse(brillo, x - p.Radio * 2, y - p.Radio * 2, p.Radio * 4, p.Radio * 4);
            g.FillEllipse(centro, x - p.Radio, y - p.Radio, p.Radio * 2, p.Radio * 2);
            g.DrawLine(estela, x - Math.Sign(p.VelocidadX) * p.Radio * 2, y,
                x - Math.Sign(p.VelocidadX) * p.Radio * 5, y - p.VelocidadY * .025f);
        }
    }

    private void DibujarJugador(Graphics g)
    {
        float x = jugadorX - camaraX;
        float y = Suelo + jugadorOffset;
        float parpadeo = temporizadorGolpe > 0f && ((int)(tiempo * 17) % 2 == 0) ? .32f : 1f;
        GraphicsState state = g.Save();
        if (!miraDerecha)
        {
            g.TranslateTransform(x * 2f, 0f);
            g.ScaleTransform(-1f, 1f);
        }

        using SolidBrush sombra = new(Color.FromArgb(135, 0, 3, 17));
        g.FillEllipse(sombra, x - 31, Suelo - 8, 62, 14);
        float corrida = enSuelo ? MathF.Sin(tiempo * 15f) * Math.Min(5f, Math.Abs(velocidadX) / 50f) : 0f;
        using Pen pierna = new(Color.FromArgb((int)(230 * parpadeo), 21, 52, 71), 9f);
        g.DrawLine(pierna, x - 9, y + 12, x - 14 + corrida, y + 36);
        g.DrawLine(pierna, x + 9, y + 12, x + 15 - corrida, y + 36);
        using SolidBrush bota = new(Color.FromArgb((int)(255 * parpadeo), 236, 167, 89));
        g.FillEllipse(bota, x - 24 + corrida, y + 31, 22, 9);
        g.FillEllipse(bota, x + 3 - corrida, y + 31, 22, 9);

        using LinearGradientBrush traje = new(new RectangleF(x - 25, y - 38, 51, 57),
            Color.FromArgb((int)(255 * parpadeo), 74, 212, 211),
            Color.FromArgb((int)(255 * parpadeo), 23, 81, 111), LinearGradientMode.Vertical);
        using Pen contorno = new(Color.FromArgb((int)(255 * parpadeo), 196, 255, 245), 3f);
        RectangleF torso = new(x - 25, y - 36, 51, 55);
        g.FillRoundedRectangle(traje, torso, 18f);
        g.DrawRoundedRectangle(contorno, torso, 18f);

        using SolidBrush hombrera = new(Color.FromArgb((int)(245 * parpadeo), 239, 180, 93));
        g.FillEllipse(hombrera, x - 31, y - 22, 19, 20);
        g.FillEllipse(hombrera, x + 12, y - 22, 19, 20);
        using Pen brazo = new(Color.FromArgb((int)(235 * parpadeo), 138, 231, 220), 8f);
        g.DrawLine(brazo, x + 17, y - 13, x + 31, y - 5);
        using SolidBrush pistola = new(Color.FromArgb((int)(255 * parpadeo), 205, 229, 223));
        g.FillRectangle(pistola, x + 24, y - 13, 23, 11);
        using SolidBrush visor = new(Color.FromArgb((int)(255 * parpadeo), 8, 32, 57));
        using Pen cascoBorde = new(Color.FromArgb((int)(255 * parpadeo), 217, 255, 245), 3f);
        using SolidBrush casco = new(Color.FromArgb((int)(252 * parpadeo), 233, 242, 226));
        g.FillEllipse(casco, x - 24, y - 69, 49, 43);
        g.DrawEllipse(cascoBorde, x - 24, y - 69, 49, 43);
        g.FillEllipse(visor, x - 16, y - 57, 34, 17);
        using SolidBrush ojo = new(Color.FromArgb(255, 107, 252, 234));
        g.FillEllipse(ojo, x + 2, y - 53, 6, 6);
        using Pen antena = new(Color.FromArgb(255, 252, 198, 105), 2f);
        g.DrawLine(antena, x, y - 69, x + 5, y - 79);
        g.FillEllipse(hombrera, x + 1, y - 83, 8, 8);

        if (temporizadorGolpe > .85f)
        {
            using Pen escudo = new(Color.FromArgb(100, 124, 244, 237), 3f);
            g.DrawEllipse(escudo, x - 42, y - 80, 88, 120);
        }
        g.Restore(state);
    }

    private void DibujarParticulas(Graphics g)
    {
        foreach (Particula p in particulas)
        {
            float x = p.X - camaraX;
            int alpha = (int)(255 * Math.Clamp(p.Vida / p.VidaMax, 0f, 1f));
            using SolidBrush b = new(Color.FromArgb(alpha, p.Color));
            g.FillEllipse(b, x - p.Radio, Suelo + p.Y - p.Radio, p.Radio * 2, p.Radio * 2);
        }
    }

    private void DibujarHUD(Graphics g)
    {
        float shakeX = sacudida > 0f ? MathF.Sin(tiempo * 53f) * sacudida : 0f;
        GraphicsState state = g.Save();
        g.TranslateTransform(shakeX, 0f);
        using SolidBrush panel = new(Color.FromArgb(205, 5, 12, 31));
        using Pen filo = new(Color.FromArgb(100, 98, 230, 226), 1.4f);
        g.FillRoundedRectangle(panel, new RectangleF(26, 22, 385, 94), 15f);
        g.DrawRoundedRectangle(filo, new RectangleF(26, 22, 385, 94), 15f);
        using Font marca = new("Segoe UI", 15f, FontStyle.Bold);
        using Font detalle = new("Segoe UI", 9.5f, FontStyle.Bold);
        using Font fino = new("Segoe UI", 8f, FontStyle.Regular);
        using SolidBrush blanco = new(Color.FromArgb(240, 238, 249, 255));
        using SolidBrush cian = new(Color.FromArgb(250, 105, 235, 225));
        using SolidBrush oro = new(Color.FromArgb(255, 255, 203, 116));
        g.DrawString("NEXUS  /  RUTA DEL FARO", marca, blanco, 43, 33);
        g.DrawString($"CADETE  {partida.Cadete.Nombre.ToUpperInvariant()}", fino, cian, 45, 63);
        g.DrawString($"RACHA  x{Math.Max(0, combo)}     PUNTAJE  {progreso.Puntuacion:N0}", detalle, oro, 45, 83);

        DibujarPildora(g, 445, 24, 146, 42, $"VIDAS  {vidas}/5", Color.FromArgb(213, 72, 86));
        DibujarBarra(g, 445, 78, 146, 12, partida.Cadete.Energia / 100f,
            Color.FromArgb(83, 238, 213), "PULSO IRIS");

        string acto = jugadorX < 3100 ? "ACTO I  //  VALLE DE CRISTAL" :
            jugadorX < UmbralJefe ? "ACTO II  //  EL UMBRAL" : "ACTO III  //  LA ÚLTIMA SEÑAL";
        using Font actoFont = new("Segoe UI", 9.5f, FontStyle.Bold);
        SizeF medida = g.MeasureString(acto, actoFont);
        g.FillRoundedRectangle(panel, new RectangleF(1360 - medida.Width - 75, 27, medida.Width + 34, 42), 12f);
        g.DrawRoundedRectangle(filo, new RectangleF(1360 - medida.Width - 75, 27, medida.Width + 34, 42), 12f);
        g.DrawString(acto, actoFont, blanco, 1360 - medida.Width - 58, 39);

        if (modo == ModoAventura.Jefe || modo == ModoAventura.PresentacionJefe || modo == ModoAventura.Final)
        {
            DibujarBarra(g, 462, 134, 438, 15, energiaJefe / 42f,
                Color.FromArgb(231, 103, 169), "CUSTODIO DEL UMBRAL");
        }

        float avance = Math.Clamp(jugadorX / UmbralJefe, 0f, 1f);
        DibujarBarra(g, 32, 710, 1296, 7, avance, Color.FromArgb(91, 222, 222), "");
        using Font controles = new("Segoe UI", 8.2f, FontStyle.Bold);
        using SolidBrush controlColor = new(Color.FromArgb(214, 212, 230, 246));
        g.DrawString("A/D o ←/→ MOVER    ESPACIO SALTAR    J DISPARAR    K DASH    E PULSO    ESC PAUSA",
            controles, controlColor, 296, 730);

        if (mensajeTiempo > 0f && !string.IsNullOrWhiteSpace(mensaje))
        {
            using Font aviso = new("Segoe UI", 11f, FontStyle.Bold);
            SizeF tm = g.MeasureString(mensaje, aviso);
            RectangleF r = new((1360 - tm.Width - 56) / 2f, 153, tm.Width + 56, 39);
            using SolidBrush fondoAviso = new(Color.FromArgb((int)(220 * Math.Min(1f, mensajeTiempo)), 9, 22, 43));
            using Pen borde = new(Color.FromArgb(150, 108, 235, 224), 1.2f);
            g.FillRoundedRectangle(fondoAviso, r, 12f);
            g.DrawRoundedRectangle(borde, r, 12f);
            using SolidBrush texto = new(Color.FromArgb((int)(255 * Math.Min(1f, mensajeTiempo)), 237, 250, 248));
            g.DrawString(mensaje, aviso, texto, r.X + 28, r.Y + 8);
        }
        g.Restore(state);
    }

    private static void DibujarPildora(Graphics g, float x, float y, float w, float h, string texto, Color color)
    {
        using SolidBrush bg = new(Color.FromArgb(205, 7, 16, 34));
        using Pen border = new(Color.FromArgb(195, color), 1.5f);
        using Font font = new("Segoe UI", 9f, FontStyle.Bold);
        using SolidBrush ink = new(Color.FromArgb(245, 242, 247, 255));
        RectangleF rect = new(x, y, w, h);
        g.FillRoundedRectangle(bg, rect, 12f);
        g.DrawRoundedRectangle(border, rect, 12f);
        SizeF size = g.MeasureString(texto, font);
        g.DrawString(texto, font, ink, x + (w - size.Width) / 2, y + (h - size.Height) / 2);
    }

    private static void DibujarBarra(Graphics g, float x, float y, float ancho, float alto,
        float valor, Color color, string etiqueta)
    {
        using Font font = new("Segoe UI", 7.2f, FontStyle.Bold);
        using SolidBrush label = new(Color.FromArgb(232, 225, 237, 247));
        if (!string.IsNullOrWhiteSpace(etiqueta))
            g.DrawString(etiqueta, font, label, x, y - 17);
        using SolidBrush fondo = new(Color.FromArgb(195, 11, 17, 38));
        using SolidBrush relleno = new(color);
        using Pen borde = new(Color.FromArgb(130, 186, 244, 242), 1f);
        RectangleF rect = new(x, y, ancho, alto);
        g.FillRoundedRectangle(fondo, rect, alto / 2);
        RectangleF dentro = new(x + 1, y + 1, Math.Max(0, (ancho - 2) * Math.Clamp(valor, 0f, 1f)), alto - 2);
        if (dentro.Width > 1) g.FillRoundedRectangle(relleno, dentro, alto / 2);
        g.DrawRoundedRectangle(borde, rect, alto / 2);
    }

    private void DibujarCinematica(Graphics g)
    {
        using SolidBrush velo = new(Color.FromArgb(120, 0, 3, 18));
        g.FillRectangle(velo, 0, 0, 1360, 760);
        using SolidBrush banda = new(Color.FromArgb(245, 3, 8, 21));
        g.FillRectangle(banda, 0, 0, 1360, 91);
        g.FillRectangle(banda, 0, 638, 1360, 122);
        using Pen borde = new(Color.FromArgb(110, 91, 230, 228), 1f);
        g.DrawLine(borde, 0, 91, 1360, 91);
        g.DrawLine(borde, 0, 638, 1360, 638);

        if (tarjetas.Count == 0)
            return;
        TarjetaHistoria card = tarjetas[Math.Clamp(tarjetaActual, 0, tarjetas.Count - 1)];
        float ancho = 870f;
        float x = (1360f - ancho) / 2f;
        float y = 193f;
        using LinearGradientBrush fondo = new(new RectangleF(x, y, ancho, 377),
            Color.FromArgb(235, 7, 20, 42), Color.FromArgb(235, 16, 19, 47), LinearGradientMode.Vertical);
        using Pen marco = new(Color.FromArgb(210, card.Color), 2.2f);
        g.FillRoundedRectangle(fondo, new RectangleF(x, y, ancho, 377), 21f);
        g.DrawRoundedRectangle(marco, new RectangleF(x, y, ancho, 377), 21f);

        DibujarSimboloHistoria(g, x + 102, y + 112, card.Color, tarjetaActual + (int)modo * 2);
        using Font sobrelinea = new("Segoe UI", 9f, FontStyle.Bold);
        using Font titulo = new("Segoe UI", 22f, FontStyle.Bold);
        using Font emisor = new("Segoe UI", 8.5f, FontStyle.Bold);
        using Font cuerpo = new("Segoe UI", 11.2f, FontStyle.Regular);
        using SolidBrush acento = new(card.Color);
        using SolidBrush texto = new(Color.FromArgb(239, 242, 249, 255));
        using SolidBrush suave = new(Color.FromArgb(195, 178, 196, 217));
        g.DrawString($"SECUENCIA  {tarjetaActual + 1:00}/{tarjetas.Count:00}   //   NEXUS CINEMÁTICO", sobrelinea, acento, x + 54, y + 37);
        g.DrawString(card.Titulo, titulo, texto, x + 54, y + 76);
        g.DrawString(card.Emisor, emisor, acento, x + 54, y + 151);
        g.DrawString(card.Dialogo, cuerpo, texto, new RectangleF(x + 54, y + 174, 710, 66));
        using Pen divisor = new(Color.FromArgb(90, card.Color), 1f);
        g.DrawLine(divisor, x + 54, y + 252, x + ancho - 54, y + 252);
        g.DrawString(card.Respuesta, cuerpo, suave, new RectangleF(x + 54, y + 269, 710, 75));

        using Font pie = new("Segoe UI", 9f, FontStyle.Bold);
        using SolidBrush luz = new(Color.FromArgb(221, 199, 227, 242));
        string instruccion = modo == ModoAventura.Final ? "ESPACIO / ENTER / CLIC  ·  VER CIERRE" : "ESPACIO / ENTER / CLIC  ·  CONTINUAR";
        SizeF pieSize = g.MeasureString(instruccion, pie);
        g.DrawString(instruccion, pie, luz, (1360 - pieSize.Width) / 2f, 675);

        for (int i = 0; i < tarjetas.Count; i++)
        {
            using SolidBrush punto = new(i == tarjetaActual ? card.Color : Color.FromArgb(85, 153, 179, 198));
            g.FillEllipse(punto, 652 + i * 24, 711, 9, 9);
        }
    }

    private static void DibujarSimboloHistoria(Graphics g, float x, float y, Color color, int variante)
    {
        using SolidBrush sombra = new(Color.FromArgb(36, color));
        using Pen anillo = new(Color.FromArgb(147, color), 2.2f);
        g.FillEllipse(sombra, x - 55, y - 55, 110, 110);
        g.DrawEllipse(anillo, x - 44, y - 44, 88, 88);
        g.DrawEllipse(anillo, x - 30, y - 30, 60, 60);
        for (int i = 0; i < 12; i++)
        {
            float a = i * MathF.PI / 6f + variante * .15f;
            g.DrawLine(anillo, x + MathF.Cos(a) * 47, y + MathF.Sin(a) * 47,
                x + MathF.Cos(a) * 59, y + MathF.Sin(a) * 59);
        }
        using SolidBrush centro = new(Color.FromArgb(190, color));
        PointF[] cristal = { new(x, y - 20), new(x + 15, y), new(x, y + 21), new(x - 15, y) };
        g.FillPolygon(centro, cristal);
    }

    private void DibujarPausa(Graphics g)
    {
        using SolidBrush velo = new(Color.FromArgb(195, 2, 6, 21));
        g.FillRectangle(velo, 0, 0, 1360, 760);
        DibujarPanelCentral(g, "PAUSA  /  RUTA ESTABLE", "Tu progreso se conserva al volver al menú.",
            "ESC  CONTINUAR     ·     Q  VOLVER AL CENTRO NEXUS     ·     S  GUARDAR");
    }

    private void DibujarResumenFinal(Graphics g)
    {
        using SolidBrush velo = new(Color.FromArgb(226, 2, 6, 21));
        g.FillRectangle(velo, 0, 0, 1360, 760);
        using Pen halo = new(Color.FromArgb(130, 101, 243, 227), 3f);
        for (int i = 0; i < 5; i++)
            g.DrawEllipse(halo, 514 - i * 28, 108 - i * 28, 330 + i * 56, 330 + i * 56);
        DibujarPanelCentral(g, "NEXUS  /  RUTA RECUPERADA", "El final queda guardado en tu partida.",
            $"PUNTUACIÓN  {progreso.Puntuacion:N0}     CENTINELAS  {progreso.EnemigosDerrotados}     CAÍDAS  {progreso.Caidas}\nR  VOLVER A JUGAR     ·     ESC  SALIR DE LA AVENTURA");
    }

    private static void DibujarPanelCentral(Graphics g, string titulo, string bajada, string pie)
    {
        float x = 315, y = 238, w = 730, h = 286;
        using LinearGradientBrush fondo = new(new RectangleF(x, y, w, h),
            Color.FromArgb(240, 8, 23, 48), Color.FromArgb(240, 20, 21, 48), LinearGradientMode.Vertical);
        using Pen marco = new(Color.FromArgb(188, 95, 230, 223), 2f);
        g.FillRoundedRectangle(fondo, new RectangleF(x, y, w, h), 22f);
        g.DrawRoundedRectangle(marco, new RectangleF(x, y, w, h), 22f);
        using Font fTitulo = new("Segoe UI", 23f, FontStyle.Bold);
        using Font fBajada = new("Segoe UI", 11f, FontStyle.Regular);
        using Font fPie = new("Segoe UI", 9f, FontStyle.Bold);
        using SolidBrush blanco = new(Color.FromArgb(245, 239, 248, 255));
        using SolidBrush cian = new(Color.FromArgb(255, 110, 235, 222));
        using StringFormat centrado = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(titulo, fTitulo, blanco, new RectangleF(x + 32, y + 47, w - 64, 48), centrado);
        g.DrawString(bajada, fBajada, cian, new RectangleF(x + 45, y + 111, w - 90, 34), centrado);
        g.DrawString(pie, fPie, blanco, new RectangleF(x + 38, y + 163, w - 76, 91), centrado);
    }

    protected override bool IsInputKey(Keys keyData) => true;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            temporizador.Dispose();
        base.Dispose(disposing);
    }

    private enum ModoAventura { Prologo, Jugando, Interludio, PresentacionJefe, Jefe, Final, Finalizado, Pausa }
    private enum TipoEnemigo { Vigilia, Guardia }
    private sealed record TarjetaHistoria(string Titulo, string Emisor, string Dialogo, string Respuesta, Color Color);
    private sealed class Enemigo(float x, TipoEnemigo tipo)
    {
        public float X = x;
        public TipoEnemigo Tipo = tipo;
        public float Fase = x * .017f;
        public float TemporizadorDisparo = 1.2f + (x % 1.6f);
        public int Vida = tipo == TipoEnemigo.Guardia ? 3 : 2;
    }
    private sealed class Proyectil(float x, float y, float velocidadX, float velocidadY,
        bool amistoso, int danio, float radio, Color color)
    {
        public float X = x, Y = y, VelocidadX = velocidadX, VelocidadY = velocidadY;
        public bool Amistoso = amistoso;
        public int Danio = danio;
        public float Radio = radio;
        public Color Color = color;
    }
    private sealed record Cristal(float X);
    private sealed class Particula(float x, float y, float vx, float vy, Color color, float vida, float radio)
    {
        public float X = x, Y = y, VX = vx, VY = vy;
        public Color Color = color;
        public float Vida = vida, VidaMax = vida, Radio = radio;
    }
}

