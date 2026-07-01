using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_9
{
    internal class EnvioFragil : Envio
    {
        public string MaterialProteccion { get; set; }

        public EnvioFragil(string direccion, string materialProteccion)
            : base(direccion)
        {
            MaterialProteccion = materialProteccion;
        }

        public override string ProcesarEntrega()
        {
            return $"El envío frágil hacia {Direccion} fue protegido con {MaterialProteccion}.";
        }
    }
}
