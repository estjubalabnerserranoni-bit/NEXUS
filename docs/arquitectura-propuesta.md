# Arquitectura de NEXUS y evolución propuesta

## Capas

```mermaid
flowchart TB
    subgraph Entrada
        FORM[Windows Forms, FormularioPrincipal]
        AUDIO[AudioNexus, WAV]
        CLIENTE[Consola cliente NEXUS A]
        SERVIDOR[Consola servidor NEXUS B]
    end
    subgraph Dominio
        MODELOS[NEXUS.Core.Models]
        REGLAS[NEXUS.Core.Services, JuegoService y CampanaService]
    end
    subgraph Persistencia
        JSON[GuardadoLocal, tres ranuras JSON]
        SQL[SqlServerRepository, ADO.NET]
        DB[(SQL Server: NEXUS_DB)]
    end
    CLIENTE <-->|TCP, JSON por línea| SERVIDOR
    FORM --> REGLAS
    SERVIDOR --> REGLAS
    REGLAS --> MODELOS
    FORM --> JSON
    FORM --> SQL
    FORM --> AUDIO
    SQL --> DB
```

La capa de entrada recoge eventos y muestra resultados. `NEXUS.Core` guarda reglas independientes de la presentación y ahora se comparte entre Windows Forms, la consola IRIS y las verificaciones de dominio. `NEXUS.WinForms.Data` maneja persistencia local o relacional. La consola IRIS no persiste su sesión en SQL en esta versión.

## Componentes

- **Interfaz:** `FormularioPrincipal` crea el menú y las pantallas. El control `MapaExploracionControl` dibuja una proyección isométrica del territorio, pero el servicio conserva la matriz lógica 3×3. `VentanaMdiNexus` muestra paneles hijos de estado y campaña; ambos implementan `IPanelNexus`, cuyos miembros usa el padre para refrescar el panel activo.
- **Dominio:** `Explorador`, `Mision`, `Partida`, `ProgresoMapa` y `ObjetoInventario` modelan el estado. `JuegoService` valida las decisiones y actualiza esos objetos.
- **Acceso a datos:** `GuardadoLocal` es la ruta local sin servidor; `SqlServerRepository` usa `Microsoft.Data.SqlClient` 7.1.2, ADO.NET y transacciones para la persistencia SQL. El proveedor admite .NET 10.
- **Audio:** `AudioNexus` reproduce la banda y los efectos WAV empaquetados con WinForms; el menú permite silenciarlos.
- **Comunicación:** `NEXUS.Iris` serializa las solicitudes como JSON UTF-8 por línea TCP. El servidor despacha los comandos hacia `JuegoService` y vuelve a serializar los resultados.
- **Integridad:** `database/01-esquema.sql` define claves principales, foráneas, únicas y restricciones `CHECK`.

## Relaciones y dependencias

- `Partida` contiene un `Explorador`, una lista de `Mision` y el progreso de cada realidad.
- `JuegoService` recibe `Partida` por constructor y aplica las reglas sobre sus objetos.
- `FormularioPrincipal` y `NEXUS.Iris` llaman al mismo servicio; las reglas de viaje no se duplican en cada interfaz.
- Los repositorios reciben partidas y convierten el estado al medio de persistencia. Las interfaces no contienen contraseñas ni cadenas SQL construidas con texto de usuario.

## Decisiones y evolución

Se separaron modelos/reglas en `NEXUS.Core` para que la aplicación de consola pueda compartir la lógica sin referenciar el ejecutable Windows Forms. Se mantienen JSON y SQL porque el juego debe funcionar en una computadora sin servidor, y la actividad H4 exige persistencia relacional cuando SQL Server esté configurado.

Todos los proyectos se orientan a .NET 10; para usar el diseñador de WinForms se requiere Visual Studio 2026 versión 18.0 o posterior.

La vista isométrica se dibuja con GDI+ vectorial y escala con DPI y tamaño de ventana. Su aspecto de volumen no convierte la solución en un motor 3D ni garantiza un render de 3840×2160 en una pantalla que no tenga esa resolución.

## Elementos aún propuestos

- Guardar y recuperar la partida del servidor IRIS mediante el mismo repositorio SQL.
- Añadir control de concurrencia si varias computadoras van a modificar la misma partida.
- Ampliar los paneles MDI si se requieren más ventanas de inspección; la aplicación principal de juego continúa usando pestañas.
- Verificar la interfaz en el equipo real de laboratorio y documentar una clonación limpia.
