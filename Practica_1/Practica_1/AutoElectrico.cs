using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Practica_1
{
    internal class AutoElectrico : Vehiculo
    {
        public int Autonomia { get; set; }

        public AutoElectrico(string marca, int autonomia)
            : base(marca)
        {
            Autonomia = autonomia;
        }

        public override string Arrancar()
        {
            return $"El auto eléctrico {Marca} arrancó silenciosamente. Autonomía: {Autonomia} km.";
        }
    }
}
