using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_4
{
    internal class Ensalada : Plato
    {
        public string TipoAderezo { get; set; }

        public Ensalada(string nombrePlato, string tipoAderezo)
            : base(nombrePlato)
        {
            TipoAderezo = tipoAderezo;
        }

        public override string Preparar()
        {
            return $"La ensalada {NombrePlato} se preparó con aderezo {TipoAderezo}.";
        }
    }
}
