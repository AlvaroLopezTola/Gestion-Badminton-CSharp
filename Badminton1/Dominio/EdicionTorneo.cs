using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Badminton.Dominio
{
    internal class EdicionTorneo
    {
        public Torneo Torneo { get; set; }
        public int Año { get; set; }  // Año de la temporada
        public List<Partido> Partidos { get; set; }

        public EdicionTorneo()
        {
            Partidos = new List<Partido>();
        }

        public EdicionTorneo(Torneo torneo, int año)
        {
            Torneo = torneo;
            Año = año;
            Partidos = new List<Partido>();
        }

        public override string ToString()
        {
            return Torneo.Nombre + " " + Año;
        }
    }
}
