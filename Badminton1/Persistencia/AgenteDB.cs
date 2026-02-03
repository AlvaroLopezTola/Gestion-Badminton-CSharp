using MySql.Data.MySqlClient;
using Badminton.Dominio;
using Badminton.Presentación;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Badminton.Persistencia
{
    internal class AgenteDB
    {
        private MySqlConnection conexion;
        private static AgenteDB instancia;

        private AgenteDB()
        {
            string cadenaConexion = "server=127.0.0.1;database=badminton;port=3306;Uid=root;pwd=Ronysilver6@;CharSet=utf8";
            conexion = new MySqlConnection(cadenaConexion);
        }

        public static AgenteDB ObtenerInstancia()
        {
            if (instancia == null)
            {
                instancia = new AgenteDB();
            }
            return instancia;
        }

        private void Conectar()
        {
            if (conexion != null && conexion.State == System.Data.ConnectionState.Closed)
            {
                conexion.Open();
            }
        }

        private void Desconectar()
        {
            if (conexion != null && conexion.State == System.Data.ConnectionState.Open)
            {
                conexion.Close();
            }
        }

        // sql es 
        public List<String[]> Leer(String sql)
        {
            List<String[]> resultado = new List<String[]>();
            MySqlCommand cmd = new MySqlCommand(sql, conexion);
            Conectar();
            MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                string[] fila = new String[reader.FieldCount];
                for(int i = 0; i < reader.FieldCount; i++)
                {
                    fila[i] = reader[i].ToString();
                }
                resultado.Add(fila);
            }
            reader.Close();
            Desconectar();
            return resultado;
        }

        public int Modificar(string sql)
        {
            MySqlCommand cmd = new MySqlCommand(sql, conexion);
            Conectar();
            // numero de filas insertadas
            int resultado = cmd.ExecuteNonQuery();
            Desconectar();
            return resultado;
        }
    }
}
