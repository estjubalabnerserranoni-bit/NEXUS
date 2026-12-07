using System.Media;

namespace NexusJuegoForms.Audio;

public enum EfectoAudio
{
    Interfaz,
    Viaje,
    Escaneo,
    Recarga,
    Portal,
    Mision,
    Recurso
}

/// <summary>Reproduce banda ambiental y efectos WAV incluidos con NEXUS.</summary>
internal static class AudioNexus
{
    private static readonly Dictionary<EfectoAudio, SoundPlayer?> Efectos = new();
    private static SoundPlayer? ambiente;
    private static bool inicializado;
    private static bool activo = true;

    public static bool Activo => activo;

    public static void Inicializar()
    {
        if (inicializado)
            return;

        inicializado = true;
        string carpeta = Path.Combine(AppContext.BaseDirectory, "Assets", "Audio");
        ambiente = Cargar(Path.Combine(carpeta, "ambiente.wav"));
        Efectos[EfectoAudio.Interfaz] = Cargar(Path.Combine(carpeta, "interfaz.wav"));
        Efectos[EfectoAudio.Viaje] = Cargar(Path.Combine(carpeta, "viaje.wav"));
        Efectos[EfectoAudio.Escaneo] = Cargar(Path.Combine(carpeta, "escaneo.wav"));
        Efectos[EfectoAudio.Recarga] = Cargar(Path.Combine(carpeta, "recarga.wav"));
        Efectos[EfectoAudio.Portal] = Cargar(Path.Combine(carpeta, "portal.wav"));
        Efectos[EfectoAudio.Mision] = Cargar(Path.Combine(carpeta, "mision.wav"));
        Efectos[EfectoAudio.Recurso] = Cargar(Path.Combine(carpeta, "recurso.wav"));

        if (activo)
            ambiente?.PlayLooping();
    }

    public static bool Alternar()
    {
        Inicializar();
        activo = !activo;
        if (activo)
        {
            ambiente?.PlayLooping();
        }
        else
        {
            ambiente?.Stop();
            foreach (SoundPlayer? efecto in Efectos.Values)
                efecto?.Stop();
        }

        return activo;
    }

    public static void Reproducir(EfectoAudio efecto)
    {
        if (!activo)
            return;

        Inicializar();
        if (Efectos.TryGetValue(efecto, out SoundPlayer? reproductor))
        {
            try { reproductor?.Play(); }
            catch (InvalidOperationException) { }
        }
    }

    public static void Liberar()
    {
        ambiente?.Stop();
        ambiente?.Dispose();
        foreach (SoundPlayer? efecto in Efectos.Values)
        {
            efecto?.Stop();
            efecto?.Dispose();
        }
        Efectos.Clear();
        inicializado = false;
    }

    private static SoundPlayer? Cargar(string ruta)
    {
        if (!File.Exists(ruta))
            return null;

        try
        {
            SoundPlayer reproductor = new(ruta);
            reproductor.Load();
            return reproductor;
        }
        catch (InvalidOperationException)
        {
            return null;
        }
        catch (System.IO.IOException)
        {
            return null;
        }
    }
}
