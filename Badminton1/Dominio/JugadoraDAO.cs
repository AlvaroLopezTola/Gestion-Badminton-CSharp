using Badminton.Persistencia;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Badminton.Dominio
{
    internal class JugadoraDAO
    {
        public JugadoraDAO() 
        { 
        }

        internal int ActualizarJugadora(Jugadora jugadora)
        {
            string sql = "UPDATE Players SET plaName = '" + jugadora.Nombre + "', plaBirthdate = '" + jugadora.FechaNacimiento.ToString("yyyy-MM-dd")
                + "', plaCountry = '" + jugadora.Pais.Id + "' WHERE idPlayer =" + jugadora.Id;
            return AgenteDB.ObtenerInstancia().Modificar(sql);
        }

        internal int EliminarJugadora(Jugadora jugadora)
        {
            string sql = "DELETE FROM Players WHERE idPlayer = " + jugadora.Id;
            return AgenteDB.ObtenerInstancia().Modificar(sql);
        }

        internal int InsertarJugadora(Jugadora jugadora)
        {
            string sql = "INSERT INTO Players(plaName, plaBirthdate, plaCountry) VALUES('" + jugadora.Nombre + "', " + "'"
                + jugadora.FechaNacimiento.ToString("yyyy-MM-dd") + "', '" + jugadora.Pais.Id + "')";
            int result = AgenteDB.ObtenerInstancia().Modificar(sql);
            // el maximo es la jugadora mas reciente insertada
            string sql2 = "SELECT MAX(idPlayer) FROM Players";
            // insertamos una nueva fila con los datos de la jugadora y aparte asignamos el ID
            int id = Convert.ToInt32(AgenteDB.ObtenerInstancia().Leer(sql2)[0][0]);
            jugadora.Id = id;
            return result;
        }

        internal void LeerJugadora(Jugadora jugadora)
        {
            string sql = "SELECT * FROM Players WHERE idPlayer =" + jugadora.Id;
            List<String[]> filas = AgenteDB.ObtenerInstancia().Leer(sql);
            if(filas.Count > 0)
            {
                string[] fila = filas[0];
                jugadora.Nombre = fila[1];
                jugadora.FechaNacimiento = Convert.ToDateTime(fila[2]);
                jugadora.Pais = new Pais(fila[3]);
            }
        }

        internal List<Jugadora> LeerTodas()
        {
            List<Jugadora> result = new List<Jugadora>();
            string sql = "SELECT * FROM Players ORDER BY idPlayer";
            List<String[]> filas = AgenteDB.ObtenerInstancia().Leer(sql);

            foreach (string[] fila in filas)
            {
                Jugadora jugadora = new Jugadora(Convert.ToInt32(fila[0]));
                jugadora.Nombre = fila[1];
                jugadora.FechaNacimiento = Convert.ToDateTime(fila[2]);
                jugadora.Pais = new Pais(fila[3]);
                result.Add(jugadora);
            }

            return result;
        }
    }
}
