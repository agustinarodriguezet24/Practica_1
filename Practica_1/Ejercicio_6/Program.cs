using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Alerta> alertas = new List<Alerta>();

            alertas.Add(new IntrusionRed("ALT001", "192.168.1.100"));
            alertas.Add(new MalwareDetectado("ALT002", "C:\\Usuarios\\Documentos\\virus.exe"));

            foreach (Alerta a in alertas)
            {
                Console.WriteLine(a.DispararProtocolo());
            }

            Console.ReadKey();
        }
    }
    }
