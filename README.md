# NEXUS — Exploration / Reality System

Videojuego de exploración dimensional desarrollado en C# con Windows Forms. NEXUS combina exploración de mapas isométricos con una campaña original de acción 2D de desplazamiento lateral: el cadete recorre un mundo en ruinas, combate centinelas, supera fosas y enfrenta al Custodio del Umbral. La historia se presenta en escenas ilustradas con arte vectorial original. La interfaz y las escenas se escalan para ventanas de alta resolución. La partida se puede guardar localmente o en SQL Server.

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
- Campaña de acción **Ruta del Faro** con prólogo, interludio, presentación del jefe y desenlace.
- Combate lateral: correr, saltar, disparar, hacer dash, usar el pulso de energía y recoger fragmentos.
- Jefe final en tres fases, puestos de control, vidas y puntuación.
- Guardado de avance de la aventura en el mismo objeto de partida local/SQL, sin alterar el esquema de tablas.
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

### Aventura cinematográfica

| Tecla / acción | Resultado |
|---|---|
| A / D o flechas | Correr a izquierda y derecha. |
| Espacio, W o flecha arriba | Saltar. |
| J o X | Disparar. |
| K o Mayús | Dash de evasión. |
| E o L | Pulso especial; consume energía del cadete. |
| Esc | Pausar o continuar. |
| En pausa: S / Q | Guardar / volver al puente. |
| En el final: R | Volver a jugar la aventura. |

La campaña sigue la señal del Faro, revela que la voz pertenece a otra estación NEXUS aislada y lleva al cadete a enfrentarse al Custodio. Iris mantiene abierto el corredor para que el cadete recupere el núcleo sin destruir esa realidad. El desenlace reactiva el Faro y conecta ambas estaciones.

Cada viaje cuesta 10 puntos de energía. El escáner normal cuesta 5 y el crítico 20. El cambio entre realidades se realiza desde la base.

## Organización del repositorio

| Ruta | Responsabilidad |
|---|---|
| `NEXUS.sln` | Solución principal de Visual Studio. |
| `NEXUS.WinForms/Forms` | Menú y pantallas del juego. |
| `NEXUS.WinForms/Controls` | Menú dibujado, botones neon y escena 2D. |
| `NEXUS.WinForms/Controls/AventuraCinematicaControl.cs` | Escena de acción: cámara, personaje, enemigos, disparos, jefe, efectos y tarjetas de historia. |
| `NEXUS.Core/Models` | Cadete, partida, mapas, misiones e inventario. |
| `NEXUS.Core/Services` | Reglas del juego y campaña compartidas. |
| `NEXUS.WinForms/Data` | Guardado JSON y acceso SQL Server. |
| `NEXUS.Core/Models/ProgresoAventura.cs` | Estado serializable de la campaña de acción. |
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

Documentos de diseño y evolución solicitados para esta tarea:

- [Diseño del videojuego y wireframes](docs/diseno-del-juego.md)
- [Arquitectura actual de H3](docs/arquitectura-actual.md)
- [Arquitectura técnica propuesta](docs/arquitectura-propuesta.md)
- [Modelo de datos y persistencia SQL Server](docs/modelo-de-datos-propuesto.md)
- [Análisis técnico y fuentes](docs/analisis-tecnico.md)
- [Diagramas y evidencias de diseño](docs/evidencias/README.md)

Otros documentos del proyecto:

- [Campaña de acción: Ruta del Faro](docs/aventura-cinematica.md)
- [Estado de implementación](docs/estado-implementacion.md)
- [Guía para clonar y ejecutar](docs/guia-clonado-y-ejecucion.md)
- [Operación IRIS entre consolas](docs/iris-operacion.md)
- [Preparando NEXUS para POO](docs/preparando-nexus-para-poo.md)
- [Manual técnico y preparación para H3](docs/NEXUS-manual-tecnico-H3.md)
- [Operación Memoria H4](docs/operacion-memoria.md)
- [Evidencias de laboratorio pendientes](docs/evidencias/README.md)
- [Diagrama entidad-relación implementado](docs/evidencias/modelo-er.md)
- [Registro de uso de IA](docs/uso-de-IA.md)
- [Concepto isométrico 4K en SVG](docs/evidencias/mapa-isometrico-concepto.svg) (diseño, no captura de ejecución)

## Version candidata RC2 para Windows

Los ejecutables se publican en **GitHub Releases**, no dentro del árbol de código fuente. Descarga la entrega candidata aquí:

- [NEXUS RC2 - instalador para Windows](https://github.com/estjubalabnerserranoni-bit/NEXUS/releases/tag/nexus-rc2-2026.12.14)
- `NEXUS_Instalador.exe`: instala el juego y crea accesos directos.
- `NEXUS-Windows-x64.zip`: versión portable autocontenida.

La entrega se genera desde GitHub Actions después de restaurar, compilar y ejecutar las pruebas automatizadas. El instalador C# está en `Instalador/NexusSetup.cs`; el icono y los paquetes se generan durante la publicación. No es necesario clonar un ZIP de 54 MB dentro del repositorio para acceder a los ejecutables.

Para probar desde el código fuente, sigue [Guía para clonar y ejecutar](docs/guia-clonado-y-ejecucion.md).

## Alcance actual

La aventura cinemática es un juego 2D dibujado con GDI+ y escalado a la ventana; el mapa de exploración conserva su presentación isométrica 2.5D. No es un render 3D ni un juego publicado comercialmente. Los siguientes pasos de contenido pueden ampliar niveles, enemigos y opciones de accesibilidad después de probar y recibir comentarios sobre esta primera campaña.


