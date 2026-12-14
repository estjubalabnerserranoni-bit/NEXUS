using System.Text.Json;
using NexusJuegoForms.Models;

namespace NexusJuegoForms.Data;

public static class GuardadoLocal
{
    public const int CantidadRanuras = 3;

    private static readonly string Carpeta = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NEXUS");

    private static readonly JsonSerializerOptions Opciones = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private static string ObtenerRuta(int ranura, string? carpetaAlternativa = null)
    {
        ValidarRanura(ranura);
        string carpeta = string.IsNullOrWhiteSpace(carpetaAlternativa) ? Carpeta : carpetaAlternativa;
        return Path.Combine(carpeta, $"partida-{ranura}.json");
    }

    private static void ValidarRanura(int ranura)
    {
        if (ranura < 1 || ranura > CantidadRanuras)
            throw new ArgumentOutOfRangeException(nameof(ranura), "La ranura debe estar entre 1 y 3.");
    }

    public static bool ExistePartida(int ranura, string? carpetaAlternativa = null) =>
        File.Exists(ObtenerRuta(ranura, carpetaAlternativa));

    public static bool Eliminar(int ranura, string? carpetaAlternativa = null)
    {
        string ruta = ObtenerRuta(ranura, carpetaAlternativa);
        if (!File.Exists(ruta))
            return false;

        File.Delete(ruta);
        return true;
    }

    public static void Guardar(Partida partida, string? carpetaAlternativa = null)
    {
        ArgumentNullException.ThrowIfNull(partida);
        string ruta = ObtenerRuta(partida.NumeroRanura, carpetaAlternativa);
        Directory.CreateDirectory(Path.GetDirectoryName(ruta)!);

        string temporal = ruta + ".tmp";
        string contenido = JsonSerializer.Serialize(partida, Opciones);

        File.WriteAllText(temporal, contenido);
        File.Move(temporal, ruta, true);
    }

    public static Partida? Cargar(int ranura, string? carpetaAlternativa = null)
    {
        string ruta = ObtenerRuta(ranura, carpetaAlternativa);
        if (!File.Exists(ruta))
            return null;

        string contenido = File.ReadAllText(ruta);
        Partida? partida = JsonSerializer.Deserialize<Partida>(contenido, Opciones);

        if (partida == null || partida.Cadete == null)
            throw new InvalidDataException("El archivo de la partida está incompleto.");

        partida.NumeroRanura = ranura;
        partida.Normalizar();

        if (partida.Cadete.Energia is < 0 or > 100 ||
            partida.Cadete.Estabilidad is < 0 or > 100 ||
            string.IsNullOrWhiteSpace(partida.Cadete.Nombre) ||
            partida.ProgresoAlfa.Posicion is < 0 or > 8 ||
            partida.ProgresoBeta.Posicion is < 0 or > 8)
        {
            throw new InvalidDataException("Los datos guardados no son válidos.");
        }

        return partida;
    }

    public static string ObtenerDescripcionRanura(int ranura, string? carpetaAlternativa = null)
    {
        Partida? partida = Cargar(ranura, carpetaAlternativa);

        if (partida == null)
            return $"Ranura {ranura} — Vacía";

        string estado = partida.CampanaCompletada
            ? "Campaña completada"
            : partida.MisionActual.Codigo + " — " + partida.MisionActual.Nombre;

        return $"Ranura {ranura} — {partida.Cadete.Nombre} — {estado}";
    }
}

