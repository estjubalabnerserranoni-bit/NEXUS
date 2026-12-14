using System.Text.Json;
using NexusJuegoForms.Data;
using NexusJuegoForms.Models;
using NexusJuegoForms.Services;

namespace NexusTests;

internal static class Program
{
    private static int pruebasEjecutadas;

    private static async Task Main()
    {
        Ejecutar("No permite saltar sectores", ProbarMovimientoNoVecino);
        Ejecutar("No consume energía si no alcanza", ProbarEnergiaInsuficiente);
        Ejecutar("Completa MIS-001 con sus objetivos", ProbarMisionInicial);
        Ejecutar("El análisis crítico reduce estabilidad", ProbarAnalisisCritico);
        Ejecutar("La campaña tiene cinco misiones", ProbarCampana);
        Ejecutar("No consume recursos antes de su misión", ProbarRecursoReservado);
        Ejecutar("La purga completa la misión de ruptura", ProbarPurgaMision);
        Ejecutar("Conserva el progreso de Ruta del Faro al serializar", ProbarProgresoAventuraSerializado);
        Ejecutar("Normaliza un progreso de aventura dañado", ProbarNormalizacionAventura);
        Ejecutar("El inventario consume celdas y protege muestras", ProbarInventario);
        Ejecutar("No permite avanzar una misión incompleta", ProbarAvanceMision);
        Ejecutar("Guardado local conserva la partida completa y separa ranuras", ProbarGuardadoLocalCompleto);
        Ejecutar("Migra un guardado del prototipo anterior", ProbarMigracion);
        await ProbarSqlServerSiConfiguradoAsync();

        Console.WriteLine();
        Console.WriteLine($"Resultado: {pruebasEjecutadas} pruebas correctas.");
    }

    private static void Ejecutar(string nombre, Action prueba)
    {
        prueba();
        pruebasEjecutadas++;
        Console.WriteLine($"[OK] {nombre}");
    }

    private static void Verificar(bool condicion, string mensaje)
    {
        if (!condicion)
            throw new InvalidOperationException("PRUEBA FALLIDA: " + mensaje);
    }

    private static JuegoService CrearJuego(string realidad = "Alfa", int energia = 100)
    {
        Partida partida = new()
        {
            Cadete = new Explorador
            {
                Nombre = "Cadete de prueba",
                RealidadActual = realidad,
                Energia = energia,
                Estabilidad = 100
            },
            Misiones = CampanaService.CrearCampana(),
            IndiceMisionActual = realidad == "Beta" ? 1 : 0
        };

        return new JuegoService(partida);
    }

    private static void ProbarMovimientoNoVecino()
    {
        JuegoService juego = CrearJuego();
        ResultadoAccion resultado = juego.Viajar(4);

        Verificar(!resultado.Exito, "No debería viajar directamente de 0 a 4.");
        Verificar(juego.Cadete.Energia == 100, "El viaje inválido no debe gastar energía.");
    }

    private static void ProbarEnergiaInsuficiente()
    {
        JuegoService juego = CrearJuego(energia: 5);
        ResultadoAccion resultado = juego.Viajar(1);

        Verificar(!resultado.Exito, "El viaje debería rechazarse con 5 puntos.");
        Verificar(juego.Cadete.Energia == 5, "La energía no debe cambiar cuando se rechaza la acción.");
    }

    private static void ProbarMisionInicial()
    {
        JuegoService juego = CrearJuego();

        Verificar(juego.Viajar(1).Exito, "No pudo entrar al sector 1.");
        Verificar(juego.Viajar(4).Exito, "No pudo llegar al depósito de recursos.");
        Verificar(juego.Partida.MisionActual.TieneRecurso, "No registró el recurso requerido.");

        Verificar(juego.Viajar(5).Exito, "No pudo continuar al sector 5.");
        Verificar(juego.Viajar(8).Exito, "No pudo continuar al sector 8.");
        Verificar(juego.Viajar(7).Exito, "No pudo llegar a la anomalía.");
        Verificar(juego.Escanear(60).Exito, "El análisis normal debería funcionar.");

        Verificar(juego.Viajar(6).Exito, "No pudo regresar por el sector 6.");
        Verificar(juego.Viajar(3).Exito, "No pudo regresar por el sector 3.");
        Verificar(juego.Viajar(0).Exito, "No pudo regresar a la base.");

        Verificar(juego.Partida.MisionActual.Completada, "MIS-001 debería quedar completada.");
        Verificar(juego.Cadete.NivelAcceso == 2, "La recompensa debe aumentar el nivel de acceso.");
        Verificar(juego.AvanzarMision().Exito, "No pudo avanzar a MIS-002.");
        Verificar(juego.Partida.IndiceMisionActual == 1, "El índice de misión no avanzó.");
    }

