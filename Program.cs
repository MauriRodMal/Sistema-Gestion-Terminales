using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Obligatorio_POO2_2023
{
    class Program
    {
        static void Main(string[] args)
        {
            Menu();
        }

        public static void Menu()
        {
            Logica programa = new Logica();

            List<Compañia> compañia;
            List<Terminal> terminal;
            List<Viajes> viaje;

            int opcion = 0;

            while (opcion != 9)
            {
                try
                {
                    Console.Clear();
                    Console.WriteLine("---------- USTED A INGRESADO AL MENU ----------");
                    Console.WriteLine("\t 1 - Mantenimiento de compañias");
                    Console.WriteLine("\t 2 - Mantenimiento de terminal nacional");
                    Console.WriteLine("\t 3 - Mantenimiento de terminal internacional");
                    Console.WriteLine("\t 4 - Agregar Viaje");
                    Console.WriteLine("\t 5 - Listado de todas las compañias");
                    Console.WriteLine("\t 6 - Listado de terminales");
                    Console.WriteLine("\t 7 - Listado de viajes por fecha");
                    Console.WriteLine("\t 8 - Listado de viajes por terminal (mes-año)");
                    Console.WriteLine("\t 9 - Salir");

                    opcion = PidoNumero("\n\nIngrese su opcion: ", 1, 9);
                    Console.Clear();

                    switch (opcion)
                    {
                        case 1:

                            string comp;

                            while (true)
                            {
                                comp = PidoTexto("Ingrese el nombre de la compañia: ");

                                if (comp.Length > 20)
                                {
                                    Console.WriteLine("El nombre de la compañia no puede exceder los 20 caracteres");
                                }
                                else
                                {
                                    break;
                                }
                            }
                            Compañia buscarcomp = programa.BuscarCompañia(comp);
                            Console.Clear();

                            if (buscarcomp != null)
                            {
                                int numero = 0;

                                while (numero != 4)
                                {
                                    try
                                    {   
                                        Console.WriteLine("1 - Para eliminar la compañia");
                                        Console.WriteLine("2 - Para modificar la compañia");
                                        Console.WriteLine("3 - Para salir de la opcion ");

                                        numero = PidoNumero("\nIngrese su opcion: ", 1, 3);
                                        Console.Clear();

                                        if (numero == 1)
                                            EliminarCompañia(buscarcomp, programa);
                                        else if (numero == 2)
                                            ModificarCompañia(buscarcomp, programa);
                                        else if (numero == 3)
                                            break;
                                        break;
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine(ex.Message);
                                        Console.ReadLine();
                                    }
                                }
                            }
                            else if (buscarcomp == null) 
                            {
                                int numero = 0;

                                while (numero != 3)
                                {
                                    try
                                    { 
                                        Console.WriteLine("1 - Para dar de Alta a la compañia");
                                        Console.WriteLine("2 - Para salir de la opcion");

                                        numero = PidoNumero("\nIngrese su opcion: ", 1, 2);
                                        Console.Clear();

                                        if (numero == 1)
                                            AltaCompañia(comp, programa);
                                        else if (numero == 2)
                                            break;
                                        break;
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine(ex.Message);
                                        Console.ReadLine();
                                    }
                                }
                            }
                            break;
                        case 2:
                            {
                                string termnac;
                                Terminal buscartermnac = null;
                                bool salirNac = false;

                                while (true)
                                {
                                    termnac = PidoTexto("Ingrese el codigo de la terminal: ");

                                    if (termnac.Length != 6 ||
                                        !System.Text.RegularExpressions.Regex.IsMatch(termnac, @"^[a-zA-Z]{6}$"))
                                    {
                                        Console.WriteLine("El codigo debe contener exactamente 6 letras");
                                        continue;
                                    }

                                    Terminal encontrada = programa.BuscarTerminal(termnac);

                                    if (encontrada != null && !(encontrada is Nacionales))
                                    {
                                        Console.WriteLine("Ese codigo ya pertenece a una terminal internacional.");

                                        if (Salir())
                                        {
                                            salirNac = true;
                                            break;
                                        }

                                        continue;
                                    }

                                    buscartermnac = encontrada;
                                    break;
                                }

                                if (salirNac)
                                    break;

                                Console.Clear();

                                if (buscartermnac != null)
                                {
                                    int numero = 0;

                                    while (numero != 4)
                                    {
                                        try
                                        {
                                            Console.WriteLine("1 - Para eliminar la terminal nacional");
                                            Console.WriteLine("2 - Para modificar la terminal nacional");
                                            Console.WriteLine("3 - Para salir de la opcion");

                                            numero = PidoNumero("\nIngrese su opcion: ", 1, 3);
                                            Console.Clear();

                                            if (numero == 1)
                                                EliminarTerminal(buscartermnac, programa);
                                            else if (numero == 2)
                                                ModificarTerminalNac(buscartermnac, programa);
                                            else if (numero == 3)
                                                break;

                                            break;
                                        }
                                        catch (Exception ex)
                                        {
                                            Console.WriteLine(ex.Message);
                                            Console.ReadLine();
                                        }
                                    }
                                }
                                else
                                {
                                    int numero = 0;

                                    while (numero != 3)
                                    {
                                        try
                                        {
                                            Console.WriteLine("1 - Para dar de Alta a la terminal nacional");
                                            Console.WriteLine("2 - Para salir de la opcion");

                                            numero = PidoNumero("\nIngrese su opcion: ", 1, 2);
                                            Console.Clear();

                                            if (numero == 1)
                                                AltaTerminalNac(termnac, programa);
                                            else if (numero == 2)
                                                break;

                                            break;
                                        }
                                        catch (Exception ex)
                                        {
                                            Console.WriteLine(ex.Message);
                                            Console.ReadLine();
                                        }
                                    }
                                }

                                break;
                            }
                        case 3:
                            {
                                string termint;
                                Terminal buscartermint = null;
                                bool salirInt = false;

                                while (true)
                                {
                                    termint = PidoTexto("Ingrese el codigo de la terminal: ");

                                    if (termint.Length != 6 ||
                                        !System.Text.RegularExpressions.Regex.IsMatch(termint, @"^[a-zA-Z]{6}$"))
                                    {
                                        Console.WriteLine("El codigo debe contener exactamente 6 letras");
                                        continue;
                                    }

                                    Terminal encontrada = programa.BuscarTerminal(termint);

                                    if (encontrada != null && !(encontrada is Internacionales))
                                    {
                                        Console.WriteLine("Ese codigo ya pertenece a una terminal nacional.");

                                        if (Salir())
                                        {
                                            salirInt = true;
                                            break;
                                        }

                                        continue;
                                    }

                                    buscartermint = encontrada;
                                    break;
                                }

                                if (salirInt)
                                    break;

                                Console.Clear();

                                if (buscartermint != null)
                                {
                                    int numero = 0;

                                    while (numero != 4)
                                    {
                                        try
                                        {
                                            Console.WriteLine("1 - Para eliminar la terminal internacional");
                                            Console.WriteLine("2 - Para modificar la terminal internacional");
                                            Console.WriteLine("3 - Para salir de la opcion");

                                            numero = PidoNumero("\nIngrese su opcion: ", 1, 3);
                                            Console.Clear();

                                            if (numero == 1)
                                                EliminarTerminal(buscartermint, programa);
                                            else if (numero == 2)
                                                ModificarTerminalInt(buscartermint, programa);
                                            else if (numero == 3)
                                                break;

                                            break;
                                        }
                                        catch (Exception ex)
                                        {
                                            Console.WriteLine(ex.Message);
                                            Console.ReadLine();
                                        }
                                    }
                                }
                                else
                                {
                                    int numero = 0;

                                    while (numero != 3)
                                    {
                                        try
                                        {
                                            Console.WriteLine("1 - Para dar de Alta a la terminal internacional");
                                            Console.WriteLine("2 - Para salir de la opcion");

                                            numero = PidoNumero("\nIngrese su opcion: ", 1, 2);
                                            Console.Clear();

                                            if (numero == 1)
                                                AltaTerminalInt(termint, programa);
                                            else if (numero == 2)
                                                break;

                                            break;
                                        }
                                        catch (Exception ex)
                                        {
                                            Console.WriteLine(ex.Message);
                                            Console.ReadLine();
                                        }
                                    }
                                }

                                break;
                            }
                        case 4:  

                            int viaje_ = 0;

                            while (viaje_ != 3)
	                        {
                                try
                                {
                                    Console.WriteLine("1 - Para Agregar Viaje");
                                    Console.WriteLine("2 - Para salir de la opcion");

                                    viaje_ = PidoNumero("\nIngrese su opcion: ", 1, 2);
                                    Console.Clear();

                                    if (viaje_ == 1)
                                        AgregarViaje(programa);
                                    else if (viaje_ == 2)
                                        break;
                                    break;
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine(ex.Message);
                                    Console.ReadLine();
                                }
	                        }
                            break; 
                        case 5:
                            if (programa.ContarCompañias() > 0)
                            {
                                Console.WriteLine("\tListado de compañias");
                                Console.WriteLine();

                                compañia = programa.ListarCompañias();
                                Console.WriteLine();

                                foreach (Compañia listarcomp in compañia)
                                {
                                    Console.WriteLine(listarcomp.ToString());
                                    Console.WriteLine();
                                }
                                Console.ReadLine();
                            }
                            else
                            {
                                Console.WriteLine("No hay compañias en el sistema");
                                Console.ReadLine();
                                if (Salir())
                                    break;
                            }
                            break;

                        case 6:
                            if (programa.ContarTerminales() > 0)
                            {
                                int eleccion = 0;

                                while (eleccion != 4)
                                {
                                    try
                                    {
                                        Console.WriteLine("1 - Para listar terminales nacionales");
                                        Console.WriteLine("2 - Para listar terminales internacionales");
                                        Console.WriteLine("3 - Para salir de la opcion ");

                                        eleccion = PidoNumero("\nIngrese su opcion: ", 1, 3);
                                        Console.Clear();

                                        if (eleccion == 1)
                                        {
                                            Console.WriteLine("\tListado de terminales nacionales");
                                            Console.WriteLine();

                                            terminal = programa.ListarTerminales();
                                            Console.WriteLine();

                                            foreach (Nacionales nombrenac in terminal.OfType<Nacionales>())
                                            {
                                                Console.WriteLine(nombrenac.ToString());
                                                Console.WriteLine("Cantidad de viajes hacia la terminal: " + programa.ContarViajesPorTerminal(nombrenac));
                                                Console.WriteLine();
                                            }
                                            Console.ReadLine();
                                            break;
                                        }
                                        else if (eleccion == 2)
                                        {
                                            Console.WriteLine("\tListado de terminales internacionales");
                                            Console.WriteLine();

                                            terminal = programa.ListarTerminales();
                                            Console.WriteLine();

                                            foreach (Internacionales nombreint in terminal.OfType<Internacionales>())
                                            {
                                                Console.WriteLine(nombreint.ToString());
                                                Console.WriteLine("Cantidad de viajes hacia la terminal: " + programa.ContarViajesPorTerminal(nombreint));
                                                Console.WriteLine();
                                            }
                                            Console.ReadLine();
                                            break;
                                        }
                                        else if (eleccion == 3)
                                            break;
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine(ex.Message);
                                        Console.ReadLine();
                                        if (Salir())
                                            break;
                                    }
                                }
                            }
                            else
                            {
                                Console.WriteLine("No hay terminales en el sistema");
                                Console.ReadLine();
                                if (Salir())
                                    break;
                            }
                            break;

                        case 7:
                            if (programa.ContarViajes() > 0)
                            {
                                DateTime fechauno;
                                DateTime fechados;

                                while (true)
                                {
                                    try
                                    {
                                        Console.WriteLine("Ingrese la fecha de inicio de busqueda en el siguiente formato dd/MM/yyyy: ");
                                        string texto = Console.ReadLine();

                                        if (string.IsNullOrWhiteSpace(texto))
                                        {
                                            Console.WriteLine("Debe ingresar una fecha.");
                                            continue;
                                        }

                                        fechauno = Convert.ToDateTime(texto).Date;
                                        break;
                                    }
                                    catch (Exception)
                                    {
                                        Console.WriteLine("La fecha ingresada no es valida. Intente nuevamente.");
                                    }
                                }

                                while (true)
                                {
                                    try
                                    {
                                        Console.WriteLine("Ingrese la fecha de fin de busqueda en el siguiente formato dd/MM/yyyy: ");
                                        string texto = Console.ReadLine();

                                        if (string.IsNullOrWhiteSpace(texto))
                                        {
                                            Console.WriteLine("Debe ingresar una fecha.");
                                            continue;
                                        }

                                        fechados = Convert.ToDateTime(texto).Date;

                                        if (fechauno > fechados)
                                        {
                                            Console.WriteLine("La fecha de inicio no puede ser posterior a la fecha de fin.");
                                            continue;
                                        }

                                        break;
                                    }
                                    catch (Exception)
                                    {
                                        Console.WriteLine("La fecha ingresada no es valida. Intente nuevamente.");
                                    }
                                }

                                viaje = programa.ListarViajesPorFecha(fechauno, fechados);

                                if (viaje.Count == 0)
                                {
                                    Console.WriteLine("No hay viajes en el rango de fechas ingresado.");
                                    Console.ReadLine();
                                }
                                else
                                {
                                    foreach (Viajes buscar in viaje)
                                    {
                                        Console.WriteLine(buscar.ToString());
                                        Console.WriteLine();
                                    }

                                    Console.ReadLine();
                                }
                            }
                            else
                            {
                                Console.WriteLine("No hay viajes en el sistema");
                                Console.ReadLine();

                                if (Salir())
                                    break;
                            }

                            break;

                        case 8:
                            if (programa.ContarViajes() > 0)
                            {
                                Terminal terminaal = null;
                                bool salirBusqueda = false;

                                while (terminaal == null && !salirBusqueda)
                                {
                                    try
                                    {
                                        string ter = PidoTexto("Ingrese el codigo de la terminal de destino: ");
                                        terminaal = programa.BuscarTerminal(ter);

                                        if (terminaal == null)
                                        {
                                            Console.WriteLine("No existe una terminal con ese codigo.");

                                            if (Salir())
                                                salirBusqueda = true;
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine(ex.Message);
                                    }
                                }

                                if (terminaal != null)
                                {
                                    int mes;

                                    while (true)
                                    {
                                        try
                                        {
                                            mes = PidoNumeroGrande("Ingrese el mes (1-12): ", 1, 12);
                                            break;
                                        }
                                        catch (Exception ex)
                                        {
                                            Console.WriteLine(ex.Message);
                                        }
                                    }

                                    int año;

                                    while (true)
                                    {
                                        try
                                        {
                                            año = PidoNumeroGrande("Ingrese el año: ", 1, 9999);
                                            break;
                                        }
                                        catch (Exception ex)
                                        {
                                            Console.WriteLine(ex.Message);
                                        }
                                    }

                                    viaje = programa.ListarViajesMesAño(terminaal, mes, año);

                                    if (viaje.Count == 0)
                                    {
                                        Console.WriteLine("No hay viajes para esa terminal en el mes y año ingresados.");
                                        Console.ReadLine();
                                    }
                                    else
                                    {
                                        foreach (Viajes buscar in viaje)
                                        {
                                            Console.WriteLine(buscar.ToString());
                                            Console.WriteLine();
                                        }

                                        Console.ReadLine();
                                    }
                                }
                            }
                            else
                            {
                                Console.WriteLine("No hay viajes en el sistema");
                                Console.ReadLine();

                                if (Salir())
                                    break;
                            }
                            break;

                        case 9:
                            Console.WriteLine("Usted opto por salir, que tenga un excelente dia");
                            Console.ReadLine();
                            break;

                        default:
                            Console.WriteLine("Error: La opcion ingresada no es valida, vuelva a ingresarla");
                            Console.ReadLine();
                            break;
                    }
                }

                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.ReadLine();
                }
            }
        }

        public static void EliminarCompañia(Compañia compañia, Logica programa)
        {
            try
            {
                programa.EliminarComp(compañia);
                Console.WriteLine("Se elimino la compañia con exito");
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.ReadLine();
            }
        }
                
        public static void ModificarCompañia(Compañia compañia, Logica programa)
        {
            bool modificar; 

            while (true)
            {
                try
                {
                    Console.WriteLine("Ingrese la letra m si quiere modificar el nombre: ");
                    modificar = ("m" == Console.ReadLine().Trim().ToLower());
                    if (modificar)
                    {
                        while (true)
                        {
                            try
                            {
                                string nombre = PidoTexto("Ingrese el nuevo nombre de la compañia: ");
                                Compañia buscarnombre = programa.BuscarCompañia(nombre);

                                if (buscarnombre == null || buscarnombre == compañia)
                                {
                                    compañia.NomCompañia = nombre;
                                    Console.WriteLine("El nombre se modifico con exito");
                                    break;
                                }
                                else
                                {
                                    Console.WriteLine("\nYa existe una compañia con ese nombre");
                                    if (Salir())
                                        break;
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                                Console.ReadLine();
                            }
                        }
                    }

                    Console.WriteLine("Ingrese la letra m si quiere modificar la direccion: ");
                    modificar = ("m" == Console.ReadLine().Trim().ToLower());
                    if (modificar)
                    {
                        compañia.Direccion = PidoTexto("Ingrese la nueva direccion de la compañia: ");
                        Console.WriteLine("La direccion se modifico con exito");
                    }

                    Console.WriteLine("Ingrese la letra m si quiere modificar el numero de contacto: ");
                    modificar = ("m" == Console.ReadLine().Trim().ToLower());
                    if (modificar)
                    {
                        compañia.NumeroContacto = PidoNumeroGrande("Ingrese el nuevo numero de contacto: ", 10000000, 99999999);
                        Console.WriteLine("El numero de contacto se modifico con exito");
                    }

                    Console.WriteLine("\t\tDatos actualizados");
                    Console.ReadLine();
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.ReadLine();
                }
            }
        }

        public static void AltaCompañia(string nombre, Logica programa)
        {
            while (true)
            {
                try
                {
                    string _nombre = nombre;

                    Console.WriteLine("Ingrese la direccion de la compañia: ");
                    string _direccion = Console.ReadLine().Trim();

                    int _numero = PidoNumeroGrande("Ingrese el telefono de la compañia: ", 10000000, 99999999);

                    Compañia _compañia = new Compañia(_nombre, _direccion, _numero);
                    programa.AltaComp(_compañia);

                    Console.WriteLine("El alta se realizo con exito");
                    Console.ReadLine();
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.ReadLine();
                    if (Salir())
                    {
                        Console.WriteLine("Saliendo de la opcion alta");
                        break;
                    }
                }
            }
        }

        public static void EliminarTerminal(Terminal terminal, Logica programa)
        {
            try
            {
                programa.EliminarTerm(terminal);
                Console.WriteLine("Se elimino la terminal con exito");
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.ReadLine();
            }
        }

        public static void ModificarTerminalNac(Terminal terminal, Logica programa)
        {
            bool modificar;

            while (true)
            {
                try
                {
                    Console.WriteLine("Ingrese la letra m si quiere modificar el codigo: ");
                    modificar = ("m" == Console.ReadLine().Trim().ToLower());
                    if (modificar)
                    {
                        while (true)
                        {
                            try
                            {
                                string codigo = PidoTexto("Ingrese el nuevo codigo de la terminal nacional: ");
                                Terminal buscarnombre = programa.BuscarTerminal(codigo);

                                if (buscarnombre == null || buscarnombre == terminal)
                                {
                                    terminal.Codigo = codigo;
                                    Console.WriteLine("El codigo se modifico con exito");
                                    break;
                                }
                                else
                                {
                                    Console.WriteLine("\nYa existe una terminal con ese codigo");
                                    if (Salir())
                                        break;
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                                Console.ReadLine();
                            }
                        }
                    }

                    Console.WriteLine("Ingrese la letra m si quiere modificar el nombre de la ciudad: ");
                    modificar = ("m" == Console.ReadLine().Trim().ToLower());
                    if (modificar)
                    {
                        terminal.Nombrec = PidoTexto("Ingrese el nuevo nombre de la ciudad: ");
                        Console.WriteLine("El nombre se modifico con exito");
                    }

                    Console.WriteLine("Ingrese la letra t si cuenta con servicio de taxis, cualquier otra tecla si no: ");
                    ((Nacionales)terminal).ServiciodeTaxi = ("t" == Console.ReadLine().Trim().ToLower());

                    Console.WriteLine("\t\tDatos actualizados");
                    Console.ReadLine();
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.ReadLine();
                }
            }
        }

        public static void AltaTerminalNac(string codigo, Logica programa)
        {
            bool taxi; 

            while (true)
            {
                try 
                {
                    string _codigo = codigo;

                    Console.WriteLine("Ingrese la ciudad en donde esta la terminal: ");
                    string _nomCiudad = Console.ReadLine().Trim();

                    Console.WriteLine("Ingrese la letra t si cuenta con servicio de taxis: ");
                    taxi = ("t" == Console.ReadLine().Trim().ToLower());
                    if (taxi)
	                {
                        taxi = true;
	                }
                    else
                    {
                        taxi = false;
                    }

                    Terminal _terminal = new Nacionales(_codigo, _nomCiudad, taxi);
                    programa.AltaTerm(_terminal);

                    Console.WriteLine("El alta se realizo con exito");
                    Console.ReadLine();
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.ReadLine();
                    if (Salir())
                    {
                        Console.WriteLine("Saliendo de la opcion alta");
                        break;
                    }
                }
            }
        }

        public static void ModificarTerminalInt(Terminal terminal, Logica programa)
        {
            bool modificar;

            while (true)
            {
                try
                {
                    Console.WriteLine("Ingrese la letra m si quiere modificar el codigo de la terminal: ");
                    modificar = ("m" == Console.ReadLine().Trim().ToLower());
                    if (modificar)
                    {
                        while (true)
                        {
                            try
                            {
                                string codigo = PidoTexto("Ingrese el nuevo codigo de la terminal internacional: ");
                                Terminal buscarnombre = programa.BuscarTerminal(codigo);

                                if (buscarnombre == null || buscarnombre == terminal)
                                {
                                    terminal.Codigo = codigo;
                                    Console.WriteLine("El codigo se modifico con exito");
                                    break;
                                }
                                else
                                {
                                    Console.WriteLine("\nYa existe una terminal con ese codigo");
                                    if (Salir())
                                        break;
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                                Console.ReadLine();
                            }
                        }
                    }

                    Console.WriteLine("Ingrese la letra m si quiere modificar el nombre de la ciudad: ");
                    modificar = ("m" == Console.ReadLine().Trim().ToLower());
                    if (modificar)
                    {
                        terminal.Nombrec = PidoTexto("Ingrese el nuevo nombre: ");
                        Console.WriteLine("El nombre se modifico con exito");
                    }

                    Console.WriteLine("Ingrese la letra m si quiere modificar el nombre del pais: ");
                    modificar = ("m" == Console.ReadLine().Trim().ToLower());

                    if (modificar)
                    {
                        while (true)
                        {
                            try
                            {
                                ((Internacionales)terminal).Pais = PidoTexto("Ingrese el nuevo nombre: ");
                                Console.WriteLine("El nombre se modifico con exito");
                                break;
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                        }
                    }

                    Console.WriteLine("\t\tDatos actualizados");
                    Console.ReadLine();
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.ReadLine();
                }
            }
        }

        public static void AltaTerminalInt(string codigo, Logica programa)
        {
            while (true)
            {
                try
                {
                    string _codigo = codigo;

                    Console.WriteLine("Ingrese la ciudad en donde esta la terminal internacional: ");
                    string _nomCiudad = Console.ReadLine().Trim();

                    Console.WriteLine("Ingrese el pais de la terminal internacional: ");
                    string _pais = Console.ReadLine().Trim();

                    Terminal _terminal = new Internacionales(_codigo, _nomCiudad, _pais);
                    programa.AltaTerm(_terminal);

                    Console.WriteLine("El alta se realizo con exito");
                    Console.ReadLine();
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.ReadLine();
                    if (Salir())
                    {
                        Console.WriteLine("Saliendo de la opcion alta");
                        break;
                    }
                }
            }
        }
        public static void AgregarViaje(Logica programa)
        {
            string _iden;
            Compañia compañiaa;

            while (true)
            {
                _iden = PidoTexto("Ingrese el identificador de la compañia: ");
                compañiaa = programa.BuscarCompañia(_iden);

                if (compañiaa != null)
                    break;

                Console.WriteLine("No existe una compañia con dicho identificador.");

                if (Salir())
                {
                    Console.WriteLine("Saliendo de la opcion alta");
                    return;
                }
            }

            string _codigo;
            Terminal terminaal;

            while (true)
            {
                _codigo = PidoTexto("Ingrese el codigo de la terminal: ");
                terminaal = programa.BuscarTerminal(_codigo);

                if (terminaal != null)
                    break;

                Console.WriteLine("No existe la terminal con dicho codigo.");

                if (Salir())
                {
                    Console.WriteLine("Saliendo de la opcion alta");
                    return;
                }
            }

            int cantpasajeros;

            while (true)
            {
                try
                {
                    Console.WriteLine("Ingrese la cantidad de pasajeros: ");
                    cantpasajeros = Convert.ToInt16(Console.ReadLine());

                    if (cantpasajeros < 1 || cantpasajeros > 50)
                    {
                        Console.WriteLine("Debe de haber 1 pasajero o como maximo 50.");
                        continue;
                    }

                    break;
                }
                catch (Exception)
                {
                    Console.WriteLine("Debe ingresar un numero valido de pasajeros.");
                }
            }

            double precio;

            while (true)
            {
                try
                {
                    Console.WriteLine("Ingrese el precio: ");
                    precio = Convert.ToDouble(Console.ReadLine());

                    if (precio <= 0)
                    {
                        Console.WriteLine("El precio debe ser mayor que cero.");
                        continue;
                    }

                    break;
                }
                catch (Exception)
                {
                    Console.WriteLine("Debe ingresar un precio numerico valido.");
                }
            }

            int anden;

            while (true)
            {
                try
                {
                    Console.WriteLine("Ingrese el anden: ");
                    anden = Convert.ToInt16(Console.ReadLine());

                    if (anden < 1 || anden > 35)
                    {
                        Console.WriteLine("Debe seleccionar uno de los 35 andenes disponibles.");
                        continue;
                    }

                    break;
                }
                catch (Exception)
                {
                    Console.WriteLine("Debe ingresar un numero valido para el anden.");
                }
            }

            DateTime fecha;

            while (true)
            {
                try
                {
                    Console.WriteLine("Ingrese la fecha y hora de salida en este formato dd/MM/yyyy - HH:mm: ");
                    fecha = Convert.ToDateTime(Console.ReadLine());

                    if (fecha < DateTime.Now)
                    {
                        Console.WriteLine("La fecha-hora de salida no puede ser anterior a la actual.");
                        continue;
                    }

                    if (fecha > DateTime.Now.AddMonths(1))
                    {
                        Console.WriteLine("La fecha-hora de salida no puede ser posterior a un mes.");
                        continue;
                    }

                    break;
                }
                catch (Exception)
                {
                    Console.WriteLine("La fecha ingresada no es valida. Intente nuevamente.");
                }
            }

            DateTime _fecha;

            while (true)
            {
                try
                {
                    Console.WriteLine("Ingrese la fecha y hora de llegada en este formato dd/MM/yyyy - HH:mm: ");
                    _fecha = Convert.ToDateTime(Console.ReadLine());

                    if (_fecha <= fecha)
                    {
                        Console.WriteLine("La fecha-hora de llegada debe ser posterior a la de salida.");
                        continue;
                    }

                    if (_fecha > DateTime.Now.AddMonths(1))
                    {
                        Console.WriteLine("La fecha-hora de llegada no puede ser posterior a un mes.");
                        continue;
                    }

                    break;
                }
                catch (Exception)
                {
                    Console.WriteLine("La fecha ingresada no es valida. Intente nuevamente.");
                }
            }

            try
            {
                Viajes _viaje = new Viajes(cantpasajeros, precio, anden, fecha, _fecha, compañiaa, terminaal);

                programa.AltaViajes(_viaje);

                Console.WriteLine("El alta se realizo con exito");
                Console.WriteLine("\n\t" + _viaje.ToString());
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.ReadLine();
            }
        }

        static int PidoNumero(string mensaje, int minimo, int maximo)
        {
            int numero;

            while (true)
            {
                try
                {
                    Console.Write(mensaje);
                    numero = Convert.ToInt16(Console.ReadLine());

                    if (numero < minimo || numero > maximo)
                    {
                        Console.WriteLine("Debe ingresar un numero entre los valores solicitados: " + minimo + " - " + maximo);
                        Console.ReadLine();
                    }

                    else
                    {
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ocurrio un error con el numero solicitado: " + ex.Message);
                    Console.WriteLine();
                }
            }

            return numero;
        }

        static int PidoNumeroGrande(string mensaje, int minimo, int maximo)
        {
            int numero;

            while (true)
            {
                try
                {
                    Console.WriteLine(mensaje);
                    numero = Convert.ToInt32(Console.ReadLine());

                    if (numero < minimo || numero > maximo)
                    {
                        Console.WriteLine("Debe ingresar un numero entre los valores solicitados: " + minimo + " - " + maximo);
                    }

                    else
                    {
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Debe ingresar un numero entre los valores solicitados: " + minimo + " - " + maximo);
                    Console.WriteLine();
                }
            }

            return numero;
        }

        static string PidoTexto(string mensaje)
        {
            string texto;

            while (true)
            {
                Console.WriteLine(mensaje);
                texto = Console.ReadLine().Trim();

                if (texto == "")
                {
                    Console.WriteLine("Debe ingresar una palabra");
                    Console.WriteLine();
                }

                else
                {
                    break;
                }
            }
            return texto;
        }

        static bool Salir()
        {
            Console.Write("Ingrese la letra s si desea salir o enter para continuar: ");
            return ("S" == Console.ReadLine().Trim().ToUpper());
        }
    }
}