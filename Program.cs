using SistemaReservasSalas.Data;
using SistemaReservasSalas.Models;
using Microsoft.EntityFrameworkCore;

using var db = new AppDbContext();
db.Database.EnsureCreated();

bool executando = true;
while (executando)
{
    Console.WriteLine("\n=== Sistema de Reservas de Salas ===");
    Console.WriteLine("1. Cadastrar Sala");
    Console.WriteLine("2. Listar Salas");
    Console.WriteLine("3. Fazer Reserva");
    Console.WriteLine("4. Listar Reservas");
    Console.WriteLine("5. Cancelar Reserva");
    Console.WriteLine("6. Sair");
    Console.Write("Escolha: ");
    var opcao = Console.ReadLine();

    switch (opcao)
    {
        case "1":
            Console.Write("Nome da sala: ");
            var nome = Console.ReadLine();
            Console.Write("Capacidade: ");
            int capacidade = int.Parse(Console.ReadLine()!);
            db.Salas.Add(new Sala { Nome = nome!, Capacidade = capacidade });
            db.SaveChanges();
            Console.WriteLine("Sala cadastrada!");
            break;

        case "2":
            var salas = db.Salas.ToList();
            if (salas.Count == 0) Console.WriteLine("Nenhuma sala cadastrada.");
            else salas.ForEach(s => Console.WriteLine($"{s.SalaId} - {s.Nome} (Capacidade: {s.Capacidade})"));
            break;

        case "3":
            var salasDisponiveis = db.Salas.ToList();
            if (!salasDisponiveis.Any())
            {
                Console.WriteLine("Não há salas disponíveis.");
                break;
            }
            Console.WriteLine("Salas disponíveis:");
            salasDisponiveis.ForEach(s => Console.WriteLine($"{s.SalaId} - {s.Nome}"));
            Console.Write("Digite o ID da sala: ");
            int salaId = int.Parse(Console.ReadLine()!);

            var salaEscolhida = db.Salas.Find(salaId);
            if (salaEscolhida == null)
            {
                Console.WriteLine("Sala não encontrada.");
                break;
            }

            Console.Write("Seu nome: ");
            string usuario = Console.ReadLine()!;
            Console.Write("Data da reserva (dd/mm/yyyy): ");
            DateTime data = DateTime.Parse(Console.ReadLine()!);

            var conflito = db.Reservas.Any(r => r.SalaId == salaId && r.Data.Date == data.Date);
            if (conflito)
            {
                Console.WriteLine("Já existe uma reserva para essa sala nesta data.");
                break;
            }

            db.Reservas.Add(new Reserva { NomeUsuario = usuario, Data = data, SalaId = salaId });
            db.SaveChanges();
            Console.WriteLine("Reserva feita com sucesso!");
            break;

        case "4":
            var reservas = db.Reservas.Include(r => r.Sala).ToList();
            if (reservas.Count == 0) Console.WriteLine("Nenhuma reserva encontrada.");
            else reservas.ForEach(r => Console.WriteLine($"{r.ReservaId} - {r.NomeUsuario} reservou {r.Sala!.Nome} em {r.Data:dd/MM/yyyy}"));
            break;

        case "5":
            Console.Write("Digite o ID da reserva para cancelar: ");
            int idReserva = int.Parse(Console.ReadLine()!);
            var reserva = db.Reservas.Find(idReserva);
            if (reserva != null)
            {
                db.Reservas.Remove(reserva);
                db.SaveChanges();
                Console.WriteLine("Reserva cancelada.");
            }
            else Console.WriteLine("Reserva não encontrada.");
            break;

        case "6":
            executando = false;
            break;

        default:
            Console.WriteLine("Opção inválida.");
            break;
    }
}