    private static void ProbarAnalisisCritico()
    {
        JuegoService juego = CrearJuego("Beta", 100);
        Verificar(juego.Viajar(1).Exito, "No pudo entrar al sector de anomalía de Beta.");

        ResultadoAccion resultado = juego.Escanear(90);

        Verificar(resultado.Exito, "El análisis crítico debería funcionar.");
        Verificar(juego.Cadete.Energia == 70, "El viaje cuesta 10 y el análisis crítico cuesta 20.");
        Verificar(juego.Cadete.Estabilidad == 80, "El análisis crítico debe reducir estabilidad en 20.");
        Verificar(juego.Cadete.NucleoInestable, "El núcleo debe marcarse como inestable.");
        Verificar(juego.Partida.MisionActual.AnalisisCriticosCompletados == 1,
            "La misión debe registrar un análisis crítico.");
    }

    private static void ProbarCampana()
    {
        JuegoService juego = CrearJuego();
        Verificar(juego.Partida.Misiones.Count == 5, "La campaña debe tener cinco misiones.");
        Verificar(juego.Partida.Misiones[0].Codigo == "MIS-001", "La primera misión debe ser MIS-001.");
        Verificar(juego.Partida.Misiones[4].Codigo == "MIS-005", "La última misión debe ser MIS-005.");
    }

    private static void ProbarRecursoReservado()
    {
        JuegoService juego = CrearJuego("Beta", 100);

        Verificar(juego.Viajar(1).Exito, "No pudo salir de la base.");
        Verificar(juego.Viajar(4).Exito, "No pudo llegar al sector intermedio.");
        Verificar(juego.Viajar(5).Exito, "No pudo llegar al depósito.");

        Verificar(!juego.Partida.ZonasExploradas[5],
            "El depósito de MIS-003 no debe agotarse durante MIS-002.");
        Verificar(!juego.Partida.MisionActual.TieneRecurso,
            "MIS-002 no debe recibir un recurso que no forma parte de su objetivo.");

        // Simula el inicio de MIS-003 para comprobar que el depósito sigue disponible.
        juego.Partida.PosicionActual = 0;
        juego.Partida.IndiceMisionActual = 2;
        Verificar(juego.Viajar(1).Exito, "No pudo iniciar la ruta de MIS-003.");
        Verificar(juego.Viajar(4).Exito, "No pudo cruzar el sector intermedio.");
        Verificar(juego.Viajar(5).Exito, "No pudo recuperar el depósito reservado.");

        Verificar(juego.Partida.MisionActual.TieneRecurso,
            "MIS-003 debe poder recuperar el recurso reservado.");
        Verificar(juego.Partida.ZonasExploradas[5],
            "El depósito debe marcarse explorado después de la recolección correcta.");
    }

    private static void ProbarPurgaMision()
    {
        JuegoService juego = CrearJuego("Beta", 100);
        juego.Partida.IndiceMisionActual = 3;
        Mision mision = juego.Partida.MisionActual;
        mision.AnalisisCompletados = 2;
        mision.AnalisisCriticosCompletados = 1;
        mision.SectoresAnalizados.Add(6);
        mision.SectoresAnalizados.Add(8);
        juego.Cadete.NucleoInestable = true;

        ResultadoAccion resultado = juego.PurgarNucleo();

        Verificar(resultado.Exito, "La purga debe realizarse en la base.");
        Verificar(mision.PurgaRealizada, "La misión debe registrar la purga.");
        Verificar(mision.Completada, "La misión debe completarse al cumplir los demás objetivos y purgar.");
        Verificar(juego.Cadete.NivelAcceso == 2, "La recompensa debe aumentar el nivel de acceso.");
    }

