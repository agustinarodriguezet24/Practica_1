using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_5
{
    internal class Empleado
    {
        private string idEmpleado;

        public string IdEmpleado
        {
            get { return idEmpleado; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    idEmpleado = value;
                else
                    idEmpleado = "Sin ID";
            }
        }

        public Empleado(string idEmpleado)
        {
            IdEmpleado = idEmpleado;
        }

        public virtual string Trabajar()
        {
            return $"El empleado {IdEmpleado} está trabajando.";
        }
    }
}
