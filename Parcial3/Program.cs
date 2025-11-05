using System;
using ClassLibrary1;
using ClassLibrary1.Data;
using ClassLibrary1.Modelos;
class Program
{
    static void Main(string[] args)
    {
        using var db = new AplicationDBContext();
        bool Salida = false;

        while (!Salida)
        {
            Console.WriteLine("MENÚ DE TIENDA\n\r 1. Registrar Producto \n\r 2. Registrar nuevo cliente \n\r 3.Registrar nueva venta \n\r 4. Mostrar reporte \n\r 5.Salir");
            int opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Clear();
                    Metodos.RegistrarNuevoproducto(db);
                    Console.ReadKey();
                    Console.Clear();
                    break;
                case 2:
                    Console.Clear();
                    Metodos.RegistrarCliente(db);
                    Console.ReadKey();
                    Console.Clear();
                    break;

                case 3:
                    Console.Clear();
                    Metodos.RegistrarNuevaVenta(db);
                    Console.ReadKey();
                    Console.Clear();
                    break;
                case 4:
                    Console.Clear();
                    Metodos.ReporteVentas(db);
                    Console.ReadKey();
                    Console.Clear();
                    break;
                case 5:
                    Salida = true;
                    break;
                default:
                    Console.WriteLine("Opción inválida");
                    Console.WriteLine("Presione algún botón");
                    Console.ReadKey();
                    Console.Clear();
                    break;
            }
        }
    }
}