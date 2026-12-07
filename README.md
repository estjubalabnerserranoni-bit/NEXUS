# NEXUS — Exploration / Reality System

Videojuego de exploración dimensional desarrollado en C# con Windows Forms. El mapa lógico es una matriz 3×3 y se dibuja como una escena vectorial isométrica con volumen, escalable a pantallas de alta resolución. El jugador controla a un cadete que recorre realidades alternativas, investiga anomalías, recupera recursos y completa misiones con ayuda de IRIS. La banda sonora ambiental y los efectos de juego se pueden silenciar desde el menú.

## Abrir desde GitHub

**Requisitos:** Windows, SDK de .NET 10 y Visual Studio 2026 versión 18.0 o posterior para abrir la solución y usar el diseñador de Windows Forms. También se puede compilar desde consola con `dotnet` SDK 10.

El archivo `global.json` selecciona un SDK estable de la familia .NET 10 y permite avanzar a bandas de características posteriores de esa misma versión.

1. Clona este repositorio desde GitHub con **Code → Clone**, o ejecuta:
   ```powershell
   git clone https://github.com/estjubalabnerserranoni-bit/NEXUS.git
   cd NEXUS
   ```
2. Abre `NEXUS.sln` desde la raíz del repositorio.
3. Espera la restauración de paquetes NuGet.
4. Establece `NEXUS.WinForms` como proyecto de inicio.
5. Pulsa F5 para abrir el menú principal.

También puedes compilar y probar desde PowerShell:

```powershell
dotnet restore NEXUS.sln
dotnet build NEXUS.sln --configuration Release
dotnet run --project tests/NEXUS.Tests/NEXUS.Tests.csproj --configuration Release
```

NEXUS usa Windows Forms y se ejecuta en Windows. SQL Server no es obligatorio para iniciar una partida local.

## Experiencia de juego implementada

- Menú principal con portal dimensional, estética azul/cian y botones luminosos.
- Registro del cadete, selección de realidad Alfa/Beta y tres ranuras.
- Escena alienígena vectorial GDI+ con planeta, torres, agua, plataformas y rutas holográficas.
- Mapa isométrico con plataformas elevadas, perspectiva vectorial y ajuste según DPI y tamaño de ventana.
- Cadete visible con animación básica de caminata entre sectores.
- Movimiento con flechas o WASD; también se puede hacer clic en un sector vecino.
- Dos realidades con progreso separado y mapas de nueve sectores.
- Energía, estabilidad, escáner normal/crítico, recursos y núcleo dimensional.
- Campaña inicial de cinco misiones con objetivos y recompensas.
- Inventario, mensajes de IRIS y guardado automático local.
- Ambiente musical y efectos WAV para interfaz, movimiento, escaneo, portal, recursos y misiones, con control de sonido.
- Cliente y servidor de consola IRIS por TCP con sesión persistente hasta `DESCONECTAR`.
- Centro complementario MDI con paneles de estado y campaña usando una interfaz común.
- Consulta y eliminación de partidas guardadas en la computadora o en SQL Server.

## Controles

| Teclas / acción | Resultado |
|---|---|
| Flechas | Caminar a un sector vecino. |
| W, A, S, D | Caminar a un sector vecino. |
| Clic sobre un sector | Seleccionarlo y caminar si está conectado directamente. |
| Pestaña Exploración | Mapa y acciones de exploración. |
| Pestaña Misiones | Consultar objetivos y avanzar. |
| Pestaña Inventario | Revisar y usar celdas de energía. |

Cada viaje cuesta 10 puntos de energía. El escáner normal cuesta 5 y el crítico 20. El cambio entre realidades se realiza desde la base.

## Organización del repositorio

| Ruta | Responsabilidad |
|---|---|
| `NEXUS.sln` | Solución principal de Visual Studio. |
| `NEXUS.WinForms/Forms` | Menú y pantallas del juego. |
| `NEXUS.WinForms/Controls` | Menú dibujado, botones neon y escena 2D. |
| `NEXUS.Core/Models` | Cadete, partida, mapas, misiones e inventario. |
| `NEXUS.Core/Services` | Reglas del juego y campaña compartidas. |
| `NEXUS.WinForms/Data` | Guardado JSON y acceso SQL Server. |
| `NEXUS.Iris` | Cliente/servidor de consola que envía comandos a las reglas de `JuegoService`. |
| `NEXUS.Core` | Biblioteca de dominio referenciada por WinForms, IRIS y verificaciones. |
| `database` | Script de SQL Server y guía de conexión. |
| `NEXUS.WinForms/Assets/Audio` | Banda ambiental y efectos WAV del juego. |
| `tests` | Pruebas automatizadas. |
| `docs` | Diseño, arquitectura y guías. |

## Persistencia

El guardado local usa tres ranuras JSON en la carpeta de datos de usuario de Windows. La aplicación puede guardar, consultar, continuar y eliminar partidas en SQL Server mediante `SqlServerRepository`; para habilitarlo, ejecuta `database/01-esquema.sql` y configura `NEXUS_SQLSERVER_CONNECTION`. El proveedor `Microsoft.Data.SqlClient` 7.1.2 es compatible con .NET 10; el esquema T-SQL continúa en `database/01-esquema.sql`. Los pasos están en [database/README.md](database/README.md). No se publican credenciales en GitHub.

## Operación IRIS

Para ejecutar el servidor en una computadora y el cliente en otra, sigue la [guía de Operación IRIS](docs/iris-operacion.md). La sesión intercambia mensajes JSON por líneas TCP y los comandos modifican el estado a través de `JuegoService`.

## Pruebas automáticas

GitHub Actions restaura paquetes, compila los proyectos y ejecuta pruebas de las reglas del juego en Windows después de cada actualización de `main` o pull request. Consulta la pestaña **Actions** del repositorio.

## Documentación

- [Diseño del videojuego](docs/diseno-del-juego.md)
- [Estado de implementación](docs/estado-implementacion.md)
- [Arquitectura](docs/arquitectura-propuesta.md)
- [Modelo de datos SQL Server](docs/modelo-de-datos-propuestos.md)
- [Modelo de datos solicitado para H4](docs/modelo-de-datos-propuesto.md)
- [Guía para clonar y ejecutar](docs/guia-clonado-y-ejecucion.md)
- [Operación IRIS entre consolas](docs/iris-operacion.md)
- [Preparando NEXUS para POO](docs/preparando-nexus-para-poo.md)
- [Manual técnico y preparación para H3](docs/NEXUS-manual-tecnico-H3.md)
- [Operación Memoria H4](docs/operacion-memoria.md)
- [Evidencias de laboratorio pendientes](docs/evidencias/README.md)
- [Diagrama entidad-relación implementado](docs/evidencias/modelo-er.md)
- [Registro de uso de IA](docs/uso-de-IA.md)
- [Concepto isométrico 4K en SVG](docs/evidencias/mapa-isometrico-concepto.svg) (diseño, no captura de ejecución)

## Mejoras futuras

Se propone ampliar las ilustraciones originales por sector y realidad, incorporar música y efectos de sonido, añadir animaciones de portal, anomalías y objetos, y desarrollar nuevas campañas después de la historia inicial de cinco misiones. La versión actual ya tiene una escena alienígena dibujada por código y una animación básica de caminata; los efectos avanzados y las campañas adicionales siguen pendientes.

