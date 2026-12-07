namespace NexusJuegoForms.Models;

/// <summary>
/// Estado persistente del modo de aventura. Se serializa dentro de la partida
/// JSON existente, por lo que también queda almacenado en SQL Server sin
/// modificar el esquema relacional.
/// </summary>
public sealed class ProgresoAventura
{
    public bool PrologoCompletado { get; set; }
    public bool InterludioCompletado { get; set; }
    public bool PresentacionJefeVista { get; set; }
    public float Distancia { get; set; }
    public int PuntoControl { get; set; }
    public int Vidas { get; set; } = 5;
    public int Puntuacion { get; set; }
    public int EnemigosDerrotados { get; set; }
    public int Caidas { get; set; }
    public int EnergiaJefe { get; set; } = 42;
    public bool JefeDerrotado { get; set; }
    public bool FinalCompletado { get; set; }

    public void Normalizar()
    {
        Distancia = Math.Clamp(Distancia, 0f, 6200f);
        PuntoControl = Math.Clamp(PuntoControl, 0, 3);
        Vidas = Math.Clamp(Vidas, 1, 5);
        Puntuacion = Math.Max(0, Puntuacion);
        EnemigosDerrotados = Math.Max(0, EnemigosDerrotados);
        Caidas = Math.Max(0, Caidas);
        if (FinalCompletado)
            JefeDerrotado = true;
        EnergiaJefe = JefeDerrotado ? 0 : Math.Clamp(EnergiaJefe, 1, 42);
    }
}

