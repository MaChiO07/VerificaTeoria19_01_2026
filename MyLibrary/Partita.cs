using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyLibrary
{
    public class Partita
    {

        public Squadra GiocaInCasa { get; set; }
        public Squadra GiocaFuoriCasa { get; set; }
        public DateTime Data { get; set; }
        public int PunteggioGiocaInCasa { get; set; }
        public int PunteggioGiocaFuoriCasa { get; set; }

        public Partita(Squadra giocaInCasa, Squadra giocaFuoriCasa, DateTime data, int punteggioGiocaInCasa, int punteggioGiocaFuoriCasa)
        {
            GiocaInCasa = giocaInCasa;
            GiocaFuoriCasa = giocaFuoriCasa;
            Data = data;
            PunteggioGiocaInCasa = punteggioGiocaInCasa;
            PunteggioGiocaFuoriCasa = punteggioGiocaFuoriCasa;
        }

        // 2.0
        public Squadra ReturnSquadraVincitore()
        {
            if (PunteggioGiocaInCasa > PunteggioGiocaFuoriCasa)
            {
                return GiocaInCasa;
            }
            else
            {
                return GiocaFuoriCasa;
            }
        }

        public override string ToString()
        {
            return $"{PunteggioGiocaInCasa} {PunteggioGiocaFuoriCasa}";
        }
    }
}
