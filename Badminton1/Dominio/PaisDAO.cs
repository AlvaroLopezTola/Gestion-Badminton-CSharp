using Badminton.Persistencia;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Badminton.Dominio
{
    internal class PaisDAO
    {
        public PaisDAO() { }

        internal bool ComprobarCodigo(string codigo)
        {
            bool result = false;
            string sql = "SELECT * FROM Countries WHERE idCountry= '" + codigo + " '";
            List<String[]> filas = AgenteDB.ObtenerInstancia().Leer(sql);
            if (filas.Count > 0)
            {
                result = true;
            }
            return result;
        }

        internal int Eliminar(Pais pais)
        {
            string sql = "DELETE FROM Countries WHERE idCountry = '" + pais.Id + "'";
            return AgenteDB.ObtenerInstancia().Modificar(sql);
        }

        internal int Insertar(Pais pais)
        {
            string sql = "INSERT INTO Countries VALUES ('" + pais.Id + "', '" + pais.Nombre + "')";
            return AgenteDB.ObtenerInstancia().Modificar(sql);
        }

        internal int Modificar(Pais pais)
        {
            string sql = "UPDATE Countries SET couName = '" + pais.Nombre + "' WHERE idCountry = '" + pais.Id + "'";
            return AgenteDB.ObtenerInstancia().Modificar(sql);
        }

        internal void ObtenerPais(Pais pais)
        {
            string sql = "SELECT * FROM Countries WHERE idCountry= '" + pais.Id + "'";
            List<String[]> filas = AgenteDB.ObtenerInstancia().Leer(sql);
            if(filas.Count > 0)
            {
                String[] fila = filas[0];
                pais.Nombre = fila[1];
            }
        }

        internal List<Pais> ObtenerTodos()
        {
            List<Pais> result = new List<Pais>();
            string sql = "SELECT * FROM Countries";
            List<string[]> filas = AgenteDB.ObtenerInstancia().Leer(sql);
            foreach (string[] fila in filas)
            {
                Pais p = new Pais(fila[0]);
                p.Nombre = fila[1];
                result.Add(p);
            }
            return result;
        }

    }
}
