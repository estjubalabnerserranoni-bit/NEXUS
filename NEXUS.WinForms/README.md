# NEXUS — videojuego Windows Forms

Aplicación gráfica de exploración dimensional en C# para Windows.

## Requisitos

- Windows 10/11.
- Visual Studio 2026 versión 18.0 o posterior para diseñar formularios .NET 10.
- Carga de trabajo **Desarrollo de escritorio de .NET**.
- SDK de .NET 10.

## Ejecutar

Abre `NEXUS.sln` desde la raíz del repositorio. Establece `NEXUS.WinForms` como proyecto de inicio y pulsa F5.

## Funciones actuales

- Menú con portal dimensional y botones futuristas.
- Registro del cadete, selección de realidad y tres ranuras.
- Escena 2D alienígena dibujada en C#.
- Personaje visible con animación de caminata.
- Movimiento con flechas, W, A, S, D y clic en sectores vecinos.
- Realidades Alfa y Beta, mapa de nueve sectores y rutas.
- Energía, estabilidad, anomalías, recursos y núcleo.
- Campaña inicial de cinco misiones.
- Aventura original de acción lateral con escenas de historia, puestos de control y jefe de tres fases.
- Inventario, mensajes IRIS y guardado local.
- Banda sonora ambiental y efectos de sonido con botón para silenciarlos.
- Conexión opcional preparada para SQL Server.

## Carpetas

- `Controls`: escena 2D, menú, botones y dibujo.
- `Models`: cadete, partida, mapa, misión e inventario.
- `Services`: reglas del juego y campaña.
- `Forms`: menú y pantallas.
- `Audio`: reproductor y control de sonido.
- `Assets/Audio`: banda ambiental y efectos WAV.
- `Data`: guardado JSON y SQL Server.

## Aventura cinematográfica

Desde el menú principal, selecciona **INICIAR AVENTURA CINEMÁTICA**. Ruta del Faro añade movimiento, salto, disparo, dash, pulso especial que consume energía, enemigos, puntuación y un cierre narrativo. Se adapta al tamaño de la ventana y usa el sistema de audio existente. Consulta `docs/aventura-cinematica.md` para la historia y los controles.

El progreso se añade a `Partida.ProgresoAventura`. Tanto el guardado JSON como el repositorio SQL serializan el objeto `Partida` completo en `JsonProgreso`, de modo que este modo no necesita una tabla nueva ni cambia `database/01-esquema.sql`.

El arte de Ruta del Faro está dibujado por código y tiene un estilo 2D original; no utiliza personajes ni recursos gráficos de Cuphead. La referencia de género se limita a la acción lateral y los combates de jefe.

SQL Server no es obligatorio para jugar localmente. Para configurarlo, sigue `database/README.md`.


