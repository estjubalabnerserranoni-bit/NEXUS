# NEXUS — Manual técnico y preparación para el examen H3

**Proyecto:** NEXUS — Exploration / Reality System  
**Tecnologías verificadas en el repositorio:** C#, .NET 10, Windows Forms, SQL Server opcional y audio WAV  
**Solución:** `NEXUS.sln`

Este manual describe la revisión actual del repositorio. No atribuye a la antigua versión de consola archivos que no están aquí: el archivo sin extensión `program-cs` es un prototipo gráfico anterior. El proyecto actual separa los modelos y reglas en `NEXUS.Core`, presenta la exploración y la aventura de acción con `NEXUS.WinForms`, y ejecuta una consola distribuida mediante `NEXUS.Iris`.

## I. Arquitectura y POO

### Propósito

El jugador controla un cadete que explora las realidades Alfa y Beta. Debe administrar energía y estabilidad, analizar anomalías, recuperar objetos y completar misiones. El mapa lógico es una matriz 3×3 por realidad; la interfaz WinForms la representa con una vista isométrica vectorial. La campaña lateral Ruta del Faro incorpora salto, disparo, dash, fragmentos, puestos de control y un jefe final. Una banda ambiental y efectos WAV acompañan acciones importantes y pueden silenciarse desde el menú.

### Proyectos y responsabilidades

| Proyecto/carpeta | Responsabilidad |
|---|---|
| `NEXUS.Core/Models` | `Explorador`, `Mision`, `Partida`, `ProgresoMapa`, `ProgresoAventura` y `ObjetoInventario`. |
| `NEXUS.Core/Services` | `JuegoService` valida y ejecuta las acciones; `CampanaService` define cinco misiones. |
| `NEXUS.WinForms/Forms` | `FormularioPrincipal` construye el menú y la exploración; `AventuraCinematicaForm` aloja Ruta del Faro. |
| `NEXUS.WinForms/Controls` | Dibuja la portada, los botones, el mapa isométrico y la aventura lateral. |
| `NEXUS.WinForms/Audio` | `AudioNexus` controla la banda ambiental WAV y los efectos; el menú permite silenciarlos. |
| `NEXUS.WinForms/Data` | `GuardadoLocal` maneja JSON; `SqlServerRepository` persiste por SQL Server. |
| `NEXUS.Iris` | Cliente/servidor TCP que envía comandos al mismo `JuegoService`. |
| `tests/NEXUS.Tests` | Programa de verificaciones de reglas del dominio disponible para el desarrollador. |

### Diagrama de clases

```mermaid
classDiagram
    class Explorador {
      +Nombre
      +Energia
      +GastarEnergia(cantidad)
      +Recargar()
      +AgregarObjeto(nombre, descripcion)
      +UsarObjeto(nombre)
    }
    class Mision {
      +Codigo
      +ObjetivosCumplidos
      +RegistrarAnalisis(sector, critico)
      +Completar(explorador)
    }
    class Partida {
      +Cadete
      +Misiones List~Mision~
      +ProgresoAlfa
      +ProgresoBeta
      +ProgresoAventura
      +Normalizar()
      +AvanzarMision()
    }
    class ProgresoAventura {
      +Distancia
      +PuntoControl
      +Vidas
      +Puntuacion
      +EnergiaJefe
      +Normalizar()
    }
    class ProgresoMapa {
      +Posicion
      +ZonasVisitadas bool[]
      +ZonasExploradas bool[]
    }
    class JuegoService {
      +Viajar(destino)
      +Escanear(frecuencia)
      +CambiarRealidad()
      +PurgarNucleo()
    }
    class SqlServerRepository {
      +GuardarAsync(partida)
      +CargarAsync(nombre, ranura)
      +EliminarAsync(nombre, ranura)
    }
    class AventuraCinematicaControl {
      +PresionarTecla(tecla)
      +SoltarTecla(tecla)
      +Detener()
    }
    class AventuraCinematicaForm {
      +AventuraCinematicaForm(partida)
    }
    Partida "1" *-- "1" Explorador
    Partida "1" *-- "1..*" Mision
    Partida "1" *-- "2" ProgresoMapa
    Partida "1" *-- "1" ProgresoAventura
    JuegoService "1" --> "1" Partida
    AventuraCinematicaForm --> AventuraCinematicaControl
    AventuraCinematicaControl --> Partida : actualiza progreso
    SqlServerRepository ..> Partida : guarda y carga
```

