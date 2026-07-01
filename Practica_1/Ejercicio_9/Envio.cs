using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_9
{
    internal class Envio
    {
        private string direccion;

        public string Direccion
        {
            get { return direccion; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    direccion = value;
                else
                    direccion = "Sin dirección";
            }
        }

        public Envio(string direccion)
        {
            Direccion = direccion;
        }

        public virtual string ProcesarEntrega()
        {
            return $"Se procesó el envío a {Direccion}.";
        }
    }
}
