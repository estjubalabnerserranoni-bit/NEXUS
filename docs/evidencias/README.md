# Evidencias que debe capturar el estudiante

Este directorio no contiene capturas simuladas. Las actividades que requieren ejecución presencial o verificación en la cuenta personal se deben documentar con capturas reales tomadas por el estudiante.

## Material de diseño (no es evidencia)

- [`mapa-isometrico-concepto.svg`](mapa-isometrico-concepto.svg) es un boceto vectorial 3840×2160 para orientar la escena 2.5D. No es una captura de la aplicación ni demuestra que NEXUS se haya ejecutado en un monitor 4K.
- El código de `MapaExploracionControl` dibuja el mapa con GDI+ y se adapta al tamaño/DPI; la matriz lógica sigue siendo 3×3.

## Operación IRIS

- Servidor en una computadora y cliente en otra, con las dos consolas identificables.
- Mensaje, respuesta, consulta del mapa y varias operaciones sin cerrar la sesión.
- Respuesta a `DESCONECTAR`.
- Fecha y hora reales visibles; fragmento `CommandProcessor` que invoca `JuegoService`.

## H4.01, Windows Forms y GitHub

- Clonación realizada desde Visual Studio.
- Solución abierta y proyecto de consola original en ejecución (la versión recibida aquí no incluye la consola histórica de Hito 2; verificarla con la carpeta original del estudiante si aún la conserva).
- Formulario Windows Forms ejecutándose.
- Commit y Push hechos desde Visual Studio durante el laboratorio.
- GitHub mostrando archivos del formulario y los últimos cambios.
- Nueva clonación en un entorno limpio, compilación y ejecución desde esa copia.

## Operación Memoria, SQL Server

- Ejecución de `database/01-esquema.sql` en SQL Server Management Studio.
- Conexión correcta desde el menú de NEXUS.
- Partida antes y después de guardarla.
- Cierre, reinicio, recuperación desde SQL y comparación de estado.
- Consulta en SQL Server de las tablas relacionadas; eliminación controlada de una ranura.

En las capturas deja visible la aplicación que produce cada resultado. No uses mockups como prueba de ejecución. Si un paso no se realizó, descríbelo como pendiente.
