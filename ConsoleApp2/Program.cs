using System;

namespace SistemaVacaciones
{
    class Program
    {
        static void Main()
        {
            // Creamos los objetos de los jefes
            var super = new Supervisor();
            var gerente = new Gerente();
            var director = new Director();

            // Los encadenamos: el super le pasa al gerente, el gerente al director
            super.AsignarSiguiente(gerente);
            gerente.AsignarSiguiente(director);

            // Lista de pruebas
            var lista = new[]
            {
                new Solicitud("Ana", 1),
                new Solicitud("Luis", 5),
                new Solicitud("María", 15),
                new Solicitud("Carlos", 45)
            };

            Console.WriteLine("--- SISTEMA DE GESTIÓN DE PERMISOS ---");
            foreach (var s in lista)
            {
                super.Revisar(s);
            }

            Console.WriteLine("\nListo profe, presione cualquier tecla...");
            Console.ReadKey();
        }
    }
}