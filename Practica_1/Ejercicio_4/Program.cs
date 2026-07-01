using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Plato> platos = new List<Plato>();

            platos.Add(new Pizza("Muzzarella", "Fina"));
            platos.Add(new Ensalada("César", "Caesar"));

            foreach (Plato p in platos)
            {
                Console.WriteLine(p.Preparar());
            }

            Console.ReadKey();

        }
    }
}
