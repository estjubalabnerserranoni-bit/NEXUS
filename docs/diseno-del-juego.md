# NEXUS — Diseño del videojuego

**Proyecto:** NEXUS — Exploration / Reality System  
**Género:** Exploración de ciencia ficción y acción lateral 2D con escenas vectoriales
**Plataforma:** Windows  
**Tecnología:** C# en .NET 10, Windows Forms, SQL Server (persistencia opcional) y audio WAV

## 1. Visión del juego

Año 2297. Las realidades conocidas han comenzado a cambiar y se detectan anomalías dimensionales en distintos sectores. El jugador es un cadete explorador que debe recorrer estas realidades, recuperar recursos y analizar anomalías para proteger la estabilidad del sistema NEXUS.

IRIS es el sistema de apoyo que acompaña al cadete. Informa sobre riesgos, energía, objetivos de misión y resultados de las acciones.

La experiencia se apoya en cuatro pilares:

- **Exploración:** recorrer sectores conectados y descubrir recursos o anomalías.
- **Decisiones:** administrar la energía y decidir cuándo analizar, regresar o cambiar de realidad.
- **Progreso:** completar misiones, obtener recompensas y desbloquear la siguiente parte de la campaña.
- **Investigación:** registrar muestras y utilizar el inventario para mantener al cadete preparado.
- **Acción:** correr, saltar, disparar, esquivar y vencer al Custodio del Umbral en una campaña narrativa separada de la exploración.

La banda ambiental acompaña la exploración y los efectos responden a la interfaz, desplazamientos, escaneos, portales, recursos y misiones. El jugador puede activar o silenciar el sonido desde el menú principal.

El mapa lógico se conserva como matriz 3×3. La interfaz lo representa mediante plataformas vectoriales isométricas con volumen aparente. El arte de [`docs/evidencias/mapa-isometrico-concepto.svg`](evidencias/mapa-isometrico-concepto.svg) es una referencia conceptual 3840×2160; la resolución de presentación final depende del monitor y no se declara como prueba de ejecución 4K.

## 2. Ciclo principal de juego

1. **Inicio:** el jugador escribe el nombre del cadete, elige una realidad inicial y una ranura.
2. **Planificación:** consulta la misión activa y el estado del cadete.
3. **Exploración:** camina a sectores vecinos mediante las flechas, WASD o clic del ratón.
4. **Interacción:** recupera recursos, examina anomalías y administra energía y estabilidad.
5. **Regreso:** vuelve a la base para recargar, purgar el núcleo o completar el objetivo.
6. **Progresión:** recibe la recompensa, guarda la partida y activa la siguiente misión.

La opción **Iniciar aventura cinematográfica** abre además el ciclo de Ruta del Faro: prólogo, recorrido lateral, combates y fosas, fragmentos y puestos de control, encuentro de tres fases y desenlace. Esta modalidad conserva la exploración original en el menú.

## 3. Mecánicas y reglas

### Explorador

El cadete tiene nombre, realidad actual, energía, estabilidad, nivel de acceso y un inventario. Se representa dentro de la escena 2D y cuenta con una animación básica de caminata cuando se desplaza entre sectores.

### Mapas y realidades

La campaña inicial contiene dos realidades:

- **Alfa:** base central, depósito de energía, pasajes y anomalía central.
- **Beta:** base central, anomalías y un depósito de energía.

Cada realidad tiene nueve sectores en una cuadrícula 3×3. El cadete solo puede moverse a un sector vecino. El avance de las zonas visitadas y exploradas se conserva por separado para Alfa y Beta.

### Energía

Cada viaje cuesta 10 puntos. Un escaneo normal cuesta 5 y uno crítico cuesta 20. Si el cadete no tiene energía suficiente, la acción se rechaza sin descontar energía. La base permite recargar y el inventario incluye celdas que recuperan energía.

### Estabilidad y núcleo

Un escaneo crítico reduce 20 puntos de estabilidad y vuelve inestable el núcleo. El cadete debe regresar a la base y ejecutar la purga para recuperar estabilidad y completar la misión que lo requiera.

### Misiones

La campaña inicial incluye cinco misiones con requisitos y recompensas:

| Código | Misión | Objetivos principales |
|---|---|---|
| MIS-001 | Primer contacto | Recuperar una celda en Alfa y analizar la anomalía central. |
| MIS-002 | Señal desconocida | Investigar la señal del sector norte de Beta. |
| MIS-003 | Núcleo perdido | Recuperar el recurso del depósito de Beta. |
| MIS-004 | Ruptura dimensional | Analizar dos anomalías de Beta, realizar una lectura crítica y purgar el núcleo. |
| MIS-005 | El origen de NEXUS | Regresar a Alfa, visitar la anomalía central y volver a la base. |

### Inventario

