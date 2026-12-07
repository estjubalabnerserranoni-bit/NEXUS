# Análisis técnico de NEXUS

## Alternativas evaluadas

| Necesidad | Alternativa | Ventaja | Límite | Decisión |
|---|---|---|---|---|
| Plataforma | .NET 10 (`net10.0`, `net10.0-windows`) | TFM vigente solicitado y compartido por núcleo, consola, WinForms y verificaciones. | El diseñador WinForms requiere Visual Studio 2026 18.0 o posterior; el proyecto de escritorio es Windows. | Fijar todos los proyectos en .NET 10 y usar SDK 10. |
| Interfaz de escritorio | Windows Forms | Compatible con el requisito del curso y controles disponibles en Visual Studio. | Diseñado para Windows. | Mantenerlo para la entrega H4. |
| Interfaz | WPF | Más opciones declarativas y de estilos. | Requiere otra estructura de presentación y no aporta una necesidad funcional actual. | No cambiar de tecnología en esta versión. |
| Mundo visual | Motor 3D | Escenas y cámara tridimensional completas. | Añade motor, dependencias y un cambio de alcance; no es requerido para el mapa 2D matricial de la actividad. | Usar una representación isométrica vectorial 2.5D dentro de WinForms. |
| Datos | SQL Server con ADO.NET | Control explícito de tablas, claves, parámetros y transacciones. | Hay que mantener comandos SQL y configurar una instancia. | Usar `Microsoft.Data.SqlClient` 7.1.2 en `SqlServerRepository`; soporta .NET 8 y posteriores, incluido .NET 10. |
| Sonido | WAV y `System.Media.SoundPlayer` | Lee archivos sin un motor de audio adicional y funciona para ambiente y efectos breves. | No ofrece mezcla avanzada ni control de volumen; el jugador puede silenciar. | Incluir la banda y siete efectos WAV en `Assets/Audio`. |
| Datos | Entity Framework Core | Mapeo de entidades y consultas a través del ORM. | Introduce configuración y mapeo adicionales para un proyecto con cinco tablas pequeñas. | Dejarlo como alternativa futura, no mezclarlo con el repositorio actual. |
| Compartir reglas | Lógica dentro del formulario | Inicio rápido para prototipos. | Consola, interfaz y datos terminarían con reglas duplicadas. | Compartir modelos y servicios mediante `NEXUS.Core`. |

## Arquitectura recomendada e implementada

El código separa reglas en `NEXUS.Core`, la interfaz en `NEXUS.WinForms`, la comunicación en `NEXUS.Iris` y la persistencia SQL/JSON en `NEXUS.WinForms.Data`. Este orden permite que la consola distribuida use el mismo `JuegoService` que el juego de escritorio.

El flujo de guardado SQL crea una conexión por operación, usa parámetros y agrupa escrituras relacionadas en una transacción. Los perfiles y partidas se filtran por nombre y número de ranura. La cadena de conexión sale de la variable de entorno, no de una constante pública.

Todos los proyectos apuntan a .NET 10 (`net10.0` o `net10.0-windows`); CI instala SDK 10. `Microsoft.Data.SqlClient` 7.1.2 se conserva porque Microsoft declara compatible su línea con .NET 8 y posteriores. El script T-SQL no depende del TFM del cliente. El juego inicia sin SQL y usa JSON local si no se configura una instancia.

`AudioNexus` carga y reproduce la banda ambiental y los efectos WAV incluidos con WinForms. El botón del menú silencia o vuelve a activar todos los sonidos.

## Confiabilidad y límites

- Las claves primarias identifican registros y las claves foráneas relacionan progreso e inventario con su partida.
- Las restricciones `CHECK` limitan energía, estabilidad, realidad, ranuras, cantidad y datos JSON.
- El JSON local permite iniciar el juego cuando SQL Server no está configurado.
- La sesión de red IRIS es temporal y no comparte todavía el repositorio SQL.
- La escena isométrica es vectorial y adaptable a DPI. La calidad de pantalla 4K depende del monitor, del escalado de Windows y de la inspección en ese equipo; no se afirma un resultado medido en un monitor 4K.
- No se ha verificado una instancia SQL Server ni una comunicación de red en dos computadoras de laboratorio en esta revisión.

## Verificación de información asistida por IA

La propuesta técnica y la migración a .NET 10 se contrastaron el 7 de diciembre de 2026 con documentación primaria de Microsoft Learn. La guía de WinForms describe la configuración DPI mediante `ApplicationHighDpiMode` y los modos per monitor; la documentación de ADO.NET recomienda separar valores SQL mediante parámetros y relaciona el uso de `SqlTransaction` con el conjunto de comandos; las guías de C# explican herencia, `override`, interfaces y operadores LINQ. La documentación de SQL Server describe el rol de claves primarias/foráneas en integridad.

La IA sirvió para organizar alternativas y redactar el primer análisis. Las decisiones finales se compararon con el código real de `NEXUS.Core`, `NEXUS.WinForms/Data`, el script SQL y las fuentes oficiales. Este contraste confirma cómo se recomienda usar las APIs; no prueba que el equipo del laboratorio tenga SQL Server o que la red esté disponible.

## Fuentes técnicas primarias

- Microsoft Learn, [TFM para proyectos SDK](https://learn.microsoft.com/en-us/dotnet/standard/frameworks/) y [compatibilidad del SDK .NET con Visual Studio](https://learn.microsoft.com/en-us/dotnet/core/porting/versioning-sdk-msbuild-vs).
- Microsoft Learn, [instalar .NET en Windows: .NET 10 requiere Visual Studio 2026 18.0+](https://learn.microsoft.com/en-us/dotnet/core/install/windows).
- Microsoft Learn, [compatibilidad del controlador SqlClient](https://learn.microsoft.com/en-us/sql/connect/ado-net/sqlclient-driver-support-lifecycle?view=sql-server-ver17) y [notas de versión](https://learn.microsoft.com/en-us/sql/connect/ado-net/microsoft-data-sql-client-release-notes?view=sql-server-ver17).
- Microsoft Learn, [escalado automático y DPI en Windows Forms](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/automatic-scaling-in-windows-forms).
- Microsoft Learn, [conexión a un origen de datos con Microsoft.Data.SqlClient](https://learn.microsoft.com/en-us/sql/connect/ado-net/connecting-to-data-source?view=sql-server-ver17).
- Microsoft Learn, [parámetros de Microsoft.Data.SqlClient](https://learn.microsoft.com/en-us/sql/connect/ado-net/configure-parameters?view=sql-server-ver17).
- Microsoft Learn, [claves primarias y foráneas de SQL Server](https://learn.microsoft.com/en-us/sql/relational-databases/tables/primary-and-foreign-key-constraints?view=sql-server-ver16).
- Microsoft Learn, [herencia en C# y miembros virtuales](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/inheritance).
- Microsoft Learn, [escribir consultas LINQ](https://learn.microsoft.com/en-us/dotnet/csharp/linq/get-started/write-linq-queries).
- Microsoft Learn, [MDI en Windows Forms](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/advanced/multiple-document-interface-mdi-applications).
- Microsoft Learn, [hacer Push desde Visual Studio](https://learn.microsoft.com/en-us/visualstudio/version-control/git-push-remote?view=visualstudio).
