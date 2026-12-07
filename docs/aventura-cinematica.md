# Ruta del Faro — aventura cinematográfica

## Propósito

Ruta del Faro amplía NEXUS con una campaña original de acción 2D lateral. Conserva al cadete, la energía, el inventario y el sistema de guardado del juego existente. El arte se dibuja con GDI+ y se adapta a la ventana; el lienzo lógico de 1360×760 mantiene legibles los elementos en pantallas grandes. La perspectiva de exploración original sigue disponible desde el menú.

La referencia a juegos de acción tipo *run-and-gun* describe el género y el ritmo. Los personajes, diálogos, escenarios, nombres y gráficos de esta campaña son propios de NEXUS.

## Historia y cierre

Una señal del Faro aparece en las lecturas de IRIS. El cadete cruza una llanura fracturada para alcanzarlo y descubre que la voz del otro lado pertenece a otra estación NEXUS aislada, cuyo guardián es el Custodio del Umbral. Durante el recorrido, Iris mantiene abierto el corredor. Cuando el núcleo comienza a colapsar, aconseja desactivar el arma y rescatarlo para evitar la destrucción de esa realidad.

La historia avanza en cuatro secuencias: prólogo antes de jugar, interludio durante el recorrido, presentación del Custodio y tres tarjetas de desenlace tras vencerlo. En el cierre, el custodio entrega su núcleo, el Faro se reactiva y las dos estaciones NEXUS comparten una ruta. El resultado muestra puntuación y estadísticas y permite repetir la aventura.

## Ciclo de juego

```mermaid
flowchart LR
    A[Leer prólogo] --> B[Correr y saltar]
    B --> C[Evitar fosas y centinelas]
    C --> D[Disparar, esquivar y recoger fragmentos]
    D --> E[Activar puesto de control]
    E --> F{¿Alcanzó el Faro?}
    F -- No --> B
    F -- Sí --> G[Combate: Custodio, tres fases]
    G --> H{¿Jefe derrotado?}
    H -- No --> G
    H -- Sí --> I[Ver desenlace y resultado]
    I --> J[Guardar o volver a jugar]
```

## Controles

| Entrada | Acción |
|---|---|
| A/D o flechas izquierda/derecha | Mover al cadete. |
| Espacio, W o flecha arriba | Saltar. Mantener puede prolongar el salto. |
| J o X | Disparo continuo mientras se mantiene. |
| K o Mayús | Dash horizontal con ventana breve de evasión. |
| E o L | Pulso especial de daño alto; consume 22 de energía. |
| Esc | Pausar o volver al juego. |
| S desde pausa | Guardar manualmente. |
| Q desde pausa | Guardar y volver al puente de NEXUS. |
| Espacio, Enter o clic durante las escenas | Avanzar el diálogo. |
| R en la pantalla final | Repetir la campaña. |

Se usan cinco vidas y tres puestos de control. Al recibir un golpe, el cadete reaparece en el punto alcanzado, conservando el avance de la campaña. Los fragmentos suman puntuación y recuperan energía. El Custodio tiene 42 puntos de resistencia y cambia el ritmo y el patrón de ataque al entrar en cada una de sus tres fases.

## Componentes

- `NEXUS.WinForms/Forms/FormularioPrincipal.cs` presenta la opción de menú y entrega la partida activa.
- `NEXUS.WinForms/Forms/AventuraCinematicaForm.cs` crea la ventana, conecta guardados y muestra avisos.
- `NEXUS.WinForms/Controls/AventuraCinematicaControl.cs` ejecuta el ciclo de animación de 16 ms, captura teclas y dibuja escena, combate, HUD e historia.
- `NEXUS.Core/Models/ProgresoAventura.cs` mantiene los datos que deben sobrevivir a un cierre.
- `NEXUS.WinForms/Audio/AudioNexus.cs` proporciona banda y efectos existentes; no se introduce una dependencia de audio externa.

## Persistencia y SQL Server

El estado nuevo vive en `Partida.ProgresoAventura`, una propiedad serializable del modelo existente. `GuardadoLocal` serializa la partida completa a JSON. `SqlServerRepository` también serializa el objeto completo en la columna `dbo.Partida.JsonProgreso`; el esquema relacional y `database/01-esquema.sql` permanecen intactos. SQL Server es opcional: sin conexión, el modo guarda localmente. Con `NEXUS_SQLSERVER_CONNECTION` configurada, cada guardado también escribe en SQL Server y el formulario informa el resultado.

Las partidas anteriores que no incluyan `ProgresoAventura` reciben un objeto nuevo al normalizarse, por lo que pueden continuar usando la aplicación. `VersionDatos` pasa a 3 para identificar el modelo actualizado.

## Alcance actual

El contenido implementado es una campaña de un nivel largo con desplazamiento, enemigos de dos tipos, obstáculos, fragmentos, efectos visuales, checkpoint y jefe final. El dibujo es vectorial 2D en GDI+, no 3D poligonal. Resolución 4K se atiende mediante escalado de interfaz y escena, pero el render se ejecuta al tamaño de la ventana. La banda y efectos dependen de los recursos WAV incluidos y del sistema de audio de Windows.

Próximos pasos opcionales: probar balance en una máquina del laboratorio, ajustar dificultad con comentarios del jugador, añadir más niveles y ofrecer opciones de remapeo de teclas y controles accesibles.

