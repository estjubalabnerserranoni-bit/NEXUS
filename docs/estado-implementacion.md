# Estado de implementación de NEXUS

## Proyecto

La solución de Visual Studio es `NEXUS.sln`. Incluye:

- `NEXUS.Core`: modelos y reglas compartidos.
- `NEXUS.WinForms`: videojuego de escritorio, dibujo de mapa y persistencia.
- `NEXUS.Iris`: consola cliente/servidor TCP.
- `tests/NEXUS.Tests`: verificaciones de reglas del dominio existentes.

## Implementado en el código

- Dos realidades con matriz de 3×3 sectores y progreso separado.
- Mapa isométrico vectorial escalable, personaje animado y selección de sectores.
- Movimiento solo a sectores vecinos, energía, escáner normal/crítico, anomalías, recursos y núcleo.
- Campaña inicial de cinco misiones, recompensa, portal e inventario.
- Aventura cinematográfica original Ruta del Faro: prólogo, interludio, tramo lateral de acción, puestos de control, enemigos, jefe en tres fases y desenlace.
- Combate con movimiento, salto, disparo, dash, pulso especial que consume energía y fragmentos puntuables.
- Progreso de la aventura serializado en el guardado de partida local y SQL; el esquema de base de datos no cambia.
- Tres ranuras locales JSON con lectura de la versión anterior.
- SQL Server con cinco tablas relacionadas, consultas parametrizadas, transacción de guardado, resumen de ranura, carga y eliminación.
- Cliente/servidor TCP IRIS con comandos de exploración y desconexión ordenada. La sesión de red se mantiene en memoria.
- Ventana MDI complementaria con panel de estado y campaña, ambos implementan `IPanelNexus` y se actualizan desde el padre.
- Documentación de arquitectura, modelo de datos, diseño y ejercicios H3/H4.

## No presentar como realizado sin evidencia

- Conexión real desde dos computadoras del laboratorio.
- Base de datos ejecutada en SQL Server local o institucional y prueba de supervivencia después de reiniciar.
- Capturas con fecha/hora del procedimiento obligatorio de H4.01.
- Clonación de la última revisión en una máquina limpia.
- Commit y Push ejecutados desde Visual Studio en laboratorio.
- Reunión ABC, acuerdos personales o contribuciones de un proyecto semestral grupal.

Estos pasos requieren infraestructura y hechos personales del estudiante. La lista exacta está en [evidencias](evidencias/README.md).

## Resolución gráfica

Los controles se dibujan con GDI+ en vectores y la aplicación usa `PerMonitorV2`. La aventura utiliza un lienzo lógico de 1360×760 que se escala a la ventana maximizada. Puede adaptarse a una pantalla de alta resolución; no se certifica una captura a 3840×2160 hasta probarla en una pantalla 4K real. Tanto la vista isométrica como la campaña lateral son dibujo 2D vectorial, no un motor 3D.

La historia, el ciclo de combate y la lista completa de controles están en [Ruta del Faro](aventura-cinematica.md).

## Ejecución

Consulta [Guía para clonar y ejecutar](guia-clonado-y-ejecucion.md), [Operación IRIS](iris-operacion.md) y [Operación Memoria](operacion-memoria.md).

