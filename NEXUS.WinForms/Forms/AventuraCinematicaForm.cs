using System.Drawing;
using System.Windows.Forms;
using NexusJuegoForms.Controls;
using NexusJuegoForms.Data;
using NexusJuegoForms.Models;

namespace NexusJuegoForms.Forms;

/// <summary>Ventana de la campaña de acción, vinculada al guardado activo.</summary>
public sealed class AventuraCinematicaForm : Form
{
    private readonly Partida partida;
    private readonly AventuraCinematicaControl aventura;
    private readonly Label estado = new();
    private Task? guardadoEnCurso;
    private bool cierreAutorizado;

    public AventuraCinematicaForm(Partida partida)
    {
        this.partida = partida ?? throw new ArgumentNullException(nameof(partida));
        aventura = new AventuraCinematicaControl(partida);

        Text = "NEXUS // RUTA DEL FARO";
        StartPosition = FormStartPosition.CenterParent;
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1050, 700);
        BackColor = Color.FromArgb(5, 12, 27);
        KeyPreview = true;

        TableLayoutPanel layout = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.FromArgb(5, 12, 27)
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        Panel barra = new()
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(8, 19, 39),
            Padding = new Padding(18, 8, 18, 8)
        };

        Label titulo = new()
        {
            Text = "NEXUS  /  RUTA DEL FARO",
            Dock = DockStyle.Left,
            Width = 300,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(126, 240, 230),
            Font = new Font("Segoe UI", 12, FontStyle.Bold)
        };
        estado.Text = "Aventura lista. Pulsa el escenario para continuar la historia.";
        estado.Dock = DockStyle.Fill;
        estado.TextAlign = ContentAlignment.MiddleLeft;
        estado.ForeColor = Color.FromArgb(189, 207, 224);
        estado.Font = new Font("Segoe UI", 9, FontStyle.Regular);

        FlowLayoutPanel acciones = new()
        {
            Dock = DockStyle.Right,
            Width = 304,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false
        };
        Button volver = CrearBoton("VOLVER AL PUENTE", Color.FromArgb(75, 205, 204));
        volver.Click += (_, _) => Close();
        Button guardar = CrearBoton("GUARDAR", Color.FromArgb(255, 204, 120));
        guardar.Click += async (_, _) => await GuardarAsync();
        acciones.Controls.Add(volver);
        acciones.Controls.Add(guardar);

        barra.Controls.Add(estado);
        barra.Controls.Add(acciones);
        barra.Controls.Add(titulo);
        aventura.Dock = DockStyle.Fill;

        layout.Controls.Add(barra, 0, 0);
        layout.Controls.Add(aventura, 0, 1);
        Controls.Add(layout);

        aventura.GuardarSolicitado += async (_, _) => await GuardarAsync();
        aventura.Aviso += mensaje => estado.Text = mensaje;
        aventura.SolicitarCerrar += async () =>
        {
            await GuardarAsync();
            Close();
        };

        KeyDown += (_, e) =>
        {
            aventura.PresionarTecla(e.KeyCode);
            if (e.KeyCode is Keys.Space or Keys.Enter or Keys.Up or Keys.Down or Keys.Left or Keys.Right or
                Keys.Escape or Keys.J or Keys.K or Keys.L or Keys.X or Keys.E or Keys.R or Keys.W or
                Keys.A or Keys.S or Keys.D or Keys.Q or Keys.ShiftKey)
                e.SuppressKeyPress = true;
        };
        KeyUp += (_, e) => aventura.SoltarTecla(e.KeyCode);
        FormClosing += AlCerrar;
        FormClosed += (_, _) => aventura.Detener();
        Shown += (_, _) => aventura.Focus();
    }

    private async void AlCerrar(object? sender, FormClosingEventArgs e)
    {
        if (cierreAutorizado)
            return;
        e.Cancel = true;
        await GuardarAsync();
        cierreAutorizado = true;
        Close();
    }

    private Task GuardarAsync()
    {
        if (guardadoEnCurso != null)
            return guardadoEnCurso;
        guardadoEnCurso = GuardarCoreAsync();
        return guardadoEnCurso;
    }

    private async Task GuardarCoreAsync()
    {
        await Task.Yield();
        try
        {
            partida.Normalizar();
            GuardadoLocal.Guardar(partida);
            if (SqlServerRepository.EstaConfigurado)
            {
                await new SqlServerRepository().GuardarAsync(partida);
                estado.Text = $"Partida guardada localmente y en SQL Server · ranura {partida.NumeroRanura}.";
            }
            else
                estado.Text = $"Partida guardada localmente · ranura {partida.NumeroRanura}. SQL Server no está configurado en este equipo.";
        }
        catch (Exception ex)
        {
            estado.Text = "Guardado local conservado; SQL Server no respondió: " + ex.Message;
        }
        finally
        {
            guardadoEnCurso = null;
        }
    }

    private static Button CrearBoton(string texto, Color acento)
    {
        Button boton = new()
        {
            Text = texto,
            Width = texto == "GUARDAR" ? 100 : 168,
            Height = 38,
            Margin = new Padding(5, 1, 0, 1),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(16, 34, 57),
            ForeColor = Color.FromArgb(238, 248, 252),
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        boton.FlatAppearance.BorderColor = acento;
        boton.FlatAppearance.BorderSize = 1;
        boton.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 58, 78);
        return boton;
    }
}

