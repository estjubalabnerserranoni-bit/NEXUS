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

## Mejoras futuras

La escena tiene arte vectorial, animación básica de caminata, banda sonora ambiental y efectos WAV originales. Se proponen ilustraciones más detalladas por sector, animaciones avanzadas y nuevas campañas.

SQL Server no es obligatorio para jugar localmente. Para configurarlo, sigue `database/README.md`.

