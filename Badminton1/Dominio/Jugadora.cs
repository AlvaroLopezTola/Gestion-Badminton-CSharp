using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Badminton.Dominio
{
    internal class Jugadora
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public Pais Pais { get; set; }

        private JugadoraDAO _dao;
        
        public Jugadora()
        {
            _dao = new JugadoraDAO();
        }

        public Jugadora(int id)
        {
            Id = id;
            _dao = new JugadoraDAO();
        }

        public List<Jugadora> LeerTodasJugadoras() 
        {
            return _dao.LeerTodas();
        }

        public void LeerJugadora()
        {
            _dao.LeerJugadora(this);
        }

        public int InsertarJugadora()
        {
            return _dao.InsertarJugadora(this);
        }

        public int ActualizarJugadora()
        {
            return _dao.ActualizarJugadora(this);
        }

        public int EliminarJugadora()
        {
            return _dao.EliminarJugadora(this);
        }
        public static List<Jugadora> LeerTodas()
        {
            return new JugadoraDAO().LeerTodas();
        }
        public override string ToString()
        {
            return Id.ToString() + " - " + Nombre;
        }
        

    }
}
