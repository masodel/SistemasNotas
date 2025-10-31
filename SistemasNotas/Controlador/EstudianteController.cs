using SistemasNotas.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemasNotas.Controlador
{
    internal class EstudianteController
    {
        private List<Estudiante> estudiantes = new List<Estudiante>();

        public Boolean Agregar(string Nombre, string Codigo)
        {
            try
            {
                Estudiante estudiante = new Estudiante(Nombre, Codigo);
                estudiantes.Add(estudiante);
                return true;

            }
            catch (Exception)
            {
                return false;
            }
        }

        public List<Estudiante> GetEstudiantes()
        {
            return estudiantes;
        }

        public List<Estudiante> GetEstudiantes(string dato)
        {
            return estudiantes.FindAll(c => c.Nombre.Contains(dato) || c.Codigo.Contains(dato));
        }

        public Estudiante GetEstudiantes(string codigo, string nombre)
        {
            Estudiante estudiante = estudiantes.Find(c => c.Codigo == codigo && c.Nombre == nombre);
            return estudiante;
        }

        public Boolean Eliminar(string nombre, string codigo)
        {
            Estudiante estudiante = GetEstudiantes(codigo, nombre);

            if (estudiante == null) return false;

            estudiantes.Remove(estudiante);
            return true;
        }
    }
}
