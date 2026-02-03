using Badminton.Dominio.Badminton.Dominio;
using Badminton.Persistencia;
using Badminton.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Badminton.Dominio
{
    internal class TemporadaDAO
    {
        public TemporadaDAO() { }

        internal int Insertar(Temporada temporada)
        {
            return 1;
        }

        internal int Eliminar(Temporada temporada)
        {
            string sql = "DELETE FROM Editions WHERE season = " + temporada.Año;
            return AgenteDB.ObtenerInstancia().Modificar(sql);
        }

        internal void ObtenerTemporada(Temporada temporada)
        {
            // Leer ediciones asociadas
            string sql = "SELECT tournament FROM Editions WHERE season = " + temporada.Año;
            List<string[]> filas = AgenteDB.ObtenerInstancia().Leer(sql);

            foreach (var fila in filas)
            {
                int idTorneo = Convert.ToInt32(fila[0]);
                Torneo torneo = new Torneo(idTorneo);
                torneo.ObtenerTorneo(); // completa nombre, ciudad, país

                EdicionTorneo ed = new EdicionTorneo(torneo, temporada.Año);
                temporada.Ediciones.Add(ed);
            }
        }

        internal List<Temporada> ObtenerTodas()
        {
            List<Temporada> lista = new List<Temporada>();
            string sql = "SELECT DISTINCT season FROM Editions ORDER BY season DESC";
            List<string[]> filas = AgenteDB.ObtenerInstancia().Leer(sql);

            foreach (string[] fila in filas)
            {
                int año = Convert.ToInt32(fila[0]);
                lista.Add(new Temporada(año));
            }

            return lista;
        }

        internal int InsertarEdicion(EdicionTorneo edicion)
        {
            string sql = "INSERT INTO Editions (season, tournament, orderInSeason) VALUES (" +
                 edicion.Año + ", " + edicion.Torneo.Id + ", 0)";

            return AgenteDB.ObtenerInstancia().Modificar(sql);
        }

        internal bool ExisteTemporada(int año)
        {
            string sql = $"SELECT COUNT(*) FROM Editions WHERE season = {año}";
            var resultado = AgenteDB.ObtenerInstancia().Leer(sql);
            return Convert.ToInt32(resultado[0][0]) > 0;
        }

        internal List<string> ObtenerEdicionesPorAño(int año)
        {
            List<string> ediciones = new List<string>();
            string sql = $@"
                SELECT T.touName 
                FROM Editions E 
                JOIN Tournaments T ON E.tournament = T.idTournament 
                WHERE E.season = {año}";

            var datos = AgenteDB.ObtenerInstancia().Leer(sql);
            foreach (var fila in datos)
            {
                ediciones.Add(fila[0].ToString());
            }

            return ediciones;
        }

        internal int ObtenerIdEdicion(int idTorneo, int año)
        {
            string sql = $@"
                SELECT idEdition FROM Editions
                WHERE season = {año} AND tournament = {idTorneo}";

            var resultado = AgenteDB.ObtenerInstancia().Leer(sql);
            if (resultado.Count > 0)
            {
                return Convert.ToInt32(resultado[0][0]);
            }
            return -1;
        }

        public List<int> ObtenerEdicionesPorTorneo(int idTorneo)
        {
            string sql = $"SELECT DISTINCT season FROM Editions WHERE tournament = {idTorneo} ORDER BY season DESC";
            var filas = AgenteDB.ObtenerInstancia().Leer(sql);
            return filas.Select(f => int.Parse(f[0])).ToList();
        }


        internal void EliminarEdicion(EdicionTorneo edicion)
        {
            string sql1 = $"DELETE FROM Plays WHERE idMatch IN (SELECT idMatch FROM Matches WHERE season = {edicion.Año} AND tournament = {edicion.Torneo.Id})";
            AgenteDB.ObtenerInstancia().Modificar(sql1);

            string sql2 = $"DELETE FROM Matches WHERE season = {edicion.Año} AND tournament = {edicion.Torneo.Id}";
            AgenteDB.ObtenerInstancia().Modificar(sql2);

            string sql3 = $"DELETE FROM Editions WHERE season = {edicion.Año} AND tournament = {edicion.Torneo.Id}";
            AgenteDB.ObtenerInstancia().Modificar(sql3);
        }

        // INFORME
        public List<Informe> ObtenerClasificacionPorTemporada(int anio)
        {
            string sql = $@"
    SELECT 
        P.idPlayer, 
        P.plaName,
        -- Calcular puntos acumulados
        SUM(CASE 
            WHEN M.round = 'final' AND M.winner = P.idPlayer THEN 100
            WHEN M.round = 'semis' AND M.winner = P.idPlayer THEN 50
            WHEN M.round = 'semis' AND M.winner != P.idPlayer THEN 25
            WHEN M.round = 'cuartos' AND M.winner != P.idPlayer THEN 10
            ELSE 0
        END) AS puntos,
        
        -- Calcular torneos ganados
        SUM(CASE WHEN M.round = 'final' AND M.winner = P.idPlayer THEN 1 ELSE 0 END) AS ganados,
        
        -- Calcular finales disputadas
        SUM(CASE WHEN M.round = 'final' THEN 
            CASE WHEN P.idPlayer IN (SELECT player FROM Plays WHERE idMatch = M.idMatch) THEN 1 ELSE 0 END
        ELSE 0 END) AS finales
    FROM Players P
    JOIN Plays PL ON P.idPlayer = PL.player
    JOIN Matches M ON PL.idMatch = M.idMatch
    WHERE M.season = {anio}
    GROUP BY P.idPlayer, P.plaName";

            // Ejecutar la consulta y obtener los resultados
            var filas = AgenteDB.ObtenerInstancia().Leer(sql);
            List<Informe> lista = new List<Informe>();

            // Iterar sobre las filas obtenidas
            foreach (var fila in filas)
            {
                // Asegurarse de que no haya valores nulos antes de convertir
                var jugadora = new Jugadora(int.Parse(fila[0]));
                jugadora.Nombre = fila[1];

                // Usar TryParse para evitar que el código falle en caso de que los valores sean nulos
                int puntos = int.TryParse(fila[2], out int resultadoPuntos) ? resultadoPuntos : 0;
                int torneosGanados = int.TryParse(fila[3], out int resultadoTorneos) ? resultadoTorneos : 0;
                int finalesDisputadas = int.TryParse(fila[4], out int resultadoFinales) ? resultadoFinales : 0;

                lista.Add(new Informe
                {
                    Jugadora = jugadora,
                    Puntos = puntos,
                    TorneosGanados = torneosGanados,
                    FinalesDisputadas = finalesDisputadas
                });
            }

            return lista; // Devolver la lista con la clasificación
        }




        public List<int> ObtenerTodosLosAñosTemporada()
        {
            string sql = "SELECT DISTINCT season FROM Editions ORDER BY season DESC";
            var filas = AgenteDB.ObtenerInstancia().Leer(sql);
            List<int> años = new List<int>();

            foreach (var fila in filas)
            {
                años.Add(Convert.ToInt32(fila[0]));
            }

            return años;
        }


    }
}