### Programación estructurada y POO

En un programa estructurado, el estado de energía, la posición y la misión podrían mantenerse en variables separadas; cada función recibiría varios parámetros y habría que recordar actualizar todas las estructuras al ejecutar una acción. En NEXUS, `Explorador` reúne el estado del cadete, `Mision` reúne requisitos y avance, `ProgresoAventura` concentra el estado del modo lateral y `JuegoService` coordina acciones sobre objetos. Esto mejora la ubicación de las reglas, aunque los modelos actuales todavía exponen varios `set` públicos; la encapsulación no es completa.

## II. Clases y objetos

- **Clase:** definición de datos y comportamiento; `Explorador` define qué estado y acciones tiene un cadete.
- **Objeto:** ejemplar creado durante el juego; `new Explorador { Nombre = "Ari" }` produce un cadete concreto.
- **Instanciación:** `new Partida()` crea el estado inicial; un inicializador asigna sus valores.
- **Campos y propiedades:** el proyecto usa propiedades automáticas como `Energia` y `Nombre`; permiten nombrar el dato y, cuando se usan `private set`, controlar cambios. En los modelos actuales hay propiedades públicas por compatibilidad con serialización y edición del prototipo.
- **Métodos:** `GastarEnergia`, `Viajar`, `RegistrarAnalisis` y `Normalizar` representan operaciones.
- **Estado de la aventura:** `Partida.ProgresoAventura` es una referencia a un objeto `ProgresoAventura`. Ese objeto agrupa distancia, puesto de control, vidas, puntuación, caídas y energía del jefe para guardar y reanudar la campaña.
- **Constructores:** `JuegoService(Partida partida)` recibe el objeto requerido, rechaza `null` y normaliza la partida. `AventuraCinematicaControl(Partida partida)` recibe la partida que actualizará. `ZonaInfo(string nombre, TipoZona tipo)` configura un sector.
- **Sobrecarga:** en esta revisión no se usa sobrecarga propia relevante en el dominio. No se debe decir que existen varias versiones de un constructor cuando el código solo muestra una. Ejemplo complementario, no integrado:

```csharp
class Coordenada
{
    public int Fila { get; }
    public int Columna { get; }

    public Coordenada() : this(0, 0) { }
    public Coordenada(int fila, int columna)
    {
        Fila = fila;
        Columna = columna;
    }
}
```

  Las dos firmas de `Coordenada` son constructores sobrecargados. El constructor sin argumentos delega al otro usando `this(0, 0)`.
- **`this` y `base`:** `this.juego = juego` distingue el campo del parámetro; los controles llaman `base.OnPaint(e)` para conservar el comportamiento heredado.
- **Descriptores de acceso:** `public` permite acceso desde otros tipos, `private` lo limita al tipo que declara el miembro y `protected` permite acceso a la clase y sus derivadas. En C# también hay combinaciones como `internal` y `protected internal`.
- **Encapsulamiento:** `ZonaInfo.Nombre` y `Tipo` solo tienen `get`; `JuegoService.Partida` solo expone lectura de la referencia. Sin embargo, `Explorador.Energia` y varias propiedades de `Partida` tienen `set` público. El método de dominio valida las operaciones normales, pero el encapsulamiento podría reforzarse en una iteración futura.

## III. Herencia, polimorfismo e interfaces

### En el código actual

- `FormularioPrincipal : Form` hereda la estructura de una ventana.
- `MapaExploracionControl : Control`, `FondoMenuControl : Control` y `BotonNeon : Button` derivan de controles de Windows Forms.
- `MapaExploracionControl.OnPaint` y `BotonNeon.OnPaint` sobrescriben (`override`) el dibujo para presentar la identidad visual de NEXUS. Windows Forms invoca el método adecuado según el tipo real del control: eso es polimorfismo en el framework.
- `VentanaEstadoNexus` y `VentanaMisionesNexus` implementan la interfaz `IPanelNexus`, que expone `Titulo` y `Actualizar(JuegoService)`. `VentanaMdiNexus` comprueba si el formulario activo implementa esa interfaz y llama a sus miembros sin depender de la clase concreta. Esta interfaz sí está integrada; no presentes el ejemplo `IRecargable` de abajo como funcionalidad del juego.

