using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Juguete> juguetes = new List<Juguete>();

            juguetes.Add(new Muneca("J001", "Sintético"));
            juguetes.Add(new AutoControl("J002", 2.4));

            foreach (Juguete j in juguetes)
            {
                Console.WriteLine(j.ProbarJuguete());
            }

            Console.ReadKey();
        }
    }
    }
