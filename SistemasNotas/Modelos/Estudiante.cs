using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemasNotas.Modelos
{
    public class Estudiante
    {
        public String Nombre { get; set; }
        public String Codigo { get; set; }

        public Estudiante() { }

        public Estudiante(String nombre, String codigo)
        {
            Nombre = nombre;
            Codigo = codigo;
        }
    }
}
