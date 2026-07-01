using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_5
{
    internal class Disenador : Empleado
    {
        public string HerramientaFavorita { get; set; }

        public Disenador(string idEmpleado, string herramientaFavorita)
            : base(idEmpleado)
        {
            HerramientaFavorita = herramientaFavorita;
        }

        public override string Trabajar()
        {
            return $"El diseñador {IdEmpleado} está diseñando con {HerramientaFavorita}.";
        }
    }
}
