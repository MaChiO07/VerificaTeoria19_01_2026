using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyLibrary
{
    public class Squadra
    {
        public int Id { get; set; }
        public string NickName { get; set; }
        public List<Giocatore> Giocatori { get; set; }


        public Squadra(int id, string nickName)
        {
            Id = id;
            NickName = nickName;
            Giocatori = new List<Giocatore>();
        }

        public override string ToString()
        {
            return $"{NickName} {Id}";
        }
    }
}
