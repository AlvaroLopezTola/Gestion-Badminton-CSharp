using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Badminton.Dominio;

namespace Badminton.Dominio
{
    internal class Pais
    {
        public String Id { get; set; }
        public String Nombre { get; set; }

        private PaisDAO _paisDAO;

        public Pais()
        {
            _paisDAO = new PaisDAO();

        }
        public Pais(string id)
        {
            Id = id;
            _paisDAO = new PaisDAO();
        }

        public Pais(string id, string nombrePais)
        {
            Id = id;
            Nombre = nombrePais;    
            _paisDAO = new PaisDAO();
        }

        public List<Pais> ObtenerTodosPaises()
        {
            return _paisDAO.ObtenerTodos();
        }

        public void ObtenerPais()
        {
            _paisDAO.ObtenerPais(this);

        }

        public int InsertarPais()
        {
            return _paisDAO.Insertar(this);
        }

        public int ModificarPais()
        {
            return _paisDAO.Modificar(this);
        }

        public int EliminarPais() 
        {
            return _paisDAO.Eliminar(this);
        }

        public override string ToString()
        {
            return Id;
        }

        public bool ComprobarCodigo(string codigo)
        {
            return _paisDAO.ComprobarCodigo(codigo);
        }
    }

}
