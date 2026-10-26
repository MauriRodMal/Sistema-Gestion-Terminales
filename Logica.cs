using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Obligatorio_POO2_2023
{
    public class Logica
    {
        private List<Viajes> colViajes;
        private List<Compañia> colCompañia;
        private List<Terminal> colTerminal;

        public Logica()
        {
            colViajes = new List<Viajes>();
            colCompañia = new List<Compañia>();
            colTerminal = new List<Terminal>();
        }

        #region Compañia

        public Compañia BuscarCompañia(string pNombre)
        {
            foreach (Compañia nombre in colCompañia)
            {
                if (nombre.NomCompañia == pNombre)
                {
                    return nombre;
                }
            }
            return null;
        }

        public void EliminarComp(Compañia pCompañia)
        {
            foreach (Viajes nombre in colViajes)
            {
                if (nombre.CompViajes == pCompañia)
                {
                    throw new Exception("La compañia esta asociada a un viaje - No es posible eliminarla");
                }
            }

            colCompañia.Remove(pCompañia);
        }

        public void AltaComp(Compañia pCompañia)
        {
            if (BuscarCompañia(pCompañia.NomCompañia) == null)
            {
                colCompañia.Add(pCompañia);
            }
            else
            {
                throw new Exception("La compañia ya existe");
            }
        }

        public List<Compañia> ListarCompañias()
        {
            return colCompañia;
        }

        public int ContarCompañias()
        {
            return colCompañia.Count;
        }

        #endregion

        #region Terminal

        public Terminal BuscarTerminal(string pCodigo)
        {
            foreach (Terminal codigo in colTerminal)
            {
                if (codigo.Codigo == pCodigo)
                {
                    return codigo;
                }
            }

            return null;
        }

        public void EliminarTerm(Terminal pTerminal)
        {
            foreach (Viajes codigo in colViajes)
            {
                if (codigo.TermViajes == pTerminal)
                {
                    throw new Exception("La terminal esta asociada a un viaje - No es posible eliminarla");
                }
            }

            colTerminal.Remove(pTerminal);
        }

        public void AltaTerm(Terminal pTerminal)
        {
            if (BuscarTerminal(pTerminal.Codigo) == null)
            {
                colTerminal.Add(pTerminal);
            }
            else
            {
                throw new Exception("La terminal ya existe");
            }
        }

        public List<Terminal> ListarTerminales()
        {
            return colTerminal;
        }

        public int ContarTerminales()
        {
            return colTerminal.Count;
        }

        public int ContarViajesPorTerminal(Terminal pTerminal)
        {
            int sumar = 0;

            foreach (Viajes buscar in colViajes)
            {
                if (buscar.TermViajes == pTerminal)
                {
                    sumar++;
                }
            }
            return sumar;
        }

        #endregion

        #region Viaje

        public Viajes BuscarViajes(int pCodigo)
        {
            foreach (Viajes codigo in colViajes)
            {
                if (codigo.Codigo == pCodigo)
                {
                    return codigo;
                }
            }

            return null;
        }

        public void AltaViajes(Viajes pViaje)
        {
            if (BuscarViajes(pViaje.Codigo) == null)
            {
                colViajes.Add(pViaje);
            }
            else
            {
                throw new Exception("El viaje ya existe");
            }
        }

        public List<Viajes> ListarViajesPorFecha(DateTime fechauno, DateTime fechados)
        {
            if (fechauno.Date > fechados.Date)
                throw new Exception("La fecha de inicio no puede ser posterior a la fecha de fin.");

            List<Viajes> listaViajes = new List<Viajes>();

            foreach (Viajes viaje in colViajes)
            {
                if (viaje.FechaHoraSalida.Date >= fechauno.Date && viaje.FechaHoraSalida.Date <= fechados.Date)
                {
                    listaViajes.Add(viaje);
                }
            }
            return listaViajes;
        }

        public List<Viajes> ListarViajesMesAño(Terminal terminal, int mes, int año)
        {
            if (terminal == null)
                throw new Exception("Debe seleccionar una terminal válida.");

            if (mes < 1 || mes > 12)
                throw new Exception("El mes debe estar comprendido entre 1 y 12.");

            if (año < 1 || año > 9999)
                throw new Exception("El año debe estar comprendido entre 1 y 9999.");

            List<Viajes> listaViajes = new List<Viajes>();

            foreach (Viajes viaje in colViajes)
            {
                if (viaje.TermViajes == terminal && viaje.FechaHoraSalida.Year == año && viaje.FechaHoraSalida.Month == mes)
                {
                    listaViajes.Add(viaje);
                }
            }
            return listaViajes;
        }

        public int ContarViajes()
        {
            return colViajes.Count;
        }
        #endregion
    }
}
