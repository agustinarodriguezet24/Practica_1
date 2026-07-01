using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_3
{
    internal class AspiradoraRobot : Dispositivo
    {
        public int CapacidadTanque { get; set; }

        public AspiradoraRobot(string habitacion, int capacidadTanque)
            : base(habitacion)
        {
            CapacidadTanque = capacidadTanque;
        }

        public override string EjecutarFuncion()
        {
            return $"La aspiradora robot limpió la habitación {Habitacion}. Capacidad del tanque: {CapacidadTanque} litros.";
        }
    }
}
