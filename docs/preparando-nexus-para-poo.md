# Preparando NEXUS para POO
## Mapa de elementos y análisis

**Base revisada:** los elementos descritos aparecen en el prototipo NEXUS publicado en el archivo [`program-cs`](https://github.com/estjubalabnerserranoni-bit/NEXUS/blob/main/program-cs). La tabla usa los nombres y datos de ese código.

## 1. Mapa de mi NEXUS

| Elemento | ¿Qué representa? | ¿Qué información guarda? | ¿Qué puede hacer? | ¿Qué reglas lo afectan? | ¿Con qué se relaciona? |
|---|---|---|---|---|---|
| `Explorador` | El cadete que juega y explora. | Nombre, realidad, energía, estabilidad, nivel de acceso y estado del núcleo. | Gastar energía con `GastarEnergia()` y recuperar energía y estabilidad con `Recargar()`. | No gasta energía si no tiene suficiente. La recarga limita energía y estabilidad a un máximo de 100. | Pertenece a `Partida`; `Mision` puede aumentar su nivel; `VentanaNexus` muestra y modifica su estado. |
| `Mision` | El objetivo actual, identificado como `MIS-001`. | Si recuperó un recurso, si analizó una anomalía y si ya se completó. | `Entregar(cadete)` verifica los objetivos y, si se cumplen, completa la misión y aumenta el nivel del cadete. | Solo se entrega si tiene recurso y análisis, y todavía no está completada. La recompensa se entrega una vez. | Está dentro de `Partida`; interactúa con `Explorador` y la lógica de `VentanaNexus`. |
| `Partida` | El estado de una sesión de juego. | Un `Explorador`, una `Mision`, la posición actual y un arreglo `Investigados` de nueve valores. | Mantiene los datos que la ventana usa para continuar la sesión, guardarla o cargarla. | Al cargar, la posición debe estar entre 0 y 8 y el arreglo debe tener nueve posiciones; también se comprueba que existan el cadete y la misión. | Contiene a `Explorador` y `Mision`; se usa con los mapas y el guardado JSON. |
| Mapas Alfa y Beta | Los nueve sectores de cada realidad. | Dos arreglos de nueve textos con el tipo de sector: base, vacío, recurso o anomalía. | Permiten consultar qué hay en cada posición y mostrarlo en la cuadrícula. | El mapa depende de la realidad elegida. Cada sector se identifica con una posición de 0 a 8. | Se relacionan con la realidad del `Explorador`, la posición de `Partida` y las acciones de viaje y escaneo. |
| `VentanaNexus` | La ventana principal y la interacción entre el jugador y el juego. | Controles de nombre, realidad y frecuencia; mapas; estado de `Partida`; y ubicación del archivo de guardado. | Inicia o carga partidas, permite viajar, escanear, recargar, purgar, guardar y actualizar la pantalla. | Viajar cuesta 10 de energía. Para escanear se requiere una anomalía y una frecuencia válida; el escaneo crítico consume más energía y reduce estabilidad. | Lee y modifica `Partida`, llama métodos de `Explorador` y `Mision`, y presenta mapas y estado al jugador. |

## 2. Análisis de un elemento

**Elemento seleccionado: `Mision`**

### ¿Qué información necesita para funcionar?

Necesita su código (`MIS-001`), saber si se recuperó un recurso (`TieneRecurso`), si se analizó una anomalía (`TieneAnalisis`) y si ya fue completada (`Completada`). Para entregar la recompensa, recibe un objeto `Explorador`.

### ¿Qué acciones puede realizar?

Su método `Entregar(Explorador cadete)` comprueba los objetivos. Si la misión no está completada y ya se obtuvo el recurso y se analizó una anomalía, marca `Completada` como verdadera y aumenta en uno el nivel de acceso del cadete. El método devuelve `false` cuando los requisitos no se cumplen o la misión ya fue entregada.

### ¿Qué situaciones pueden modificar su estado?

Cuando el cadete llega a un sector con un recurso, la ventana marca `TieneRecurso`. Al analizar correctamente una anomalía, marca `TieneAnalisis`. Cuando el jugador vuelve a la base, el código llama a `Entregar()`. Si ambos objetivos están listos, la misión se completa.

### ¿Con qué otros elementos necesita interactuar?

`Partida` contiene la misión actual. `VentanaNexus` modifica su progreso al viajar o analizar y llama al método de entrega al regresar a la base. `Explorador` recibe el aumento de nivel de acceso cuando la misión se completa. Los mapas indican dónde encontrar recursos y anomalías.
