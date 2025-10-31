using SistemasNotas.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemasNotas.Controlador
{
    class CarreraController
    {
        private List<Carrera> carreraList = new List<Carrera>();

        public Boolean Agregar(string Nombre, string Codigo)
        {
            try
            {
                Carrera carrera = new Carrera(Nombre, Codigo);
                carreraList.Add(carrera);
                return true;

            }catch(Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Obtiene todos los registros de carreras
        /// </summary>
        /// <returns></returns>
        public List<Carrera> GetCarreras()
        {
            return carreraList;
        }

        /// <summary>
        /// Busca carreras por nombre
        /// </summary>
        /// <param name="dato"></param>
        /// <returns></returns>
        public List<Carrera> GetCarreras(string dato)
        {
            return carreraList.FindAll(c => c.Nombre.Contains(dato) || c.Codigo.Contains(dato));
        }

        public Carrera GetCarrera(string codigo, string nombre)
        {
            Carrera carrera = carreraList.Find(c => c.Codigo == codigo && c.Nombre == nombre);
            return carrera;
        }

        public Boolean Eliminar(string nombre, string codigo)
        {
            Carrera carrera = GetCarrera(codigo, nombre);

            if (carrera == null) return false;

            carreraList.Remove(carrera);
            return true;
        }
    }
}