Herencia expresa una relación "es un": `AventuraCinematicaForm` es un `Form`. Composición expresa "tiene un": `Partida` contiene un `Explorador`, misiones y objetos de progreso. Una interfaz expresa un contrato que tipos distintos pueden implementar; `IPanelNexus` no obliga a heredar de una misma clase base. En la aplicación, la ventana MDI usa la interfaz para actualizar paneles sin acoplarse a sus clases concretas.

### Ejemplo complementario de `virtual`, `override` y `abstract`, no integrado al dominio de NEXUS

```csharp
abstract class Dispositivo
{
    public virtual string Estado() => "Listo";
    public abstract string Analizar();
}

sealed class Escaner : Dispositivo
{
    public override string Estado() => "Escáner activo";
    public override string Analizar() => "Anomalía registrada";
}
```

`Estado` es `virtual`: una clase derivada puede reemplazarlo. `Analizar` es `abstract`: toda clase concreta derivada debe implementarlo. Si `Dispositivo dispositivo = new Escaner();`, la llamada a `Estado()` resuelve el método de `Escaner` durante la ejecución. En el NEXUS real también hay sobrescrituras de `OnPaint` en controles WinForms; no hay que confundir eso con una clase de dominio que implemente este ejemplo.

### Ejemplo complementario de una interfaz adicional, no integrado a NEXUS

```csharp
interface IRecargable
{
    int Recargar(int energiaActual);
}

sealed class Celda : IRecargable
{
    public int Recargar(int energiaActual) => Math.Min(100, energiaActual + 25);
}
```

`Celda` implementa el contrato `IRecargable`; el consumidor puede llamar `Recargar` mediante una variable de interfaz. Este ejemplo ilustra el concepto y no forma parte del código entregado. La interfaz que sí está integrada es `IPanelNexus`.

## IV. Colecciones y LINQ

NEXUS usa `List<Mision>` para la campaña, `List<int>` para sectores específicos y `List<ObjetoInventario>` para el inventario. Es una colección genérica: guarda objetos del tipo indicado y ayuda a evitar mezclar datos incompatibles.

Ejemplos reales del modelo y del procesador de comandos IRIS:

```csharp
// Dentro de Explorador.AgregarObjeto(string nombre, ...)
ObjetoInventario? objeto = Inventario
    .FirstOrDefault(item => item.Nombre == nombre);

// Regla de Mision.ObjetivosCumplidos (fragmento)
public bool ObjetivosCumplidos =>
    (!RequiereRecurso || TieneRecurso) &&
    AnalisisCompletados >= AnalisisRequeridos &&
    AnalisisCriticosCompletados >= AnalisisCriticosRequeridos &&
    SectoresAnalisisObjetivo.All(SectoresAnalizados.Contains);
```

`FirstOrDefault` busca el primer objeto que cumpla la condición o entrega `null`; `All` devuelve `true` si todos los sectores objetivo aparecen entre los ya analizados. En `CommandProcessor`, IRIS usa `Select` y `OrderBy` para preparar la lista de misiones y usa `Where` y `Select` para mostrar objetos de inventario con cantidad positiva. La colección original no se reemplaza: LINQ produce una secuencia para mostrar.

```csharp
juego.Partida.Misiones
    .Select(mision => $"{mision.Codigo} | {mision.Nombre} | {mision.Estado}")
    .OrderBy(linea => linea, StringComparer.Ordinal);

juego.Cadete.Inventario
    .Where(objeto => objeto.Cantidad > 0)
    .Select(objeto => $"{objeto.Nombre} x{objeto.Cantidad}: {objeto.Descripcion}");
```

Con un ciclo tradicional se podría revisar cada objeto y construir el resultado paso a paso. LINQ expresa la consulta como una transformación de la colección; es legible para filtros y proyecciones. En ambos casos la regla es la misma y debe comprobarse con datos concretos.

## V. Análisis del funcionamiento

### Flujo de un viaje

```mermaid
flowchart TD
    A[El jugador selecciona un destino] --> B{¿Destino dentro de 0 a 8?}
    B -- No --> X[Rechazar sin cambiar energía]
    B -- Sí --> C{¿Es vecino ortogonal?}
    C -- No --> X
    C -- Sí --> D{¿Tiene 10 de energía?}
    D -- No --> X
    D -- Sí --> E[Restar energía y mover posición]
    E --> F[Marcar sector visitado]
    F --> G{¿Qué tipo de zona es?}
    G -- Recurso --> H[Validar misión y añadir objeto]
    G -- Anomalía --> I[Esperar frecuencia y analizar]
    G -- Base --> J[Evaluar objetivos de misión]
    G -- Vacía --> K[Registrar zona]
    H --> L[Mostrar resultado de IRIS]
    I --> L
    J --> L
    K --> L
```

