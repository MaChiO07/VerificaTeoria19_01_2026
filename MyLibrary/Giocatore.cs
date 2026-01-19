using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyLibrary
{
    public class Giocatore
    {
        public string Nome { get; set; }
        public string Cognome { get; set; }
        public string Sesso { get; set; }

        public Giocatore(string nome, string cognome, string sesso)
        {
            Nome = nome;
            Cognome = cognome;
            Sesso = sesso;
        }

        public override string ToString()
        {
            return $"{Nome} {Cognome} {Sesso}"; 
        }
    }
        
}
