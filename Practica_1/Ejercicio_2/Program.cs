using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Instrumento> instrumentos = new List<Instrumento>();

            instrumentos.Add(new Guitarra("Fender", 6));
            instrumentos.Add(new Piano("Yamaha", 88));

            foreach (Instrumento i in instrumentos)
            {
                Console.WriteLine(i.TocarNota());
            }

            Console.ReadKey();
        }
    }
}
