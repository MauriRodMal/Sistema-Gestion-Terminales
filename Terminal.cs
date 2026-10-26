using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Obligatorio_POO2_2023
{
    public abstract class Terminal
    {
        private string codigo;
        private string nombre_Ciudad;

        public string Codigo
        {
            get { return codigo; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || !Regex.IsMatch(value, "^[a-zA-Z]{6}$"))
                {
                    throw new Exception("El codigo debe contener seis letras");
                }

                codigo = value;
            }
        }

        public string Nombrec
        {
            get { return nombre_Ciudad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new Exception("Debe ingresar el nombre de la ciudad");
                }
                else if (!Regex.IsMatch(value, @"^[\p{L}\s]+$"))
                {
                    throw new Exception("Debe ingresar solo letras en la solicitud de ciudad");
                }

                nombre_Ciudad = value.Trim();
            }
        }

        public Terminal(string pCodigo, string pCiudad)
        {
            Codigo = pCodigo;
            Nombrec = pCiudad;
        }

        public override string ToString()
        {
            return "\nCodigo: " + Codigo + "\nCiudad: " + Nombrec;
        }




























    }
}
