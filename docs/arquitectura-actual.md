# Arquitectura actual de NEXUS

## Revisión realizada

La solución `NEXUS.sln` contiene cuatro proyectos que ahora apuntan a .NET 10: `NEXUS.Core` y `NEXUS.Iris` (`net10.0`), `NEXUS.WinForms` (`net10.0-windows`) y `tests/NEXUS.Tests` (`net10.0`).

La antigua versión de consola del Hito 2 no está contenida en esta revisión. El archivo raíz `program-cs` no tiene extensión de proyecto y es un prototipo gráfico monolítico anterior; no se usa como entrada de la solución. Por eso no se atribuyen clases o funciones históricas que el código no permita comprobar.

## Componentes y responsabilidades

| Componente | Responsabilidad actual |
|---|---|
| `NEXUS.Core/Models` | Cadete, misión, partida, inventario y progreso de mapas. |
| `NEXUS.Core/Services/JuegoService.cs` | Reglas de viaje, energía, análisis, purga, portal, objetos y campaña. Los mapas están almacenados como matrices 3×3 y se proyectan a vista lineal para compatibilidad. |
| `NEXUS.Core/Services/CampanaService.cs` | Crea las cinco misiones iniciales. |
| `NEXUS.WinForms/Forms/FormularioPrincipal.cs` | Menú y navegación por exploración, misiones, inventario, configuración SQL y activación del sonido. |
| `NEXUS.WinForms/Forms/AventuraCinematicaForm.cs` | Ventana de juego de Ruta del Faro; atiende guardado manual, por hitos y al cerrar. |
| `NEXUS.WinForms/Audio/AudioNexus.cs` | Reproduce ambiente y siete efectos WAV; permite silenciarlos desde el menú. |
| `NEXUS.WinForms/Controls/MapaExploracionControl.cs` | Dibujo vectorial isométrico, animación y entrada por teclado/ratón. |
| `NEXUS.WinForms/Controls/AventuraCinematicaControl.cs` | Simulación de acción 2D por fotogramas: cámara, física sencilla, enemigos, proyectiles, cristales, jefe y cinemáticas originales. |
| `NEXUS.Core/Models/ProgresoAventura.cs` | Datos de historia, distancia, puestos de control, vidas, puntuación y salud del jefe. |
| `NEXUS.WinForms/Data/GuardadoLocal.cs` | Tres ranuras JSON y carga compatible con datos anteriores. |
| `NEXUS.WinForms/Data/SqlServerRepository.cs` | Operaciones SQL parametrizadas, resumen, carga, borrado y transacción de guardado. |
| `NEXUS.Iris` | Consola de red; convierte comandos en llamadas a `JuegoService` y responde mediante mensajes JSON por TCP. |
| `database/01-esquema.sql` | Cinco tablas relacionadas y restricciones de integridad. |

## Relaciones de ejecución

```mermaid
flowchart LR
    UI[Windows Forms] --> CORE[NEXUS.Core: modelos y reglas]
    CLI[Cliente NEXUS A] -->|TCP + JSON por línea| SRV[Servidor NEXUS B]
    SRV --> CORE
    UI --> LOCAL[GuardadoLocal, JSON]
    UI --> SQL[SqlServerRepository, SQL Server]
    UI --> AUDIO[AudioNexus, WAV]
    CORE --> TESTS[Verificaciones de reglas]
```

## Estado y límites

- El juego tiene una campaña inicial de cinco misiones, inventario, dos realidades y progreso independiente por mapa.
- La interfaz conserva una versión de escritorio Windows Forms en .NET 10. El mapa isométrico es una proyección 2.5D dibujada con GDI+; no usa un motor 3D. El diseñador WinForms necesita Visual Studio 2026 versión 18.0 o posterior.
- `VentanaMdiNexus` abre paneles hijos para estado y campaña. `VentanaEstadoNexus` y `VentanaMisionesNexus` implementan `IPanelNexus`; el padre consulta `ActiveMdiChild` por la interfaz y accede a `Titulo` y `Actualizar`.
- La vista principal del juego sigue usando pestañas; MDI es un centro complementario de inspección. Los controles heredan de `Form`, `Control` y `Button`, y sobrescriben `OnPaint` donde corresponde.
- SQL Server usa `Microsoft.Data.SqlClient` 7.1.2, compatible con .NET 10, y depende de una instancia disponible y de la variable de entorno `NEXUS_SQLSERVER_CONNECTION`.
- La banda y los efectos WAV son archivos del proyecto; `AudioNexus` inicia el ambiente y ofrece un botón de silencio. Sin ella, sigue disponible el almacenamiento local JSON.
- Ruta del Faro es una campaña lateral de un nivel con cuatro tramos, puestos de control, siete grupos de enemigos, fosas, recursos, una presentación narrativa y un jefe de tres fases. Sus escenas se dibujan con GDI+ sobre un lienzo lógico de 1360×760 que se escala al tamaño de la ventana; es 2D vectorial y no un motor 3D.
- La campaña reutiliza energía del cadete, inventario y efectos de audio. `Partida.ProgresoAventura` guarda posición, hitos, vidas, puntuación y salud del Custodio. El serializador guarda el objeto completo en el JSON local y en la columna `dbo.Partida.JsonProgreso`; el esquema SQL no se modificó.
- El final se muestra después de derrotar al Custodio y avanzar las tarjetas de cierre. La pantalla de resultado conserva estadísticas y permite reiniciar la historia; la misma ranura contiene ese avance.
- IRIS acepta conexiones de una en una; el estado compartido vive en memoria del servidor y no se guarda desde el proyecto de red.
- La ventana principal del juego usa pestañas. La opción **Ventanas MDI** abre un centro complementario con estado y misiones; ambos paneles implementan `IPanelNexus`, y el formulario padre los actualiza mediante la interfaz.
- La clonación limpia y las pruebas con dos computadoras/SQL Server deben quedar respaldadas por capturas reales del estudiante.

