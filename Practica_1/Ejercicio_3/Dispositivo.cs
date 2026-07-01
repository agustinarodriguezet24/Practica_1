using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_3
{
    internal class Dispositivo
    {

        private string habitacion;

        public string Habitacion
        {
            get { return habitacion; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    habitacion = value;
                else
                    habitacion = "Sin habitación";
            }
        }

        public Dispositivo(string habitacion)
        {
            Habitacion = habitacion;
        }

        public virtual string EjecutarFuncion()
        {
            return $"El dispositivo de la habitación {Habitacion} ejecutó una función.";
        }
    }
}
