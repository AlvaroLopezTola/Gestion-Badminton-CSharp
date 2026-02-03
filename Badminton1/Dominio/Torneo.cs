using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Badminton.Dominio
{
    internal class Torneo
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Ciudad { get; set; }
        public Pais Pais { get; set; }
        private TorneoDAO _dao;

        public Torneo()
        {
            _dao = new TorneoDAO();
        }
        public Torneo(int id)
        {
            Id = id;
            _dao = new TorneoDAO();
        }
        public List<Torneo> ObtenerTodos()
        {
            return _dao.ObtenerTodos();
        }
        public List<Torneo> ObtenerTodosTorneos()
        {
            return _dao.ObtenerTodos();
        }
        public void ObtenerTorneo()
        {
            _dao.ObtenerTorneo(this);
        }
        public int InsertarTorneo()
        {
            return _dao.Insertar(this);
        }
        public int ActualizarTorneo()
        {
            return _dao.Actualizar(this);
        }
        public int EliminarTorneo()
        {
            return _dao.Eliminar(this);
        }
        public static List<Torneo> LeerTodos()
        {
            TorneoDAO dao = new TorneoDAO();
            return dao.ObtenerTodos();
        }
        public override string ToString()
        {
            return Id.ToString() + " - " + Nombre;
        }

    }
}
