using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_2
{
    internal class Instrumento
    {

        private string modelo;

        public string Modelo
        {
            get { return modelo; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    modelo = value;
                else
                    modelo = "Sin modelo";
            }
        }

        public Instrumento(string modelo)
        {
            Modelo = modelo;
        }

        public virtual string TocarNota()
        {
            return $"El instrumento {Modelo} emitió una nota.";
        }

    }
}
