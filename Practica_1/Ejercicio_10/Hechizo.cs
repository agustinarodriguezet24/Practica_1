using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_10
{
    internal class Hechizo
    {
        private string encantamiento;

        public string Encantamiento
        {
            get { return encantamiento; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    encantamiento = value;
                else
                    encantamiento = "Sin encantamiento";
            }
        }

        public Hechizo(string encantamiento)
        {
            Encantamiento = encantamiento;
        }

        public virtual string Lanzar()
        {
            return $"Se lanzó el hechizo {Encantamiento}.";
        }
    }
}
