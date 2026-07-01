using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Envio> envios = new List<Envio>();

            envios.Add(new EnvioExpress("Av. San Martín 123", 24));
            envios.Add(new EnvioFragil("Calle Belgrano 456", "Plástico de burbujas"));

            foreach (Envio e in envios)
            {
                Console.WriteLine(e.ProcesarEntrega());
            }

            Console.ReadKey();
        }
    }
    }
