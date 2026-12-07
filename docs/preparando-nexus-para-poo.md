# Preparando NEXUS para POO

Este mapa de elementos se basa en las clases que actualmente están en `NEXUS.Core` y `NEXUS.WinForms`. El archivo `program-cs` conserva un prototipo anterior; la versión original de consola del Hito 2 no está incluida en el repositorio recibido.

## 1. Mapa de elementos reales

| Elemento | ¿Qué representa? | ¿Qué información guarda? | ¿Qué puede hacer? | ¿Qué reglas lo afectan? | ¿Con qué se relaciona? |
|---|---|---|---|---|---|
| `Explorador` | Cadete controlado por el jugador. | Nombre, realidad actual, energía, estabilidad, nivel, estado del núcleo e inventario `List<ObjetoInventario>`. | Gastar energía, recargar, agregar un objeto, consumir una celda. | Energía y estabilidad se limitan a 0–100; no consume una celda si no existe o la energía ya está al máximo. | Pertenece a `Partida`; usa objetos y participa en `Mision`. |
| `Mision` | Objetivo de campaña. | Código, nombre, realidad, recompensa, requisitos y progreso de recursos, análisis, purga y visita. | Registrar análisis, verificar requisitos y completar con recompensa de nivel. | La recompensa se entrega solo una vez y únicamente si `ObjetivosCumplidos` es verdadero. | Está en `Partida.Misiones`; la administra `JuegoService` y la configura `CampanaService`. |
| `Partida` | Estado persistible de una sesión de juego. | Ranura, cadete, lista de misiones, índice actual y progreso de Alfa y Beta. | Normalizar datos antiguos, calcular misión y mapa actuales, avanzar si la misión terminó. | El índice se mantiene dentro del rango; la progresión cambia solo después de completar la misión. | Contiene `Explorador`, `Mision` y dos objetos `ProgresoMapa`; la usan servicios y repositorios. |
| `ProgresoMapa` | Estado de una realidad en una partida. | Posición y arreglos de 9 sectores visitados y explorados. | Normalizar tamaños y asegurar que la posición actual quede marcada como visitada. | La posición válida está entre 0 y 8; cada realidad conserva su propia cuadrícula. | Se asocia con `Partida`; `JuegoService` lo modifica y el mapa lo dibuja. |
| `JuegoService` | Reglas de exploración y campaña. | Referencia a `Partida`, catálogo de sectores y realidad actual. | Viajar, escanear, recargar, purgar, usar portal, usar objetos y avanzar misión. | Valida vecindad, tipo de zona, energía, frecuencia, realidad objetivo y estado de misión. | Recibe modelos; lo invocan el formulario WinForms y el procesador IRIS. |
| `SqlServerRepository` | Acceso a partidas SQL Server. | Cadena de conexión; no guarda secretos en el repositorio. | Probar conexión, guardar y recuperar partida, listar resumen de ranura y eliminar partida. | Parámetros SQL para datos, transacción para el guardado y rangos válidos de ranura. | Persiste `Partida`, `Explorador`, `Mision` e `Inventario` en el esquema de `database/01-esquema.sql`. |

## 2. Análisis de `Partida`

**Elemento seleccionado:** `Partida`.

**¿Qué información necesita para funcionar?** Necesita un `Explorador`, una lista ordenada de misiones, el índice de la misión activa, un progreso de mapa para Alfa y otro para Beta, y el número de ranura. Si carga un JSON antiguo, puede recibir campos heredados como `Mision`, `Posicion` e `Investigados`.

**¿Qué acciones puede realizar?** `Normalizar()` completa valores ausentes, corrige la realidad y posición, adapta datos del guardado anterior y mantiene el índice válido. `AvanzarMision()` solo incrementa el índice cuando la misión actual está completada. Las propiedades calculadas exponen la misión, realidad y mapa actuales.

**¿Qué situaciones modifican su estado?** Viajar cambia la posición y marca sectores; encontrar un recurso modifica la misión y el inventario; escanear actualiza progreso y energía; cambiar de realidad elige el otro objeto `ProgresoMapa`; guardar y cargar serializan o reconstruyen el objeto.

**¿Con qué elementos interactúa?** Contiene `Explorador`, `List<Mision>` y dos `ProgresoMapa`. `JuegoService` aplica las reglas; `GuardadoLocal` serializa JSON; `SqlServerRepository` guarda el estado y sus filas relacionadas.

**Relación en el programa:** `FormularioPrincipal` crea una `Partida`, la entrega a `JuegoService` y dibuja el estado. La interfaz no debe calcular por su cuenta el costo del viaje ni si una misión está completa; consulta el resultado del servicio.
