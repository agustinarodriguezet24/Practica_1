using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_8
{
    internal class TorretaLaser : Torreta
    {
        public int CargaBateria { get; set; }

        public TorretaLaser(string ubicacion, int cargaBateria)
            : base(ubicacion)
        {
            CargaBateria = cargaBateria;
        }

        public override string Disparar()
        {
            return $"La torreta láser en {Ubicacion} disparó. Batería restante: {CargaBateria}%.";
        }
    }
}
