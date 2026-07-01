using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Torreta> torretas = new List<Torreta>();

            torretas.Add(new TorretaLaser("Entrada Norte", 90));
            torretas.Add(new Lanzamisiles("Base Central", 12));

            foreach (Torreta t in torretas)
            {
                Console.WriteLine(t.Disparar());
            }

            Console.ReadKey();
        }
    }
}
