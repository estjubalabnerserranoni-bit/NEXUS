using System.Globalization;
using System.Text;
using NexusJuegoForms.Models;
using NexusJuegoForms.Services;
using NexusIris.Protocol;

namespace NexusIris.Services;

public sealed class CommandProcessor
{
    private readonly JuegoService juego;

    public CommandProcessor(JuegoService juego)
    {
        this.juego = juego ?? throw new ArgumentNullException(nameof(juego));
    }

    public IrisResponse Process(string? commandLine)
    {
        string line = (commandLine ?? "").Trim();
        int separator = line.IndexOf(' ');
        string command = (separator < 0 ? line : line[..separator]).ToUpperInvariant();
        string argument = separator < 0 ? "" : line[(separator + 1)..].Trim();

        if (command.Length == 0)
            return Reply(false, "Escribe un comando. Usa AYUDA para ver las opciones.");

        if (command == "DESCONECTAR")
        {
            IrisResponse response = Reply(true, "Sesión IRIS cerrada. Hasta pronto.");
            response.Disconnect = true;
            return response;
        }

        string message;
        bool success;
        switch (command)
        {
            case "AYUDA":
                message = "Comandos: ESTADO, MAPA, MISIONES, INVENTARIO, VIAJAR <0-8>, " +
                          "ESCANEAR <40-100>, RECARGAR, PURGAR, PORTAL, SIGUIENTE, " +
                          "USAR <objeto>, DESCONECTAR. Los sectores se numeran de 0 a 8.";
                success = true;
                break;
            case "ESTADO":
                message = ResumenEstado();
                success = true;
                break;
            case "MAPA":
                message = DibujarMapa();
                success = true;
                break;
            case "MISIONES":
                message = string.Join(Environment.NewLine,
                    juego.Partida.Misiones
                        .Select(mision => $"{mision.Codigo} | {mision.Nombre} | {mision.Estado}")
                        .OrderBy(linea => linea, StringComparer.Ordinal));
                success = true;
                break;
            case "INVENTARIO":
                message = juego.Cadete.Inventario.Count == 0
                    ? "El inventario está vacío."
                    : string.Join(Environment.NewLine,
                        juego.Cadete.Inventario
                            .Where(objeto => objeto.Cantidad > 0)
                            .Select(objeto => $"{objeto.Nombre} x{objeto.Cantidad}: {objeto.Descripcion}"));
                success = true;
                break;
            case "VIAJAR":
                message = int.TryParse(argument, NumberStyles.Integer, CultureInfo.InvariantCulture, out int sector)
                    ? juego.Viajar(sector).Mensaje
                    : "Indica un sector numérico de 0 a 8. Ejemplo: VIAJAR 1.";
                success = int.TryParse(argument, NumberStyles.Integer, CultureInfo.InvariantCulture, out sector);
                break;
            case "ESCANEAR":
                message = int.TryParse(argument, NumberStyles.Integer, CultureInfo.InvariantCulture, out int frecuencia)
                    ? juego.Escanear(frecuencia).Mensaje
                    : "Indica una frecuencia entre 40 y 100. Ejemplo: ESCANEAR 60.";
                success = int.TryParse(argument, NumberStyles.Integer, CultureInfo.InvariantCulture, out frecuencia);
                break;
            case "RECARGAR":
                return Reply(juego.Recargar());
            case "PURGAR":
                return Reply(juego.PurgarNucleo());
            case "PORTAL":
                return Reply(juego.CambiarRealidad());
            case "SIGUIENTE":
                return Reply(juego.AvanzarMision());
            case "USAR":
                return string.IsNullOrWhiteSpace(argument)
                    ? Reply(false, "Indica el nombre del objeto. Ejemplo: USAR Celda de energía.")
                    : Reply(juego.UsarObjeto(argument));
            default:
                return Reply(false, $"Comando desconocido: {command}. Escribe AYUDA para ver las opciones.");
        }

        return Reply(success, message);
    }

    private IrisResponse Reply(ResultadoAccion resultado) => Reply(resultado.Exito, resultado.Mensaje);

    private IrisResponse Reply(bool success, string message) => new()
    {
        Success = success,
        Message = message,
        State = ResumenEstado()
    };

    private string ResumenEstado()
    {
        string mision = juego.MisionActual is Mision actual
            ? $"{actual.Codigo} - {actual.Nombre} ({actual.Estado})"
            : "Campaña completada";
        return $"{juego.Cadete.Nombre} | Realidad {juego.Cadete.RealidadActual} | " +
               $"Sector {juego.Partida.PosicionActual} | Energía {juego.Cadete.Energia}% | " +
               $"Estabilidad {juego.Cadete.Estabilidad}% | Nivel {juego.Cadete.NivelAcceso} | {mision}";
    }

    private string DibujarMapa()
    {
        ZonaInfo[] mapa = juego.MapaActual;
        StringBuilder salida = new();
        salida.AppendLine($"NEXUS // REALIDAD {juego.Cadete.RealidadActual}");
        salida.AppendLine(" @ = cadete   B = base   R = recurso   ! = anomalía   · = sector");

        for (int fila = 0; fila < 3; fila++)
        {
            for (int columna = 0; columna < 3; columna++)
            {
                int sector = fila * 3 + columna;
                char simbolo = sector == juego.Partida.PosicionActual ? '@' : mapa[sector].Tipo switch
                {
                    TipoZona.Base => 'B',
                    TipoZona.Recurso => 'R',
                    TipoZona.Anomalia => '!',
                    _ => '·'
                };
                salida.Append('[').Append(simbolo).Append(']');
            }
            salida.AppendLine();
        }

        salida.Append("Sector actual: ").Append(juego.Partida.PosicionActual)
            .Append("  Coordenadas: [")
            .Append(juego.Partida.PosicionActual / 3 + 1).Append(',')
            .Append(juego.Partida.PosicionActual % 3 + 1).Append(']');
        return salida.ToString();
    }

    public static JuegoService CrearSesion()
    {
        Partida partida = new()
        {
            NumeroRanura = 1,
            Cadete = new Explorador { Nombre = "Cadete IRIS", RealidadActual = "Alfa" },
            Misiones = CampanaService.CrearCampana()
        };
        return new JuegoService(partida);
    }
}