    private static void ProbarProgresoAventuraSerializado()
    {
        JuegoService juego = CrearJuego();
        ProgresoAventura original = juego.Partida.ProgresoAventura;
        original.PrologoCompletado = true;
        original.InterludioCompletado = true;
        original.PresentacionJefeVista = true;
        original.Distancia = 4180;
        original.PuntoControl = 2;
        original.Vidas = 3;
        original.Puntuacion = 1250;
        original.EnemigosDerrotados = 7;
        original.Caidas = 1;
        original.EnergiaJefe = 18;

        string json = JsonSerializer.Serialize(juego.Partida);
        Partida? copia = JsonSerializer.Deserialize<Partida>(json);
        Verificar(copia != null, "No se pudo reconstruir la partida serializada.");
        copia!.Normalizar();

        ProgresoAventura guardado = copia.ProgresoAventura;
        Verificar(guardado.PrologoCompletado, "Se perdió el estado del prólogo.");
        Verificar(guardado.InterludioCompletado, "Se perdió el estado del interludio.");
        Verificar(guardado.PresentacionJefeVista, "Se perdió la presentación del jefe.");
        Verificar(guardado.Distancia == 4180, "No conservó la distancia de la aventura.");
        Verificar(guardado.PuntoControl == 2, "No conservó el punto de control.");
        Verificar(guardado.Vidas == 3, "No conservó las vidas.");
        Verificar(guardado.Puntuacion == 1250, "No conservó la puntuación.");
        Verificar(guardado.EnemigosDerrotados == 7, "No conservó los enemigos derrotados.");
        Verificar(guardado.EnergiaJefe == 18, "No conservó la energía del jefe.");
    }

    private static void ProbarNormalizacionAventura()
    {
        ProgresoAventura progreso = new()
        {
            Distancia = 9000,
            PuntoControl = 9,
            Vidas = 0,
            Puntuacion = -50,
            EnemigosDerrotados = -3,
            Caidas = -2,
            EnergiaJefe = 90,
            FinalCompletado = true,
            JefeDerrotado = false
        };

        progreso.Normalizar();

        Verificar(progreso.Distancia == 6200, "La distancia debe limitarse al final del mundo.");
        Verificar(progreso.PuntoControl == 3, "El punto de control debe limitarse a 3.");
        Verificar(progreso.Vidas == 1, "Las vidas deben quedar dentro del rango permitido.");
        Verificar(progreso.Puntuacion == 0, "La puntuación no puede ser negativa.");
        Verificar(progreso.EnemigosDerrotados == 0, "El contador de enemigos no puede ser negativo.");
        Verificar(progreso.Caidas == 0, "El contador de caídas no puede ser negativo.");
        Verificar(progreso.JefeDerrotado, "Completar el final debe marcar al jefe como derrotado.");
        Verificar(progreso.EnergiaJefe == 0, "Un jefe derrotado debe tener energía cero.");
    }

    private static void ProbarInventario()
    {
        Explorador explorador = new()
        {
            Nombre = "Cadete QA",
            Energia = 80
        };
        explorador.AgregarObjeto("Celda de energía", "Recupera energía.");
        explorador.AgregarObjeto("Muestra de anomalía", "Material de investigación.");

        bool muestraUsada = explorador.UsarObjeto("Muestra de anomalía", out _);
        Verificar(!muestraUsada, "Una muestra de anomalía no debe consumirse como energía.");

        bool celdaUsada = explorador.UsarObjeto("Celda de energía", out _);
        Verificar(celdaUsada, "La celda debe poder utilizarse.");
        Verificar(explorador.Energia == 100, "La energía no debe superar 100.");
        Verificar(explorador.Inventario.Single(x => x.Nombre == "Celda de energía").Cantidad == 0,
            "La celda utilizada debe descontarse del inventario.");
        Verificar(explorador.Inventario.Single(x => x.Nombre == "Muestra de anomalía").Cantidad == 1,
            "La muestra debe permanecer en el inventario.");

        bool segundaCelda = explorador.UsarObjeto("Celda de energía", out _);
        Verificar(!segundaCelda, "No debe utilizar una celda que ya no existe.");
    }

