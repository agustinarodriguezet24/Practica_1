using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_10
{
    internal class EscudoHielo : Hechizo
    {
        public int GrosorCapas { get; set; }

        public EscudoHielo(string encantamiento, int grosorCapas)
            : base(encantamiento)
        {
            GrosorCapas = grosorCapas;
        }

        public override string Lanzar()
        {
            return $"Se lanzó un escudo de hielo con el encantamiento '{Encantamiento}' de {GrosorCapas} capas.";
        }
    }
}
