using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Obligatorio_POO2_2023
{
    public class Viajes
    {
        private int codigo;
        private int cantmaxPasajeros;
        private double precio;
        private int anden;
        private DateTime fecha_hora_salida;
        private DateTime fecha_hora_llegada;

        private static int numero = 0;

        private Terminal termViaje;
        private Compañia compViaje;

        public int Codigo
        {
            get { return codigo; } 
        }

        public int CanMaximaPasajeros
        {
            get { return cantmaxPasajeros; }
            set 
            {
                if (value <= 0 || value > 50 )
                {
                    throw new Exception("Debe de haber 1 pasajero o como maximo 50");
                }

                cantmaxPasajeros = value;
            }
        }

        public double Precio
        {
            get { return precio; }
            set
            {
                if (value <= 0)
                {
                    throw new Exception("El valor del precio no puede ser negativo ni valer 0 respectivamente");
                }

                precio = value;
            }
        }

        public int Anden
        {
            get { return anden; } 
            set
            {
                if (value <= 0 || value > 35)
                {
                    throw new Exception("Debe seleccionar uno de los 35 andenes disponibles");
                }

                anden = value;
            }
        }

        public DateTime FechaHoraSalida
        {
            get { return fecha_hora_salida; }
            set
            {
                if (value < DateTime.Now || value > DateTime.Now.AddMonths(1))
                    throw new Exception("La fecha-hora de salida no puede ser anterior a la actual o posterior a un mes");

                if (fecha_hora_llegada != default(DateTime) && fecha_hora_llegada < value)
                    throw new Exception("La fecha-hora de salida no puede ser posterior a la de llegada");

                fecha_hora_salida = value;
            }
        }

        public DateTime FechaHoraLlegada
        {
            get { return fecha_hora_llegada; }
            set
            {
                if (value <= fecha_hora_salida || value > DateTime.Now.AddMonths(1))
                {
                    throw new Exception("La fecha-hora de llegada no puede ser anterior a la de salida, ni exceder mas alla de un mes");
                }

                fecha_hora_llegada = value;
            }
        }

        public Compañia CompViajes
        {
            get { return compViaje; }
            set
            {
                if (value == null)
                {
                    throw new Exception("Debe ingresar la compañia del viaje");
                }

                compViaje = value;
            }
        }

        public Terminal TermViajes
        {
            get { return termViaje; }
            set
            {
                if (value == null)
                {
                    throw new Exception("Debe ingresar la terminal del viaje");
                }

                termViaje = value;
            }
        }

        public Viajes(int pCanMaximaPasajeros, double pPrecio, int pAnden, DateTime pFechaHoraSalida, DateTime pFechaHoraLlegada, Compañia pCompViajes, Terminal pTermViajes)
        {
            CanMaximaPasajeros = pCanMaximaPasajeros;
            Precio = pPrecio;
            Anden = pAnden;
            FechaHoraSalida = pFechaHoraSalida;
            FechaHoraLlegada = pFechaHoraLlegada;
            TermViajes = pTermViajes;
            CompViajes = pCompViajes;
            codigo = numero;
            numero++;
        }

        public override string ToString()
        {
            return "Codigo " + Codigo + "\nCantidad de pasajeros: " + CanMaximaPasajeros + "\nPrecio: " + Precio.ToString("0.############################") + "\nAnden: " + Anden + "\nFecha y hora de salida: " + FechaHoraSalida.ToString("dd/MM/yyyy - HH:mm") + "\nFecha y hora de llegada: " + FechaHoraLlegada.ToString("dd/MM/yyyy - HH:mm");
        }




















    }
}
