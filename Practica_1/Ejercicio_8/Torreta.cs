using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_8
{
    internal class Torreta
    {
        private string ubicacion;

        public string Ubicacion
        {
            get { return ubicacion; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    ubicacion = value;
                else
                    ubicacion = "Ubicación desconocida";
            }
        }

        public Torreta(string ubicacion)
        {
            Ubicacion = ubicacion;
        }

        public virtual string Disparar()
        {
            return $"La torreta ubicada en {Ubicacion} disparó.";
        }
    }
}
