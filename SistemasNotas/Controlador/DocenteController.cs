using SistemasNotas.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemasNotas.Controlador
{
    internal class DocenteController
    {
        private List<Docente> docentes = new List<Docente>();

        public Boolean Agregar(string Nombre, string Codigo)
        {
            try
            {
                Docente docente = new Docente(Nombre, Codigo);
                docentes.Add(docente);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public List<Docente> GetDocentes()
        {
            return docentes;
        }

        public List<Docente> GetDocentes(string dato)
        {
            return docentes.FindAll(c => c.Nombre.Contains(dato) || c.Codigo.Contains(dato));
        }

        public Boolean Eliminar(string nombre, string codigo)
        {
            Docente docente = docentes.Find(c => c.Codigo == codigo && c.Nombre == nombre);

            if (docente != null) { docentes.Remove(docente); return true; }

            return false;
        }
    }
}
