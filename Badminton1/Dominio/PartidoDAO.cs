using Badminton.Persistencia;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Badminton.Dominio
{
    internal class PartidoDAO
    {
        public PartidoDAO() { }

        internal int InsertarPartido(Partido partido)
        {
            // Insertamos el partido en la tabla Matches
            string sqlInsertMatch = "INSERT INTO Matches (season, tournament, winner, round) " +
                                    "VALUES (" + partido.Año + ", " + partido.Torneo.Id + ", " + partido.Ganadora.Id + ", '" + partido.Ronda + "')";

            int resultado = AgenteDB.ObtenerInstancia().Modificar(sqlInsertMatch);

            // Obtener id generado del partido
            string sqlGetId = "SELECT LAST_INSERT_ID()";
            int idMatch = Convert.ToInt32(AgenteDB.ObtenerInstancia().Leer(sqlGetId)[0][0]);
            partido.Id = idMatch;

            // Insertar jugadora 1
            string sqlJugadora1 = "INSERT INTO Plays (player, idMatch, set1, set2, set3) VALUES (" +
                                  partido.Jugadora1.Id + ", " + idMatch + ", " +
                                  partido.SetsJ1[0] + ", " + partido.SetsJ1[1] + ", " + partido.SetsJ1[2] + ")";
            AgenteDB.ObtenerInstancia().Modificar(sqlJugadora1);

            // Insertar jugadora 2
            string sqlJugadora2 = "INSERT INTO Plays (player, idMatch, set1, set2, set3) VALUES (" +
                                  partido.Jugadora2.Id + ", " + idMatch + ", " +
                                  partido.SetsJ2[0] + ", " + partido.SetsJ2[1] + ", " + partido.SetsJ2[2] + ")";
            AgenteDB.ObtenerInstancia().Modificar(sqlJugadora2);

            return resultado;
        }

        internal void LeerPartido(Partido partido)
        {
            // Leer datos del partido base
            string sql = "SELECT season, tournament, winner, round FROM Matches WHERE idMatch = " + partido.Id;
            List<string[]> datos = AgenteDB.ObtenerInstancia().Leer(sql);

            if (datos.Count > 0)
            {
                string[] fila = datos[0];
                partido.Año = Convert.ToInt32(fila[0]);
                partido.Torneo = new Torneo(Convert.ToInt32(fila[1]));
                partido.Torneo.ObtenerTorneo();
                partido.Ganadora = new Jugadora(Convert.ToInt32(fila[2]));
                partido.Ganadora.LeerJugadora();
                partido.Ronda = fila[3];
            }

            // Leer jugadoras del partido ordenadas por ID de jugadora
            string sqlPlays = "SELECT player, set1, set2, set3 FROM Plays WHERE idMatch = " + partido.Id + " ORDER BY player";
            List<string[]> filas = AgenteDB.ObtenerInstancia().Leer(sqlPlays);

            if (filas.Count == 2)
            {
                // Jugadora 1
                partido.Jugadora1 = new Jugadora(Convert.ToInt32(filas[0][0]));
                partido.Jugadora1.LeerJugadora();
                partido.SetsJ1[0] = Convert.ToInt32(filas[0][1]);
                partido.SetsJ1[1] = Convert.ToInt32(filas[0][2]);
                partido.SetsJ1[2] = Convert.ToInt32(filas[0][3]);

                // Jugadora 2
                partido.Jugadora2 = new Jugadora(Convert.ToInt32(filas[1][0]));
                partido.Jugadora2.LeerJugadora();
                partido.SetsJ2[0] = Convert.ToInt32(filas[1][1]);
                partido.SetsJ2[1] = Convert.ToInt32(filas[1][2]);
                partido.SetsJ2[2] = Convert.ToInt32(filas[1][3]);
            }
        }

        internal List<Partido> LeerPartidosDeEdicion(EdicionTorneo edicion)
        {
            List<Partido> partidos = new List<Partido>();
            string sql = $"SELECT idMatch FROM Matches WHERE season = {edicion.Año} AND tournament = {edicion.Torneo.Id}";
            List<string[]> filas = AgenteDB.ObtenerInstancia().Leer(sql);

            foreach (var fila in filas)
            {
                Partido p = new Partido(Convert.ToInt32(fila[0]));
                LeerPartido(p); 
                partidos.Add(p);
            }

            return partidos;
        }
        // metodo para informe
        public List<Partido> ObtenerPartidosPorTorneoYAnio(int idTorneo, int anio)
        {
            string sql = $"SELECT idMatch FROM Matches WHERE tournament = {idTorneo} AND season = {anio}";
            var filas = AgenteDB.ObtenerInstancia().Leer(sql);
            return filas.Select(f =>
            {
                Partido p = new Partido(int.Parse(f[0]));
                p.LeerPartido();
                return p;
            }).ToList();
        }
        public List<Partido> ObtenerPartidosDeJugadoraEnTorneo(int idJugadora, int idTorneo)
        {
            string sql = $@"
            SELECT DISTINCT M.idMatch
            FROM Matches M
            JOIN Plays P ON M.idMatch = P.idMatch
            WHERE P.player = {idJugadora} AND M.tournament = {idTorneo}";

            var filas = AgenteDB.ObtenerInstancia().Leer(sql);
            return filas.Select(f =>
            {
                Partido p = new Partido(int.Parse(f[0]));
                p.LeerPartido();
                return p;
            }).ToList();
        }

        public List<Partido> ObtenerPartidosDeJugadoraEnTemporada(int idJugadora, int anio)
        {
            string sql = $@"
            SELECT DISTINCT M.idMatch
            FROM Matches M
            JOIN Plays P ON M.idMatch = P.idMatch
            WHERE P.player = {idJugadora} AND M.season = {anio}";

            var filas = AgenteDB.ObtenerInstancia().Leer(sql);
            return filas.Select(f =>
            {
                Partido p = new Partido(int.Parse(f[0]));
                p.LeerPartido();
                return p;
            }).ToList();
        }

    }
}
