# Arquitectura actual de NEXUS

## Revisión realizada

La solución `NEXUS.sln` contiene cuatro proyectos: `NEXUS.Core`, `NEXUS.WinForms`, `NEXUS.Iris` y `tests/NEXUS.Tests`.

La antigua versión de consola del Hito 2 no está contenida en esta revisión. El archivo raíz `program-cs` no tiene extensión de proyecto y es un prototipo gráfico monolítico anterior; no se usa como entrada de la solución. Por eso no se atribuyen clases o funciones históricas que el código no permita comprobar.

## Componentes y responsabilidades

| Componente | Responsabilidad actual |
|---|---|
| `NEXUS.Core/Models` | Cadete, misión, partida, inventario y progreso de mapas. |
| `NEXUS.Core/Services/JuegoService.cs` | Reglas de viaje, energía, análisis, purga, portal, objetos y campaña. Los mapas están almacenados como matrices 3×3 y se proyectan a vista lineal para compatibilidad. |
| `NEXUS.Core/Services/CampanaService.cs` | Crea las cinco misiones iniciales. |
| `NEXUS.WinForms/Forms/FormularioPrincipal.cs` | Menú y navegación por exploración, misiones, inventario y configuración SQL. |
| `NEXUS.WinForms/Controls/MapaExploracionControl.cs` | Dibujo vectorial isométrico, animación y entrada por teclado/ratón. |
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
    CORE --> TESTS[Verificaciones de reglas]
```

## Estado y límites

- El juego tiene una campaña inicial de cinco misiones, inventario, dos realidades y progreso independiente por mapa.
- La interfaz conserva una versión de escritorio Windows Forms. El mapa isométrico es una proyección 2.5D dibujada con GDI+; no usa un motor 3D.
- `VentanaMdiNexus` abre paneles hijos para estado y campaña. `VentanaEstadoNexus` y `VentanaMisionesNexus` implementan `IPanelNexus`; el padre consulta `ActiveMdiChild` por la interfaz y accede a `Titulo` y `Actualizar`.
- La vista principal del juego sigue usando pestañas; MDI es un centro complementario de inspección. Los controles heredan de `Form`, `Control` y `Button`, y sobrescriben `OnPaint` donde corresponde.
- SQL Server depende de una instancia disponible y de la variable de entorno `NEXUS_SQLSERVER_CONNECTION`. Sin ella, sigue disponible el almacenamiento local JSON.
- IRIS acepta conexiones de una en una; el estado compartido vive en memoria del servidor y no se guarda desde el proyecto de red.
- La ventana principal del juego usa pestañas. La opción **Ventanas MDI** abre un centro complementario con estado y misiones; ambos paneles implementan `IPanelNexus`, y el formulario padre los actualiza mediante la interfaz.
- La clonación limpia y las pruebas con dos computadoras/SQL Server deben quedar respaldadas por capturas reales del estudiante.