Los objetos de la versión actual son la celda de energía, que puede consumirse para recuperar 25 puntos, y la muestra de anomalía, que se conserva como material de investigación.

### Aventura de acción: Ruta del Faro

El cadete comienza con cinco vidas. Las flechas o A/D mueven, Espacio/W/arriba salta, J/X dispara, K/Mayús activa el dash y E/L lanza un pulso especial que consume 22 puntos de energía. Los fragmentos suman puntos y recuperan energía. Tres puestos de control limitan cuánto recorrido se repite después de una caída o golpe. El Custodio tiene 42 puntos de resistencia y aumenta la frecuencia y cantidad de sus proyectiles a medida que pierde energía.

El prólogo explica la señal de auxilio del Faro, un interludio desarrolla el costo del rescate de Iris y la escena del jefe presenta el conflicto final. Después de la victoria, tres tarjetas muestran la reactivación del Faro, la estabilización de la ruta dimensional y la señal de Iris. El resumen ofrece volver a jugar. La narración y los controles están detallados en [aventura-cinematica.md](aventura-cinematica.md).

## 4. Interfaz y navegación

### Menú principal

La portada utiliza una paleta oscura azul/cian, un portal dimensional dibujado y botones poligonales luminosos. Desde allí se puede iniciar o continuar una partida, elegir realidad, configurar la conexión SQL, activar o silenciar el audio, consultar información del juego y salir.

### Escena de acción

La opción **INICIAR AVENTURA CINEMÁTICA** abre Ruta del Faro en una ventana maximizada. El HUD presenta vidas, energía, puntuación, avance, fragmentos y salud del jefe. Una barra superior indica guardado y permite volver al puente. Las cinemáticas usan paneles de diálogo con avance por teclado o clic; durante la partida, Escape muestra la pausa.

### Pantalla de exploración

La escena presenta un paisaje alienígena con planeta, estructuras, agua luminosa, plataformas y rutas holográficas. Los sectores se muestran como nodos conectados. El cadete aparece sobre el mapa y camina entre nodos al desplazarse.

### Misiones e inventario

Las pestañas permiten revisar los objetivos de campaña y los objetos. Los controles de energía, análisis, purga y cambio de realidad se activan según la situación del cadete.

## 5. Persistencia y arquitectura

La aplicación separa modelos, reglas, interfaz y acceso a datos:

- `Models`: cadete, partida, mapas, misiones e inventario.
- `Services`: movimiento, análisis, recursos, energía y campaña.
- `Forms`: menú y pantallas.
- `Controls`: dibujo de la portada, botones y escena 2D.
- `AventuraCinematicaControl`: cámara lateral, física sencilla, enemigos, disparos, jefe, HUD y tarjetas narrativas.
- `ProgresoAventura`: distancia, puestos de control, vidas, puntuación, hitos de historia y estado del jefe.
- `Data`: guardado JSON y repositorio SQL Server.
- `Audio`: reproducción de la banda y los efectos WAV mediante `System.Media.SoundPlayer`.
- `Assets/Audio`: archivos WAV originales de ambiente, interfaz, viaje, escaneo, recarga, portal, misión y recurso.

El guardado local dispone de tres ranuras. SQL Server está preparado mediante el script `database/01-esquema.sql` y la clase `SqlServerRepository`. La conexión necesita configuración en cada equipo mediante `NEXUS_SQLSERVER_CONNECTION`; por eso no se incluyen contraseñas en el repositorio.

## 6. Mejoras futuras

La versión actual incluye la exploración original y una campaña inicial de acción con cierre narrativo. Se pueden ampliar más adelante las ilustraciones y animaciones por realidad, sumar nuevos niveles y jefes, ajustar la dificultad a partir de pruebas con jugadores y ofrecer reasignación de teclas y opciones adicionales de accesibilidad.

## 7. Cómo ejecutar

Abrir `NEXUS.sln` desde Visual Studio 2026 versión 18.0 o posterior, con el SDK de .NET 10 y la carga de trabajo Desarrollo de escritorio de .NET. El proyecto WinForms requiere Windows. La guía paso a paso se encuentra en [guia-clonado-y-ejecucion.md](guia-clonado-y-ejecucion.md).

## 8. Diseño de pantallas y navegación

Los siguientes wireframes documentan la jerarquía y navegación de las cuatro pantallas principales. Son bocetos textuales; la ventana ejecutable está en `NEXUS.WinForms` y tiene su propio diseño vectorial.

### Menú principal

