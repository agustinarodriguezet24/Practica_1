using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_5
{
    internal class Programador : Empleado
    {
        public string LenguajePrincipal { get; set; }

        public Programador(string idEmpleado, string lenguajePrincipal)
            : base(idEmpleado)
        {
            LenguajePrincipal = lenguajePrincipal;
        }

        public override string Trabajar()
        {
            return $"El programador {IdEmpleado} está programando en {LenguajePrincipal}.";
        }
    }
}
