using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Hechizo> hechizos = new List<Hechizo>();

            hechizos.Add(new BolaFuego("Ignis", 1200));
            hechizos.Add(new EscudoHielo("Glacies", 5));

            foreach (Hechizo h in hechizos)
            {
                Console.WriteLine(h.Lanzar());
            }

            Console.ReadKey();
        }
    }
    }

