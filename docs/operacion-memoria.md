# Hito 4 — Operación Memoria

## Problema que resuelve

El juego debe conservar el cadete, la ranura, la energía, la realidad, el progreso de las misiones y los objetos del inventario después de cerrar la aplicación. NEXUS mantiene el guardado JSON local y añade SQL Server como persistencia consultable entre ejecuciones.

## Modelo relacional

El esquema crea cinco tablas relacionadas y 28 columnas en total:

| Tabla | Campos | Responsabilidad |
|---|---:|---|
| `Explorador` | 3 | Identifica el perfil del cadete. |
| `Partida` | 9 | Ranura, energía, estabilidad, nivel, realidad, fecha y estado JSON completo. |
| `Mision` | 6 | Catálogo de objetivos y recompensas. |
| `ProgresoMision` | 5 | Estado y datos de cada misión en una partida. |
| `Inventario` | 5 | Nombre, descripción y cantidad por objeto. |

Claves foráneas enlazan `Partida` con `Explorador`, el progreso de misión con partida y misión, e inventario con partida. Las claves únicas impiden duplicar una ranura de un perfil y el mismo objeto en la misma partida. `CHECK` restringe energía, estabilidad, realidad, ranura, cantidad y JSON.

## Persistencia C#

`SqlServerRepository` abre una conexión por operación. Las consultas usan `SqlParameter`; `GuardarAsync` envuelve la actualización de partida, progreso de misiones e inventario en una transacción. Si la operación falla, ejecuta `RollbackAsync`. `CargarAsync`, `ObtenerResumenAsync` y `EliminarAsync` permiten recuperar, consultar o borrar una ranura por nombre y número.

El formulario conserva JSON como guardado local. Al guardar desde el juego, escribe localmente y también en SQL si se configuró la variable `NEXUS_SQLSERVER_CONNECTION`. Al continuar, primero busca el JSON local y después SQL Server; desde el menú puede consultar una ranura por nombre y eliminar una partida local/remota.

## Instalación y procedimiento

1. Instala SQL Server y SQL Server Management Studio en el equipo de laboratorio, o usa el servidor asignado por el docente.
2. En SSMS, abre y ejecuta `database/01-esquema.sql` completo. El script crea `NEXUS_DB` y las tablas si aún no existen.
3. Configura `NEXUS_SQLSERVER_CONNECTION` en la terminal desde la que iniciarás Visual Studio. Ejemplo local con autenticación integrada:

   ```powershell
   $env:NEXUS_SQLSERVER_CONNECTION = "Server=localhost;Database=NEXUS_DB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;"
   ```

   Para SQL Express puedes usar `Server=localhost\SQLEXPRESS`. `TrustServerCertificate=True` solo es un ejemplo para desarrollo local; usa el certificado indicado por la institución en un servidor de laboratorio.

4. Inicia NEXUS desde esa sesión de Visual Studio y abre **Ajustes / SQL Server**. La aplicación debe mostrar que la conexión fue correcta.
5. Inicia una partida, viaja, analiza o recupera un objeto, y pulsa **Guardar partida**.
6. Cambia el estado y guarda de nuevo, o cierra y vuelve a ejecutar el juego.
7. Usa **Continuar partida** en la misma ranura. El nombre, realidad, energía, misión, posición, mapas e inventario deben coincidir con el último guardado.
8. Comprueba en SSMS `Explorador`, `Partida`, `ProgresoMision` e `Inventario`. El catálogo `Mision` se consulta junto con el progreso.
9. Si necesitas probar eliminación, usa una partida de laboratorio y confirma la ranura en NEXUS. Las relaciones de progreso e inventario tienen `ON DELETE CASCADE` desde `Partida`.

## Matriz de pruebas manuales para la evidencia

| Prueba | Resultado que se debe observar |
|---|---|
| Perfil nuevo, ranura vacía | No se muestra un guardado anterior. |
| Guardar partida | Se actualizan fila de `Partida`, misiones e inventario. |
| Cargar tras cerrar | Estado recuperado coincide con el último guardado. |
| Datos incorrectos (frecuencia/rango) | La regla rechaza la acción y no registra un estado inválido. |
| Eliminar una ranura | Solo se borra esa partida y sus filas dependientes. |
| SQL Server apagado o sin variable | El guardado local JSON sigue disponible; la interfaz informa la limitación. |

## Límite de evidencia

El esquema y el código se encuentran en el repositorio. La ejecución de SSMS, conexión a una instancia y prueba de supervivencia requieren el SQL Server del estudiante/laboratorio; no se describen como realizadas hasta tomar esas capturas reales. Consulta [la lista de evidencias](evidencias/README.md).
