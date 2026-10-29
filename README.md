# Sistema de Gestión de Terminales y Viajes

Aplicación de consola desarrollada en C# como proyecto académico de Programación Orientada a Objetos.

El sistema permite administrar compañías de transporte, terminales y viajes, incorporando validaciones de datos y consultas para facilitar la gestión de la información.

## Funcionalidades

### Gestión de compañías y terminales

- Mantenimiento de compañías de transporte.
- Mantenimiento de terminales nacionales.
- Mantenimiento de terminales internacionales.
- Listado de compañías registradas.
- Listado de terminales.

### Gestión de viajes

- Registro de viajes asociados a compañías y terminales existentes.
- Validación de los datos ingresados al registrar un viaje.
- Control de cantidad de pasajeros, precio, andén y fechas.
- Consulta de viajes por rango de fechas.
- Consulta de viajes por terminal, mes y año.

## Tecnologías utilizadas

- **Lenguaje:** C#
- **Plataforma:** .NET Framework 4.8
- **Entorno de desarrollo:** Visual Studio
- **Paradigma:** Programación Orientada a Objetos

## Estructura del proyecto

El código se organiza en distintos archivos C# para separar las responsabilidades principales:

- `Program.cs`: menú principal e interacción con el usuario.
- `Logica.cs`: lógica de gestión y operaciones del sistema.
- `Compañia.cs`: representación de las compañías de transporte.
- `Terminal.cs`: representación de las terminales.
- `Nacionales.cs`: terminales nacionales.
- `Internacionales.cs`: terminales internacionales.
- `Viajes.cs`: información y operaciones relacionadas con los viajes.

## Ejecución del proyecto

1. Descargar o clonar el repositorio.
2. Abrir `Obligatorio POO2 2023.csproj` con Visual Studio.
3. Compilar la solución.
4. Ejecutar la aplicación desde Visual Studio.

## Estado del proyecto

Proyecto académico finalizado en su versión actual.

## Capturas de pantalla

### Menú principal

![Menú principal del sistema](images/menu-principal.PNG)

### Registro de un viaje

![Registro de un viaje](images/registro-viaje.PNG)

## Autor

**Mauricio Rodriguez**

GitHub: [@MauriRodMal](https://github.com/MauriRodMal)

Repositorio: [Sistema-Gestion-Terminales](https://github.com/MauriRodMal/Sistema-Gestion-Terminales)
