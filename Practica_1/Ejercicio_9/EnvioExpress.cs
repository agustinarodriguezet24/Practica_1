using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_9
{
    internal class EnvioExpress : Envio
    {
        public int TiempoLimiteHoras { get; set; }

        public EnvioExpress(string direccion, int tiempoLimiteHoras)
            : base(direccion)
        {
            TiempoLimiteHoras = tiempoLimiteHoras;
        }

        public override string ProcesarEntrega()
        {
            return $"El envío express llegará a {Direccion} en un máximo de {TiempoLimiteHoras} horas.";
        }
    }
}
