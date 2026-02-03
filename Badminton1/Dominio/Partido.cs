using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Badminton.Dominio
{
    internal class Partido
    {
        public int Id { get; set; } // idMatch
        public int Año { get; set; } // Temporada (season)
        public Torneo Torneo { get; set; }
        public Jugadora Jugadora1 { get; set; }
        public Jugadora Jugadora2 { get; set; }
        public Jugadora Ganadora { get; set; }
        public string Ronda { get; set; } // "Q", "S", "F"

        public int[] SetsJ1 { get; set; }
        public int[] SetsJ2 { get; set; }

        private PartidoDAO _dao;

        public Partido()
        {
            SetsJ1 = new int[3];
            SetsJ2 = new int[3];
            _dao = new PartidoDAO();
        }

        public Partido(int id)
        {
            Id = id;
            SetsJ1 = new int[3];
            SetsJ2 = new int[3];
            _dao = new PartidoDAO();
        }

        public static Partido Simular(EdicionTorneo edicion, Jugadora j1, Jugadora j2, string ronda)
        {
            Random rnd = new Random();
            int setsGanadosJ1 = 0;
            int setsGanadosJ2 = 0;

            int[] setsJ1 = new int[3];
            int[] setsJ2 = new int[3];

            for (int i = 0; i < 3; i++)
            {
                // Decidir aleatoriamente quién gana este set
                bool ganaJ1 = rnd.Next(2) == 0;

                int puntosGanador = 21;
                int puntosPerdedor = rnd.Next(0, 20);  // menor de 20

                if (ganaJ1)
                {
                    setsJ1[i] = puntosGanador;
                    setsJ2[i] = puntosPerdedor;
                    setsGanadosJ1++;
                }
                else
                {
                    setsJ1[i] = puntosPerdedor;
                    setsJ2[i] = puntosGanador;
                    setsGanadosJ2++;
                }

                // Si alguien ya ganó 2 sets, terminamos el partido
                if (setsGanadosJ1 == 2 || setsGanadosJ2 == 2)
                    break;
            }

            Jugadora ganadora = setsGanadosJ1 == 2 ? j1 : j2;

            Partido partido = new Partido
            {
                Año = edicion.Año,
                Torneo = edicion.Torneo,
                Jugadora1 = j1,
                Jugadora2 = j2,
                Ganadora = ganadora,
                Ronda = ronda,
                SetsJ1 = setsJ1,
                SetsJ2 = setsJ2
            };

            return partido;
        }

        public int InsertarPartido()
        {
            return _dao.InsertarPartido(this);
        }

        public void LeerPartido()
        {
            _dao.LeerPartido(this);
        }

        public override string ToString()
        {
            return Ronda + ": " + Jugadora1.Nombre + " vs " + Jugadora2.Nombre;
        }
    }
}