### Seguimiento del estado de una partida

Ejemplo con `MIS-001`, frecuencia de escáner 60 y energía inicial 100:

| Acción | Posición | Energía | Cambio de campaña/inventario |
|---|---:|---:|---|
| Crear la partida | 0 | 100 | `MIS-001` pendiente, inventario vacío. |
| Viajar a sector 1 | 1 | 90 | El sector 1 queda visitado. |
| Viajar al depósito, sector 4 | 4 | 80 | La misión registra recurso; se agrega una celda. |
| Ir por 5 y 8 a la anomalía 7 | 7 | 50 | Los sectores intermedios quedan visitados. |
| `Escanear(60)` | 7 | 45 | Se registra un análisis normal y una muestra. |
| Regresar a la base | 0 | 15 | Si ambos objetivos se cumplieron, `Mision.Completar` aumenta el nivel una vez. |

Cada viaje cuesta 10. Un análisis crítico sobre 80 consume 20 y reduce estabilidad; este ejemplo usa análisis normal, que cuesta 5.

En Ruta del Faro, el objeto `ProgresoAventura` también cambia durante la partida:

| Situación | Distancia / control | Vidas / puntuación | Estado guardado |
|---|---|---|---|
| Nueva aventura | 0 / 0 | 5 / 0 | Prólogo pendiente; jefe con 42 puntos. |
| Recoger un fragmento | Aumenta la distancia | Aumenta la puntuación | Recupera energía y registra el fragmento. |
| Activar un puesto de control | Se registra el hito | Vidas se conservan | El guardado puede reanudar desde esa zona. |
| Derrotar al Custodio | Tramo final | Enemigo contado | Jefe derrotado; se habilita la secuencia de cierre. |

El formulario guarda el objeto `Partida` completo. `ProgresoAventura` se incluye en el JSON local y en `dbo.Partida.JsonProgreso`; el esquema SQL no necesita una tabla nueva para este modo.

### Predicción de código

```csharp
int energia = 8;
bool resultado = explorador.GastarEnergia(10);
```

Predicción: `resultado` es `false` y la energía permanece en 8. En `GastarEnergia`, la condición de energía insuficiente se evalúa antes de restar.

### Cambio de una condición

En `JuegoService.SonSectoresVecinos`, la regla suma la diferencia absoluta de fila y columna y exige que sea igual a 1. Si se cambiara a `<= 2`, podría autorizar saltos diagonales y destinos no adyacentes. La energía no corrige ese error: el dominio espacial habría cambiado.

## VI. Preparación para el examen

### Preguntas de aplicación con respuestas razonadas

1. **¿Qué diferencia hay entre `Partida` y `JuegoService`?** `Partida` modela datos del jugador y progreso; `JuegoService` contiene operaciones y reglas. Si se cambia una pantalla, los costos de viaje no deberían duplicarse en el formulario.
2. **¿Qué ocurre si se llama `GastarEnergia(0)`?** Se rechaza porque un costo no positivo no es una operación válida. La energía no cambia.
3. **¿Cómo evita NEXUS avanzar una misión con objetivos pendientes?** `Mision.ObjetivosCumplidos` verifica requisitos; `Mision.Completar` retorna `false` si la misión ya estaba terminada o si falta un requisito.
4. **¿Qué resuelve `List<Mision>` frente a un arreglo de códigos?** Permite guardar objetos `Mision` con nombre, requisitos y progreso, y recorrer o consultar la campaña con LINQ.
5. **¿Qué diferencia hay entre herencia e interfaz?** Herencia deriva de una clase base única y reutiliza/specializa su comportamiento; una clase puede implementar varios contratos de interfaz sin afirmar una relación “es un”.
6. **¿Qué ocurre si el filtro `x => x.Cantidad > 0` se elimina al mostrar inventario?** Se listarían objetos agotados. El dato no necesariamente desaparece; cambia el criterio de consulta.
7. **¿Por qué se envían parámetros a SQL Server?** Se separan los datos del texto SQL y se conserva su tipo. Concatenar el nombre del jugador en la consulta abriría una inyección y errores de formato.
8. **¿Qué hace la transacción de `GuardarAsync`?** Agrupa las actualizaciones de partida, progreso de misiones e inventario; se confirma completa o se revierte si ocurre una excepción.
9. **¿Qué información interpreta el servidor IRIS?** Recibe una línea JSON UTF-8, deserializa `Command`, valida su texto y llama al servicio de reglas. Devuelve otro objeto JSON que el cliente deserializa.
10. **¿Cómo se relaciona el progreso de Ruta del Faro con `Partida`?** `Partida` contiene un objeto `ProgresoAventura`; el control del juego modifica sus propiedades y el repositorio guarda la partida completa serializada. Así la historia y el progreso se reanudan desde la misma ranura.
11. **¿Qué diferencia hay entre un método `virtual` y uno `abstract`?** Un método `virtual` ya tiene una implementación que una derivada puede reemplazar; uno `abstract` no tiene cuerpo en la clase base y obliga a la derivada concreta a implementarlo.

