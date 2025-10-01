namespace SistemaReservasSalas.Models;

public class Sala
{
    public int SalaId { get; set; }
    public string Nome { get; set; } = "";
    public int Capacidade { get; set; }

    public List<Reserva> Reservas { get; set; } = new();
}
