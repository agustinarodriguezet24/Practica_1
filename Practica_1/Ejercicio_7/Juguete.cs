using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_7
{
    internal class Juguete
    {
        private string numeroSerie;

        public string NumeroSerie
        {
            get { return numeroSerie; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    numeroSerie = value;
                else
                    numeroSerie = "Sin número de serie";
            }
        }

        public Juguete(string numeroSerie)
        {
            NumeroSerie = numeroSerie;
        }

        public virtual string ProbarJuguete()
        {
            return $"Se probó el juguete con número de serie {NumeroSerie}.";
        }
    }
}
