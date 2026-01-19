using MyLibrary;
public class Program
{
    public static void Main(string[] args)
    {
        /*
         // 5.0
        Console.WriteLine("Inserisci Id: ");
        int IdInserito = int.Parse(Console.ReadLine());
        Console.WriteLine("Inserisci il nome della squadra: ");
        string NomeSquadra = Console.ReadLine();
        */

        Squadra sq1 = new Squadra(13, "Falchi");
        Squadra sq2 = new Squadra(24, "Mucche");
        
        Partita p1 = new Partita(sq1, sq2, new DateTime(2025, 2, 1), 24, 21);
        Partita p2 = new Partita(sq2, sq1, new DateTime(2025, 2, 2), 27, 24);
        Partita p3 = new Partita(sq1, sq2, new DateTime(2025, 2, 3), 25, 28);
        Partita p4 = new Partita(sq2, sq1, new DateTime(2025, 2, 3), 25, 22);


        Campionato c1 = new Campionato("Campionato di Pallavolo");

        c1.Squadre.Add(sq1);
        c1.Squadre.Add(sq2);

        c1.Partite.Add(p1);
        c1.Partite.Add(p2);
        c1.Partite.Add(p3);
        c1.Partite.Add(p4);

        int VinciteSq1 = c1.ReturnVinciteSquadra(sq1);
        int VinciteSq2 = c1.ReturnVinciteSquadra(sq2);

        Console.WriteLine($"Vincite squadra 1: {VinciteSq1}");
        Console.WriteLine($"Vincite squadra 2: {VinciteSq2}");
        Console.WriteLine();
        Console.WriteLine("Vincitore del campionato: " + c1.ReturnSquadraVincitoreCampionato());






    }
}
