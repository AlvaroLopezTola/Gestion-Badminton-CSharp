using Badminton.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Badminton.Dominio
{
    internal class Informe
    {
        public Jugadora Jugadora { get; set; }
        public int Puntos { get; set; }
        public int TorneosGanados { get; set; }
        public int FinalesDisputadas { get; set; }
    }
}