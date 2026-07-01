using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_3
{
    internal class LamparaInteligente : Dispositivo
    {
        public string ColorLed { get; set; }

        public LamparaInteligente(string habitacion, string colorLed)
            : base(habitacion)
        {
            ColorLed = colorLed;
        }

        public override string EjecutarFuncion()
        {
            return $"La lámpara inteligente de la habitación {Habitacion} cambió el color a {ColorLed}.";
        }
    }
}
