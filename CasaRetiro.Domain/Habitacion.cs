namespace CasaRetiro.Domain;

public class Habitacion
{
    public int Id { get; set; }
    public string Numero { get; set; } = "";
    public int Capacidad { get; set; }
    public bool Disponible { get; set; }
}