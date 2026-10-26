using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Obligatorio_POO2_2023
{
    public class Internacionales : Terminal
    {
        private string pais;

        public string Pais
        {
            get { return pais; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new Exception("Debe ingresar un pais");
                }
                else if (value.Trim().Length > 20)
                {
                    throw new Exception("El nombre no puede exceder los 20 caracteres");
                }
                else if (!Regex.IsMatch(value, @"^[\p{L}\s]+$"))
                {
                    throw new Exception("Debe ingresar solo letras en la solicitud de pais");
                }

                pais = value.Trim();
            }
        }

        public Internacionales(string pCodigo, string pCiudad, string pPais)
            : base(pCodigo, pCiudad)
        {
            Pais = pPais;
        }

        public override string ToString()    
        {
            return base.ToString() + "\nPais: " + Pais;
        }
    }
}
