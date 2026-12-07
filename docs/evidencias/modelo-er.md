# Diagrama entidad-relación implementado

Este diagrama corresponde al script `database/01-esquema.sql` y al repositorio `SqlServerRepository`. No representa tablas futuras.

```mermaid
erDiagram
    EXPLORADOR ||--o{ PARTIDA : tiene
    PARTIDA ||--o{ PROGRESO_MISION : registra
    MISION ||--o{ PROGRESO_MISION : define
    PARTIDA ||--o{ INVENTARIO : contiene
```

## Claves y reglas principales

- `Explorador.IdExplorador`, `Partida.IdPartida`, `Mision.IdMision`, `ProgresoMision.IdProgreso` e `Inventario.IdObjeto` son claves primarias.
- `Partida.IdExplorador`, `ProgresoMision.IdPartida`, `ProgresoMision.IdMision` e `Inventario.IdPartida` son claves foráneas.
- Cada perfil tiene una sola partida por ranura; el progreso no duplica la misma misión y el inventario no duplica un objeto en una partida.
- La eliminación de una partida elimina su progreso de misión e inventario mediante `ON DELETE CASCADE`.
- Restricciones `CHECK` validan ranura, energía, estabilidad, realidad, cantidad y JSON.
