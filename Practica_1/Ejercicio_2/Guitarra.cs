using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_2
{
    internal class Guitarra : Instrumento
    {
        public int NumeroCuerdas { get; set; }

        public Guitarra(string modelo, int numeroCuerdas)
            : base(modelo)
        {
            NumeroCuerdas = numeroCuerdas;
        }

        public override string TocarNota()
        {
            return $"La guitarra {Modelo} tocó una nota con sus {NumeroCuerdas} cuerdas.";
        }
    }
}
