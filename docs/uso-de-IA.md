# Registro de uso de inteligencia artificial

La IA se utilizó como herramienta de apoyo para revisar la estructura del repositorio recibido, proponer cambios en C# y SQL Server, generar documentación técnica y crear materiales de exposición. El estudiante debe revisar, compilar y poder explicar el trabajo antes de presentarlo.

## Prompts principales de esta sesión

1. Solicitud del estudiante: completar las actividades compartidas para el proyecto NEXUS con C#, SQL y GitHub, manteniendo coherencia con el repositorio proporcionado.
2. Aclaración visual del estudiante: «hazlo en 3D o 4K por favor».
3. Información proporcionada: repositorio `https://github.com/estjubalabnerserranoni-bit/NEXUS.git`, PDF de Operación Memoria y enunciados de las misiones.
4. Solicitud del estudiante: «Quiero que mejores mi NEXUS [...] que tenga una jugabilidad increíble como Cuphead, una cinemática con historia y un final bien; mantén la base de datos SQL».

## Uso y revisión

- El modo de acción se escribió como una campaña original de desplazamiento lateral; la referencia a Cuphead se tomó como guía de género, sin reutilizar sus personajes, diálogos o gráficos.
- `ProgresoAventura` se incorpora a `Partida`; el guardado serializa el objeto completo en el JSON local y la columna `dbo.Partida.JsonProgreso`. `database/01-esquema.sql` no se modificó ni requiere migración.
- La solución Release para .NET 10 compiló sin advertencias ni errores. No se ejecutaron pruebas automatizadas ni una partida completa durante esta revisión.
- Las propuestas de interfaz y el mapa SVG se identifican como diseño; no son capturas reales.
- No se simuló una sesión de SQL Server, una comunicación entre dos computadoras ni capturas fechadas de laboratorio.
- El diagnóstico H3 del manual se limita a lo que el estudiante explicó por escrito en la conversación; no atribuye al estudiante las explicaciones generadas por IA.

## Enlace a la conversación

Completar con el enlace de uso compartido de esta conversación desde la aplicación antes de entregar si el aula virtual lo solicita. No se inventa un enlace permanente.

