namespace MyLibrary
{
    public class Campionato
    {
        public string NomeCampionato { get; set; }
        public List<Squadra> Squadre { get; set; }
        public List<Partita> Partite { get; set; }


        public Campionato(string nomeCampionato)
        {
            NomeCampionato = nomeCampionato;
            Squadre = new List<Squadra>();
            Partite = new List<Partita>();
        }

        // 3.0
        public int ReturnVinciteSquadra(Squadra squadra)
        {
            int result = 0;
            Squadra squadraVincitore = null;

            foreach (var partita in Partite)
            {
                squadraVincitore = partita.ReturnSquadraVincitore();
                if (squadra == squadraVincitore)
                    result++;
            }

            return result;
        }

        // 4.0
        public Squadra ReturnSquadraVincitoreCampionato()
        {
            Squadra squadraVincitore = Squadre[0];

            foreach (var squadra in Squadre)
            {
                if (ReturnVinciteSquadra(squadra) > ReturnVinciteSquadra(squadraVincitore))
                    squadraVincitore = squadra;
            }

            return squadraVincitore;

        }


        public override string ToString()
        {
            return $"{NomeCampionato}";
        }
    }
}
