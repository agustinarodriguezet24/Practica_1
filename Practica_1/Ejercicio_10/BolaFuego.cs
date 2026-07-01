using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_10
{
    internal class BolaFuego : Hechizo
    {
        public int TemperaturaC { get; set; }

        public BolaFuego(string encantamiento, int temperaturaC)
            : base(encantamiento)
        {
            TemperaturaC = temperaturaC;
        }

        public override string Lanzar()
        {
            return $"Se lanzó una bola de fuego con el encantamiento '{Encantamiento}' a {TemperaturaC} °C.";
        }
    }
}
