# Operación IRIS — NEXUS Distributed

## Propósito

`NEXUS.Iris` añade una consola cliente y una consola servidor que intercambian comandos mediante TCP en una red local. El servidor aplica las reglas existentes de `NEXUS.Core`, en particular `JuegoService`, `Partida`, `Explorador` y `Mision`. No crea una segunda lógica de juego.

La sesión puede procesar varias operaciones; `DESCONECTAR` cierra al cliente y deja el servidor disponible para otra conexión. El estado vive en memoria durante el proceso del servidor y no se guarda automáticamente en SQL Server.

## Arquitectura del intercambio

```mermaid
sequenceDiagram
    participant A as NEXUS A, cliente
    participant TCP as TCP, JSON por línea
    participant B as NEXUS B, servidor
    participant S as JuegoService
    A->>TCP: {"command":"ESTADO"}\n
    TCP->>B: línea JSON UTF-8
    B->>S: procesar comando
    S-->>B: ResultadoAccion y estado
    B-->>TCP: IrisResponse como JSON\n
    TCP-->>A: mensaje y estado de NEXUS
    A->>TCP: {"command":"DESCONECTAR"}\n
    TCP->>B: solicitud de cierre
    B-->>A: confirmación de desconexión
```

Cada solicitud contiene el texto del comando. La respuesta incluye `Success`, `Message`, `State` y, cuando corresponde, `Disconnect`. El encuadre usa una línea por mensaje; JSON permite enviar nombres y texto sin dividir manualmente cada campo.

## Iniciar las dos consolas

Requisitos: Windows con .NET 10 SDK y ambas computadoras en la misma red local.

1. En la computadora B, clona NEXUS y abre PowerShell en la carpeta raíz.
2. Consulta la dirección IPv4 de B con `ipconfig`. Usa la dirección privada de la tarjeta conectada al laboratorio.
3. Permite tráfico TCP entrante al puerto 5050 en el firewall de B, de acuerdo con las reglas del laboratorio.
4. Inicia el servidor:

   ```powershell
   dotnet run --project NEXUS.Iris -- servidor 0.0.0.0 5050
   ```

5. En la computadora A, clona la misma revisión y ejecuta el cliente, sustituyendo la IP:

   ```powershell
   dotnet run --project NEXUS.Iris -- cliente 192.168.1.20 5050
   ```

6. En A, escribe `AYUDA`, después prueba `ESTADO`, `MAPA`, `MISIONES` y comandos de juego.
7. Escribe `DESCONECTAR` para finalizar la sesión. El proceso servidor queda escuchando.

Si ambos programas se ejecutan en una sola computadora para una práctica local, usa dos terminales y `127.0.0.1` como IP del cliente. Esa prueba local no demuestra una conexión entre dos computadoras.

## Comandos disponibles

| Comando | Efecto |
|---|---|
| `AYUDA` | Muestra los comandos y rangos válidos. |
| `ESTADO` | Informa cadete, realidad, sector, energía, estabilidad, nivel y misión actual. |
| `MAPA` | Imprime la matriz 3×3 con `B` base, `R` recurso, `!` anomalía, `·` sector y `@` cadete. |
| `MISIONES` | Lista la campaña y el estado de cada misión. |
| `INVENTARIO` | Consulta los objetos disponibles. |
| `VIAJAR 1` | Intenta viajar al sector indicado, numerado de 0 a 8. Las reglas de adyacencia y energía se validan en `JuegoService`. |
| `ESCANEAR 60` | Analiza la anomalía actual con una frecuencia de 40 a 100. |
| `RECARGAR` | Recarga en la base. |
| `PURGAR` | Estabiliza el núcleo en la base. |
| `PORTAL` | Cambia a la realidad objetivo de la misión desde la base. |
| `SIGUIENTE` | Activa la siguiente misión si se cumplieron los objetivos. |
| `USAR Celda de energía` | Usa un objeto del inventario. |
| `DESCONECTAR` | Cierra la conexión del cliente. |

El comando viaja como texto dentro de JSON. C# lo divide en nombre y argumento, valida los datos y llama a los métodos del servicio. Un comando inválido recibe una respuesta legible; no se ejecuta texto SQL ni código arbitrario.

## Alcance de esta versión

- El servidor escucha en la interfaz de red indicada y acepta clientes de uno en uno.
- Las conexiones comparten la partida en memoria del servidor. El servidor debe reiniciarse para volver a una partida nueva.
- La actividad demuestra mensajes, respuestas, comandos de misión, sesión activa y desconexión.
- La persistencia del juego de escritorio está en `SqlServerRepository` y `GuardadoLocal`; la consola distribuida no llama aún a esos repositorios.
- El proyecto y el protocolo están implementados en el código. La prueba entre dos equipos, la regla de firewall del laboratorio y las capturas reales quedan por ejecutar en el laboratorio.

## Evidencia que debe capturarse durante la demostración

Toma capturas reales con la fecha y hora del sistema visibles y con ambas consolas en pantalla cuando sea posible:

1. B mostrando el servidor en escucha y A conectándose desde otra computadora.
2. A enviando un comando y B registrando la recepción.
3. A consultando y recibiendo `ESTADO` y `MAPA`.
4. Varias operaciones en la misma conexión, por ejemplo `VIAJAR`, `ESCANEAR` y `MISIONES`.
5. La respuesta de `DESCONECTAR` y el servidor todavía escuchando.
6. El fragmento de código `CommandProcessor` y la llamada a `JuegoService`.

No incluyas una captura local de dos terminales como evidencia de dos computadoras. La carpeta [evidencias](evidencias/README.md) enumera las demás pruebas pendientes de laboratorio.