### Guía rápida para explicar en voz alta

1. Nombra el objeto, sus datos y el archivo que lo define.
2. Señala quién cambia el dato y qué regla lo valida.
3. Predice el resultado antes de ejecutar el método.
4. Cambia una sola condición y explica el efecto que esperas.
5. Distingue lo implementado de los ejemplos complementarios de este manual.

## Diagnóstico de aprendizaje basado en esta conversación

Este apartado resume solo las intervenciones escritas por el estudiante en esta conversación. Las instrucciones del enunciado y las respuestas generadas por IA no se cuentan como conocimiento demostrado del estudiante.

### Fortalezas observables

- Identificó con claridad el repositorio NEXUS, las tecnologías que necesita la entrega (C#, SQL y GitHub) y la prioridad visual de la interfaz.
- Pidió que las piezas sean coherentes con su propio proyecto y detectó que un proyecto inconexo podría perjudicar la entrega.
- Solicitó conservar SQL Server y pidió que la documentación ubique el código de audio y persistencia. Esas solicitudes muestran prioridades de entrega, no demuestran por sí solas dominio técnico.

Esto muestra claridad sobre alcance y presentación; no prueba dominio de código.

### Falencias observadas

En la conversación el estudiante pidió respuestas para preguntas de audio y SQL, pero las explicaciones técnicas correspondientes fueron redactadas por IA. No aparece una explicación propia, predicción de un método, corrección de un error ni descripción de cómo funciona una clase. Por tanto, no hay base para afirmar errores conceptuales o medir mejora.

### Diagnóstico H3

| Concepto | Estado de evidencia | Motivo |
|---|---|---|
| POO y arquitectura | Evidencia insuficiente | No hay explicación propia de clases ni responsabilidades. |
| Clases, objetos y constructores | Evidencia insuficiente | No se analizó una instancia o constructor por cuenta propia. |
| Encapsulamiento | Evidencia insuficiente | No se justificaron niveles de acceso ni protección de estado. |
| Herencia y polimorfismo | Evidencia insuficiente | No se explicó un caso de `override` ni se predijo una llamada. |
| Interfaces | Evidencia insuficiente | No se describió un contrato implementado. |
| Listas genéricas y LINQ | Evidencia insuficiente | No se interpretó una consulta ni se comparó con un ciclo. |
| Modificación y predicción de código | Evidencia insuficiente | No se presentó un cambio técnico ni su resultado esperado. |

### Forma de aprender observada

La evidencia muestra que el estudiante organiza la tarea por entregables y tecnologías. No permite evaluar cómo contrasta documentación, cómo depura ni qué conceptos ya puede resolver sin ayuda.

### Cinco prioridades de estudio y ejercicio

1. **Clases y composición:** dibuja `Partida` con sus tres relaciones y explica por qué contiene `Explorador`.
2. **Constructores y encapsulamiento:** crea un constructor de prueba para `Explorador`, impide energía fuera de rango y predice qué ocurre al intentar asignar 120.
3. **Herencia y polimorfismo:** predice qué `Analizar()` se ejecuta mediante una referencia de tipo base.
4. **Interfaces:** implementa `IRecargable` en dos clases y llama el método mediante la interfaz.
5. **Listas, LINQ y reglas:** filtra las misiones incompletas; compara el resultado con un `foreach` y explica cada paso.


