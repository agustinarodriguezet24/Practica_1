using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_5
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<Empleado> empleados = new List<Empleado>();

            empleados.Add(new Programador("EMP001", "C#"));
            empleados.Add(new Disenador("EMP002", "Photoshop"));

            foreach (Empleado e in empleados)
            {
                Console.WriteLine(e.Trabajar());
            }

            Console.ReadKey();
        }
    }
    }

