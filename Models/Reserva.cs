namespace SistemaReservasSalas.Models;

public class Reserva
{
    public int ReservaId { get; set; }
    public string NomeUsuario { get; set; } = "";
    public DateTime Data { get; set; }

    public int SalaId { get; set; }
    public Sala? Sala { get; set; }
}
