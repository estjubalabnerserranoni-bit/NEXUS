using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using NexusIris.Protocol;
using NexusIris.Services;

namespace NexusIris;

internal static class Program
{
    private static async Task<int> Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        if (args.Length == 0 || args[0].Equals("ayuda", StringComparison.OrdinalIgnoreCase) ||
            args[0].Equals("help", StringComparison.OrdinalIgnoreCase))
        {
            MostrarAyuda();
            return 0;
        }

        if (args.Length < 3 || !int.TryParse(args[2], out int port) || port is < 1 or > 65535)
        {
            MostrarAyuda();
            return 2;
        }

        try
        {
            return args[0].ToLowerInvariant() switch
            {
                "servidor" => await EjecutarServidorAsync(args[1], port),
                "cliente" => await EjecutarClienteAsync(args[1], port),
                _ => MostrarUsoIncorrecto()
            };
        }
        catch (SocketException error)
        {
            Console.Error.WriteLine($"Error de red: {error.Message}");
            return 1;
        }
        catch (IOException error)
        {
            Console.Error.WriteLine($"La sesión terminó por un error de comunicación: {error.Message}");
            return 1;
        }
    }

    private static async Task<int> EjecutarServidorAsync(string host, int port)
    {
        IPAddress direccion = host is "*" or "0.0.0.0"
            ? IPAddress.Any
            : IPAddress.Parse(host);
        using TcpListener listener = new(direccion, port);
        using CancellationTokenSource cancelacion = new();
        Console.CancelKeyPress += (_, evento) =>
        {
            evento.Cancel = true;
            cancelacion.Cancel();
            listener.Stop();
        };

        listener.Start();
        Console.WriteLine($"NEXUS IRIS escucha en {direccion}:{port}.");
        Console.WriteLine("Conecta el cliente desde la otra computadora. Ctrl+C detiene el servidor.");
        CommandProcessor procesador = new(CommandProcessor.CrearSesion());

        try
        {
            while (!cancelacion.IsCancellationRequested)
            {
                TcpClient cliente = await listener.AcceptTcpClientAsync(cancelacion.Token);
                _ = AtenderClienteAsync(cliente, procesador, cancelacion.Token);
            }
        }
        catch (OperationCanceledException) { }
        catch (SocketException) when (cancelacion.IsCancellationRequested) { }

        return 0;
    }

    private static async Task AtenderClienteAsync(
        TcpClient cliente, CommandProcessor procesador, CancellationToken cancellationToken)
    {
        string remoto = cliente.Client.RemoteEndPoint?.ToString() ?? "cliente desconocido";
        Console.WriteLine($"Conexión establecida: {remoto}");

        try
        {
            using (cliente)
            await using (NetworkStream stream = cliente.GetStream())
            using (StreamReader reader = new(stream, Encoding.UTF8, leaveOpen: true))
            await using (StreamWriter writer = new(stream, new UTF8Encoding(false), leaveOpen: true)
            {
                AutoFlush = true
            })
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    string? linea = await reader.ReadLineAsync(cancellationToken);
                    if (linea == null)
                        break;

                    IrisResponse respuesta;
                    try
                    {
                        IrisRequest? solicitud = JsonSerializer.Deserialize<IrisRequest>(linea);
                        respuesta = procesador.Process(solicitud?.Command);
                    }
                    catch (JsonException)
                    {
                        respuesta = new IrisResponse
                        {
                            Success = false,
                            Message = "Mensaje JSON inválido. Envía un objeto con la propiedad Command.",
                            State = ""
                        };
                    }

                    await writer.WriteLineAsync(JsonSerializer.Serialize(respuesta));
                    Console.WriteLine($"{remoto}: {respuesta.Message.Replace(Environment.NewLine, " / ")}");
                    if (respuesta.Disconnect)
                        break;
                }
            }
        }
        catch (IOException error)
        {
            Console.WriteLine($"Conexión con {remoto} interrumpida: {error.Message}");
        }
        catch (OperationCanceledException) { }
        finally
        {
            Console.WriteLine($"Sesión finalizada: {remoto}");
        }
    }

    private static async Task<int> EjecutarClienteAsync(string host, int port)
    {
        using TcpClient cliente = new();
        await cliente.ConnectAsync(host, port);
        await using NetworkStream stream = cliente.GetStream();
        using StreamReader reader = new(stream, Encoding.UTF8, leaveOpen: true);
        await using StreamWriter writer = new(stream, new UTF8Encoding(false), leaveOpen: true)
        {
            AutoFlush = true
        };

        Console.WriteLine($"Conectado a NEXUS B en {host}:{port}. Escribe AYUDA para ver comandos.");
        Console.WriteLine("La sesión se mantiene abierta hasta que envíes DESCONECTAR.");

        while (true)
        {
            Console.Write("NEXUS A > ");
            string? comando = Console.ReadLine();
            if (comando == null)
                comando = "DESCONECTAR";

            IrisRequest solicitud = new() { Command = comando };
            await writer.WriteLineAsync(JsonSerializer.Serialize(solicitud));
            string? linea = await reader.ReadLineAsync();
            if (linea == null)
            {
                Console.WriteLine("El servidor cerró la conexión.");
                break;
            }

            IrisResponse? respuesta = JsonSerializer.Deserialize<IrisResponse>(linea);
            if (respuesta == null)
            {
                Console.WriteLine("Respuesta inválida del servidor.");
                continue;
            }

            Console.WriteLine(respuesta.Message);
            if (!string.IsNullOrWhiteSpace(respuesta.State))
                Console.WriteLine("ESTADO | " + respuesta.State);
            if (respuesta.Disconnect)
                break;
        }

        return 0;
    }

    private static int MostrarUsoIncorrecto()
    {
        MostrarAyuda();
        return 2;
    }

    private static void MostrarAyuda()
    {
        Console.WriteLine("NEXUS IRIS DISTRIBUTED");
        Console.WriteLine("Servidor: dotnet run --project NEXUS.Iris -- servidor 0.0.0.0 5050");
        Console.WriteLine("Cliente:  dotnet run --project NEXUS.Iris -- cliente <IP-servidor> 5050");
        Console.WriteLine("Comando DESCONECTAR cierra una sesión sin detener el servidor.");
    }
}
