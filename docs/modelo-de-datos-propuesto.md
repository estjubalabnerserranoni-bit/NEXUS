# Modelo de datos de NEXUS para SQL Server

El esquema implementado está en [`database/01-esquema.sql`](../database/01-esquema.sql). Contiene cinco tablas relacionadas y 28 columnas, incluyendo claves, restricciones y atributos del juego.

## Entidades y atributos

| Entidad | Atributos principales | Uso |
|---|---|---|
| `Explorador` | `IdExplorador`, `Nombre`, `FechaRegistro` | Perfil identificable del jugador. |
| `Partida` | `IdPartida`, `IdExplorador`, `NumeroRanura`, `FechaGuardado`, `Energia`, `Estabilidad`, `NivelAcceso`, `RealidadActual`, `JsonProgreso` | Una de tres ranuras de un cadete y su estado completo. |
| `Mision` | `IdMision`, `Codigo`, `Nombre`, `Descripcion`, `RealidadObjetivo`, `Recompensa` | Catálogo de metas de la campaña. |
| `ProgresoMision` | `IdProgreso`, `IdPartida`, `IdMision`, `Estado`, `DatosJson` | Avance de una misión concreta dentro de una partida. |
| `Inventario` | `IdObjeto`, `IdPartida`, `Nombre`, `Descripcion`, `Cantidad` | Objetos reunidos por partida. |

El diseño contiene más de 15 atributos propios del juego: ranura, energía, estabilidad, nivel, realidad, progreso de campaña, estado de misión, recompensa, objetos y cantidades, entre otros. Las claves y las fechas complementan esos datos para mantener identidad y trazabilidad.

## Diagrama entidad-relación

```mermaid
erDiagram
    EXPLORADOR ||--o{ PARTIDA : tiene
    PARTIDA ||--o{ PROGRESOMISION : registra
    MISION ||--o{ PROGRESOMISION : define
    PARTIDA ||--o{ INVENTARIO : contiene
```

- Un perfil puede tener varias partidas.
- Una partida puede guardar el avance de varias misiones.
- Cada registro de progreso referencia una misión del catálogo.
- Una partida puede incluir varios objetos.

## Integridad de datos

`Partida` tiene una clave foránea a `Explorador`, una restricción única por perfil y ranura, y validaciones para ranura 1–3, energía 0–100, estabilidad 0–100, realidades Alfa/Beta y JSON válido. `ProgresoMision` y `Inventario` dependen de `Partida` con borrado en cascada. Las misiones tienen códigos únicos; una combinación partida/misión no se duplica.

## Guardado y recuperación

`SqlServerRepository.GuardarAsync` actualiza la fila de `Partida` y vuelve a escribir las filas de progreso e inventario en una transacción. `JsonProgreso` permite reconstruir el objeto `Partida` completo, mientras las tablas relacionadas permiten inspeccionar misiones y objetos mediante SQL. Las búsquedas y borrados usan parámetros.

La cadena se lee desde `NEXUS_SQLSERVER_CONNECTION`. La aplicación mantiene además tres ranuras JSON locales. Consulta [la guía de Operación Memoria](operacion-memoria.md) y [la configuración SQL](../database/README.md).