    private static void ProbarAvanceMision()
    {
        JuegoService juego = CrearJuego();

        Verificar(!juego.Partida.AvanzarMision(),
            "No debe avanzar si la misión actual no está completada.");

        juego.Partida.MisionActual.Completada = true;
        Verificar(juego.Partida.AvanzarMision(),
            "Debe avanzar cuando la misión está completada.");
        Verificar(juego.Partida.IndiceMisionActual == 1,
            "El índice de campaña debe avanzar exactamente una posición.");
    }

    private static void ProbarGuardadoLocalCompleto()
    {
        string carpetaTemporal = Path.Combine(
            Path.GetTempPath(), "NEXUS-QA-" + Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(carpetaTemporal);

        try
        {
            JuegoService juego = CrearJuego("Beta", 73);
            juego.Partida.NumeroRanura = 1;
            juego.Cadete.Estabilidad = 64;
            juego.Cadete.NucleoInestable = true;
            juego.Partida.ProgresoBeta.Posicion = 5;
            juego.Partida.ProgresoBeta.ZonasVisitadas[5] = true;
            juego.Partida.ProgresoBeta.ZonasExploradas[5] = true;
            juego.Partida.ProgresoAventura.PrologoCompletado = true;
            juego.Partida.ProgresoAventura.Distancia = 2300;
            juego.Partida.ProgresoAventura.Vidas = 4;
            juego.Partida.ProgresoAventura.Puntuacion = 840;
            juego.Cadete.AgregarObjeto("Celda de energía", "Recarga de prueba.");
            juego.Cadete.AgregarObjeto("Muestra de anomalía", "Muestra de prueba.");

            GuardadoLocal.Guardar(juego.Partida, carpetaTemporal);

            Verificar(GuardadoLocal.ExistePartida(1, carpetaTemporal),
                "El archivo de la ranura 1 debe existir después de guardar.");

            Partida? recuperada = GuardadoLocal.Cargar(1, carpetaTemporal);
            Verificar(recuperada != null, "Debe recuperar la ranura guardada.");

            Verificar(recuperada!.Cadete.Nombre == juego.Cadete.Nombre,
                "Debe conservar el nombre del cadete.");
            Verificar(recuperada.Cadete.Energia == 73,
                "Debe conservar la energía del cadete.");
            Verificar(recuperada.Cadete.Estabilidad == 64,
                "Debe conservar la estabilidad.");
            Verificar(recuperada.Cadete.NucleoInestable,
                "Debe conservar el estado del núcleo.");
            Verificar(recuperada.Cadete.RealidadActual == "Beta",
                "Debe conservar la realidad actual.");
            Verificar(recuperada.ProgresoBeta.Posicion == 5,
                "Debe conservar la posición del mapa Beta.");
            Verificar(recuperada.ProgresoAventura.PrologoCompletado,
                "Debe conservar el prólogo de Ruta del Faro.");
            Verificar(recuperada.ProgresoAventura.Distancia == 2300,
                "Debe conservar la distancia de la aventura.");
            Verificar(recuperada.ProgresoAventura.Vidas == 4,
                "Debe conservar las vidas de la aventura.");
            Verificar(recuperada.ProgresoAventura.Puntuacion == 840,
                "Debe conservar la puntuación de la aventura.");
            Verificar(recuperada.Cadete.Inventario.Count == 2,
                "Debe conservar los objetos del inventario.");

            Partida segunda = new()
            {
                NumeroRanura = 2,
                Cadete = new Explorador
                {
                    Nombre = "Segundo cadete",
                    RealidadActual = "Alfa",
                    Energia = 41
                },
                Misiones = CampanaService.CrearCampana()
            };
            GuardadoLocal.Guardar(segunda, carpetaTemporal);

            Partida? ranuraDos = GuardadoLocal.Cargar(2, carpetaTemporal);
            Verificar(ranuraDos?.Cadete.Nombre == "Segundo cadete",
                "La ranura 2 debe contener su propia partida.");
            Verificar(GuardadoLocal.Cargar(1, carpetaTemporal)?.Cadete.Nombre == juego.Cadete.Nombre,
                "Guardar la ranura 2 no debe sobrescribir la ranura 1.");

            Verificar(GuardadoLocal.Eliminar(1, carpetaTemporal),
                "Debe poder eliminar la ranura 1.");
            Verificar(!GuardadoLocal.ExistePartida(1, carpetaTemporal),
                "La ranura 1 debe quedar vacía tras eliminarla.");
            Verificar(GuardadoLocal.ExistePartida(2, carpetaTemporal),
                "Eliminar la ranura 1 no debe borrar la ranura 2.");

            bool rechazoRanuraInvalida = false;
            try
            {
                GuardadoLocal.ExistePartida(4, carpetaTemporal);
            }
            catch (ArgumentOutOfRangeException)
            {
                rechazoRanuraInvalida = true;
            }
            Verificar(rechazoRanuraInvalida, "Debe rechazar números de ranura fuera del rango 1–3.");
        }
        finally
        {
            if (Directory.Exists(carpetaTemporal))
                Directory.Delete(carpetaTemporal, recursive: true);
        }
    }

    private static async Task ProbarSqlServerSiConfiguradoAsync()
    {
        if (!SqlServerRepository.EstaConfigurado)
        {
            Console.WriteLine("[SKIP] SQL Server: define NEXUS_SQLSERVER_CONNECTION para ejecutar la prueba de integración.");
            return;
        }

        string nombre = "QA-" + Guid.NewGuid().ToString("N")[..16];
        SqlServerRepository repositorio = new();
        bool creada = false;

        try
        {
            await repositorio.ProbarConexionAsync();

            Partida partida = new()
            {
                NumeroRanura = 1,
                Cadete = new Explorador
                {
                    Nombre = nombre,
                    RealidadActual = "Beta",
                    Energia = 61,
                    Estabilidad = 79,
                    NivelAcceso = 3
                },
                Misiones = CampanaService.CrearCampana()
            };
            partida.ProgresoAventura.PrologoCompletado = true;
            partida.ProgresoAventura.Distancia = 1750;
            partida.ProgresoAventura.Puntuacion = 510;
            partida.Cadete.AgregarObjeto("Fragmento del Faro", "Objeto de QA.");

            await repositorio.GuardarAsync(partida);
            creada = true;

            Partida? recuperada = await repositorio.CargarAsync(nombre, 1);
            Verificar(recuperada != null, "SQL Server debe recuperar la partida guardada.");
            Verificar(recuperada!.Cadete.Nombre == nombre, "SQL debe conservar el explorador.");
            Verificar(recuperada.Cadete.Energia == 61, "SQL debe conservar la energía.");
            Verificar(recuperada.ProgresoAventura.Distancia == 1750,
                "SQL debe conservar el progreso de Ruta del Faro.");
            Verificar(recuperada.Cadete.Inventario.Any(x => x.Nombre == "Fragmento del Faro"),
                "SQL debe conservar el inventario.");

            string? resumen = await repositorio.ObtenerResumenAsync(nombre, 1);
            Verificar(!string.IsNullOrWhiteSpace(resumen) && resumen.Contains(nombre),
                "SQL debe devolver el resumen de la ranura.");

            Console.WriteLine("[OK] SQL Server: conexión, guardar, cargar y consultar resumen.");
            pruebasEjecutadas++;
        }
        finally
        {
            if (creada)
            {
                bool eliminada = await repositorio.EliminarAsync(nombre, 1);
                Verificar(eliminada, "La prueba SQL debe limpiar su partida temporal.");
            }
        }
    }

    private static void ProbarMigracion()
    {
        const string jsonAnterior = """
        {
          "Cadete": {
            "Nombre": "Cadete antiguo",
            "RealidadActual": "Alfa",
            "Energia": 55,
            "Estabilidad": 80,
            "NivelAcceso": 1,
            "NucleoInestable": false
          },
          "Mision": {
            "Codigo": "MIS-001",
            "TieneRecurso": true,
            "TieneAnalisis": true,
            "Completada": true
          },
          "Posicion": 4,
          "Investigados": [false, false, false, false, true, false, false, true, false]
        }
        """;

        Partida? partida = JsonSerializer.Deserialize<Partida>(jsonAnterior);
        Verificar(partida != null, "No pudo leer la partida anterior.");

        partida!.Normalizar();

        Verificar(partida.Misiones.Count == 5, "No creó la nueva campaña.");
        Verificar(partida.IndiceMisionActual == 1, "La misión completada debe migrarse.");
        Verificar(partida.ProgresoAlfa.Posicion == 4, "No conservó la posición antigua.");
        Verificar(partida.ProgresoAlfa.ZonasExploradas[7],
            "No conservó los sectores investigados.");
    }
}
