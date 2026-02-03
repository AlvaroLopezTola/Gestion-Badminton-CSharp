using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Badminton.Persistencia;

namespace Badminton.Dominio
{
    using System;
    using System.Collections.Generic;

    namespace Badminton.Dominio
    {
        internal class Temporada
        {
            public int Año { get; set; }
            public List<EdicionTorneo> Ediciones { get; set; }

            private TemporadaDAO _dao;

            // Constructor por defecto
            public Temporada()
            {
                _dao = new TemporadaDAO();
                Ediciones = new List<EdicionTorneo>();
            }

            // Constructor con año
            public Temporada(int año)
            {
                Año = año;
                _dao = new TemporadaDAO();
                Ediciones = new List<EdicionTorneo>();
            }

            // Lógica de dominio
            public List<Temporada> LeerTodasTemporadas()
            {
                return _dao.ObtenerTodas();
            }

            public void LeerTemporada()
            {
                _dao.ObtenerTemporada(this);
            }

            public int InsertarTemporada()
            {
                return _dao.Insertar(this);
            }

            public int EliminarTemporada()
            {
                return _dao.Eliminar(this);
            }
            public void InsertarEdicion(EdicionTorneo edicion)
            {
                TemporadaDAO dao = new TemporadaDAO();
                dao.InsertarEdicion(edicion);
            }

            public override string ToString()
            {
                return Año.ToString();
            }
        }
    }

}
