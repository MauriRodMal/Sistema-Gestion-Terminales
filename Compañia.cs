using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Obligatorio_POO2_2023
{
    public class Compañia
    {
        private string nombre_compañia;
        private string direccion;
        private int numContacto;

        public string NomCompañia
        {
            get { return nombre_compañia; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new Exception("Debe ingresar el nombre de la compañia");
                }
                else if (value.Trim().Length > 20)
                {
                    throw new Exception("El nombre de la compañia no puede exceder los 20 caracteres");
                }

                nombre_compañia = value;
            }
        }

        public string Direccion
        {
            get { return direccion; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new Exception("Debe ingresar una direccion para la respectiva compañia");
                }

                direccion = value;
            }
        }

        public int NumeroContacto
        {
            get { return numContacto; }
            set 
            {
                if (value < 10000000 || value > 99999999)
                {
                    throw new Exception("El numero de contacto debe contener 8 caracteres");
                }

                numContacto = value;
            }

        }

        public Compañia(string pNomCompañia, string pDireccion, int pNumeroContacto)
        {
            NomCompañia = pNomCompañia;
            Direccion = pDireccion;
            NumeroContacto = pNumeroContacto;
        }

        public override string ToString()
        {
            return "\nNombre de la compañia: " + NomCompañia + "\nDireccion: " + Direccion + "\nNumero de contacto: " + NumeroContacto;
        }
    }
}
