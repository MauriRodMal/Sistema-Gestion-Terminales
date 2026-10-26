using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Obligatorio_POO2_2023
{
    public class Nacionales: Terminal
    {
        private bool servicio_taxi;

        public bool ServiciodeTaxi
        {
            get { return servicio_taxi; }
            set
            {
                servicio_taxi = value;
            }
        }

        public Nacionales(string pCodigo, string pCiudad, bool pservicio_taxi)
            : base(pCodigo, pCiudad)
        {
            ServiciodeTaxi = pservicio_taxi;
        }

        public override string ToString()
        {
            return base.ToString() + "\nServicio de taxi: " + ServiciodeTaxi;
        }
    }
}
