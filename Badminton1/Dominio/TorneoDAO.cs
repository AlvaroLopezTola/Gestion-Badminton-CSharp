using Badminton.Dominio;
using Badminton.Persistencia;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Badminton.Dominio
{
    internal class TorneoDAO
    {
        internal int Actualizar(Torneo torneo)
        {
            string sql = "UPDATE Tournaments SET touName = '" + torneo.Nombre + "', touCity = '" + torneo.Ciudad + "', touCountry = '" + torneo.Pais.Id + "' WHERE idTournament = " + torneo.Id;
            return AgenteDB.ObtenerInstancia().Modificar(sql);

        }

        internal int Eliminar(Torneo torneo)
        {
            string sql = "DELETE FROM Tournaments WHERE idTournament = " + torneo.Id;
            return AgenteDB.ObtenerInstancia().Modificar(sql);
        }

        internal int Insertar(Torneo torneo)
        {
            string sql = "INSERT INTO Tournaments (touName, touCity, touCountry) VALUES ('" + torneo.Nombre + "', '" + torneo.Ciudad + "', '" + torneo.Pais.Id + "')";
            int result = AgenteDB.ObtenerInstancia().Modificar(sql);

            // el maximo es la jugadora mas reciente insertada
            string sql2 = "SELECT MAX(idTournament) FROM Tournaments";

            int id = Convert.ToInt32(AgenteDB.ObtenerInstancia().Leer(sql2)[0][0]);
            torneo.Id = id;
            return result;
        }

        internal List<Torneo> ObtenerTodos()
        {
            List<Torneo> result = new List<Torneo>();
            string sql = "SELECT * FROM Tournaments ORDER BY idTournament";
            List<string[]> filas = AgenteDB.ObtenerInstancia().Leer(sql);
            foreach (string[] fila in filas)
            {
                Torneo torneo = new Torneo(Convert.ToInt32(fila[0]))
                {
                    Nombre = fila[1],
                    Ciudad = fila[2],
                    Pais = new Pais(fila[3])
                };
                result.Add(torneo);
            }
            return result;
        }

        internal void ObtenerTorneo(Torneo torneo)
        {
            string sql = "SELECT * FROM Tournaments WHERE idTournament = " + torneo.Id;
            List<string[]> filas = AgenteDB.ObtenerInstancia().Leer(sql);
            if (filas.Count > 0)
            {
                string[] fila = filas[0];
                torneo.Nombre = fila[1];
                torneo.Ciudad = fila[2];
                torneo.Pais = new Pais(fila[3]);
            }
        }
        // metodo para informe
        public List<string> ObtenerGanadorasPorTorneo(int idTorneo)
        {
            string sql = $@"
            SELECT DISTINCT J.plaName
            FROM Matches M
            JOIN Players J ON M.winner = J.idPlayer
            WHERE M.tournament = {idTorneo} AND M.round = 'F'";

            var filas = AgenteDB.ObtenerInstancia().Leer(sql);
            return filas.Select(f => f[0]).ToList();
        }
    }
}
