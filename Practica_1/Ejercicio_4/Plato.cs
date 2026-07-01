using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_4
{
    internal class Plato
    {
        private string nombrePlato;

        public string NombrePlato
        {
            get { return nombrePlato; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    nombrePlato = value;
                else
                    nombrePlato = "Sin nombre";
            }
        }

        public Plato(string nombrePlato)
        {
            NombrePlato = nombrePlato;
        }

        public virtual string Preparar()
        {
            return $"Se preparó el plato {NombrePlato}.";
        }
    }
}
