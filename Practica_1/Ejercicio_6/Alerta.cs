using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_6
{
    internal class Alerta
    {

        private string codigo;

        public string Codigo
        {
            get { return codigo; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    codigo = value;
                else
                    codigo = "Sin código";
            }
        }

        public Alerta(string codigo)
        {
            Codigo = codigo;
        }

        public virtual string DispararProtocolo()
        {
            return $"Se activó el protocolo de la alerta {Codigo}.";
        }
    }
}
