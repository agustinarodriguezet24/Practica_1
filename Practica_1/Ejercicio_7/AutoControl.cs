using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_7
{
    internal class AutoControl : Juguete
    {
        public double Frecuencia { get; set; }

        public AutoControl(string numeroSerie, double frecuencia)
            : base(numeroSerie)
        {
            Frecuencia = frecuencia;
        }

        public override string ProbarJuguete()
        {
            return $"El auto a control remoto {NumeroSerie} fue probado con frecuencia de {Frecuencia} GHz.";
        }
    }
}