```text
┌────────────────────────────────────────────────────────────────────────┐
│ NEXUS  /  EXPLORATION & REALITY SYSTEM                                 │
│                                                                        │
│              PORTAL DIMENSIONAL                [ INICIAR PARTIDA ]     │
│              arte vectorial                    [ CONTINUAR ]          │
│                                                 [ REALIDAD ]           │
│ Cadete: [______________]  Realidad [Alfa v]     [ AJUSTES SQL ]        │
│ [ SONIDO: ACTIVADO ]  — botón para activar o silenciar el audio          │
│ Ranura: [1 v]  estado de guardado               [ ACERCA DE ]          │
└────────────────────────────────────────────────────────────────────────┘
```

El usuario ingresa su nombre, escoge realidad y ranura, e inicia o continúa. Ajustes consulta la conexión SQL. La navegación continúa a Exploración.

### Exploración y mapa

```text
┌────────────────────────────────────────────────────────────────────────┐
│ Cadete y realidad       Energía 82%       Estabilidad 100%     MENÚ     │
├─────────────────────────────────────┬──────────────────────────────────┤
│             MAPA 3×3 ISOMÉTRICO     │ ESTADO DEL EXPLORADOR           │
│                                     │ Misión activa                    │
│                  [·]                │ Objetivos y ayuda de IRIS       │
│             [B] ─ [·] ─ [!]         │ Frecuencia [60] [ESCANEAR]      │
│          [·] ─ [@] ─ [R]            │ [RECARGAR] [PURGAR] [PORTAL]    │
│                                     │ [GUARDAR PARTIDA]                │
│ · sector  B base  R recurso  ! riesgo│                                │
└─────────────────────────────────────┴──────────────────────────────────┘
```

WASD, flechas y ratón mueven o seleccionan sectores vecinos. La matriz almacena las posiciones; la escena vectorial isométrica dibuja plataformas con profundidad aparente. El usuario vuelve al menú desde el encabezado.

### Misiones

```text
┌────────────────────────────────────────────────────────────────────────┐
│ MENÚ > MISIÓN ACTIVA: MIS-001                                          │
│ Primer contacto                                                        │
│ En Alfa: recupera la celda del depósito, analiza el sector 7 y regresa. │
│                                                                        │
│ Recurso        [x] Recuperado                                          │
│ Análisis       [ ] 1 de 1                                              │
│ Regreso        [ ] Base central                                        │
│ Recompensa     Acceso de nivel 2                                       │
│                                              [SIGUIENTE MISIÓN]         │
└────────────────────────────────────────────────────────────────────────┘
```

La pantalla Misiones muestra código, descripción, objetivos, estado y recompensa. El botón para avanzar aparece disponible tras completar y entregar la misión.

### Explorador e inventario

```text
┌────────────────────────────────────────────────────────────────────────┐
│ MENÚ > INVENTARIO                                                      │
│ CADete     Realidad Alfa     Nivel 1     Núcleo Normal                 │
│ Energía 82%  ████████░░       Estabilidad 100% ██████████              │
├──────────────────────────────────┬─────────────────────────────────────┤
│ OBJETO                           │ DETALLE                             │
│ Celda de energía         x1      │ Recupera hasta 25 puntos de energía │
│ Muestra de anomalía      x1      │ Registro de investigación           │
│                                  │ [USAR OBJETO]                        │
└──────────────────────────────────┴─────────────────────────────────────┘
```

La pestaña Inventario describe los objetos del cadete y permite consumir las celdas disponibles. La energía, estabilidad y núcleo se muestran en el encabezado del juego.

## 9. Criterios de experiencia de usuario

- Contraste alto entre fondo oscuro, texto y botones; los colores resaltan estados y zonas.
- El nombre de la pantalla y el objetivo activo aparecen antes de los controles secundarios.
- Mismos verbos y mismos nombres en mensajes, botones y documentación.
- Cada operación devuelve texto de IRIS; los rechazos explican el requisito que falta.
- Las acciones del mapa también se pueden realizar con teclado. El dibujo es vectorial y se adapta al tamaño/DPI de la ventana.
- Los botones de guardado y eliminación usan confirmación o mensaje de resultado.

## 10. Alcance y restricciones

**Prioritario e implementado:** dos realidades con nueve sectores, viaje vecino, energía, análisis, recursos, inventario, cinco misiones, tres ranuras locales, guardar/consultar/cargar/eliminar desde JSON/SQL cuando se configura, consola IRIS TCP y la aventura Ruta del Faro con combates, puestos de control, jefe final y desenlace.

**Opcional/futuro:** más niveles, jefes y campañas, reasignación de controles, perfiles con imagen, juego multijugador persistente y arte diferente para cada bioma.

**Restricciones:** aplicación de escritorio Windows Forms; SQL Server requiere instancia configurada; el mapa lógico permanece 2D 3×3. La exploración isométrica y la aventura lateral son ilustraciones vectoriales 2D; no se usa un motor de render 3D. Las escenas se escalan al tamaño de ventana, pero la resolución física depende del monitor.


