using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Dispositivo> dispositivos = new List<Dispositivo>();

            dispositivos.Add(new AspiradoraRobot("Living", 3));
            dispositivos.Add(new LamparaInteligente("Dormitorio", "Azul"));

            foreach (Dispositivo d in dispositivos)
            {
                Console.WriteLine(d.EjecutarFuncion());
            }

            Console.ReadKey();
        }
    }
    }
