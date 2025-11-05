using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibrary1.Data;

namespace ClassLibrary1.Modelos
{
    public class Metodos
    {
        public static void RegistrarNuevoproducto(AplicationDBContext db)
        {
            Console.WriteLine("Ingrese el nombre del producto:");
            string nombre = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                Console.WriteLine("El nombre del producto no puede estar vacío.");
                return;
            }
            Console.WriteLine("Ingrese la descripción del producto:");
            string descripcion = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(descripcion))
            {
                descripcion = "Sin descripción";
            }
            Console.WriteLine("Ingrese el precio del producto:");
            decimal precio = decimal.Parse(Console.ReadLine());
            Producto NuevoProducto = new Producto
            {
                Nombre = nombre,
                Descripcion = descripcion,
                Precio = precio,
                CantidadVentas = 0
            };
            db.Productos.Add(NuevoProducto);
            db.SaveChanges();
            Console.WriteLine("Producto registrado exitosamente.");
        }
        public static void RegistrarCliente(AplicationDBContext db)
        {
          Console.WriteLine("Ingrese nombre del cliente:");
            string nombre = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                Console.WriteLine("El nombre del cliente no puede estar vacío.");
                return;
            }

            Cliente NuevoCliente = new Cliente
            {
                Nombre = nombre,
               
            };
            db.Clientes.Add(NuevoCliente);
            db.SaveChanges();
            Console.WriteLine($"Cliente registrado exitosamente. Si Id es: {NuevoCliente.id} ");
        }
        public static void RegistrarNuevaVenta(AplicationDBContext db)
        {
            Console.WriteLine("Estos son los clientes que existen en la base de datos:");
            foreach (var cliente in db.Clientes)
            {
                Console.WriteLine($"Id: {cliente.id}, Nombre: {cliente.Nombre}");
            }
            Console.WriteLine("Ingrese el Id del cliente:");
            int clienteId = int.Parse(Console.ReadLine());
            var ClienteSeleccionado = db.Clientes.FirstOrDefault(c => c.id == clienteId);
            if (ClienteSeleccionado == null)
            {
                Console.WriteLine("Ingrese Id Válido.");
                return;
            }
            Console.WriteLine("Estos son los productos que existen en la base de datos:");
            foreach (var producto in db.Productos)
            {
                Console.WriteLine($"Id: {producto.Id}, Nombre: {producto.Nombre}, Precio: {producto.Precio}");
            }
            Console.WriteLine("Ingrese el Id del producto:");
            int productoId = int.Parse(Console.ReadLine());
            var ProductoSeleccionado = db.Productos.FirstOrDefault(p => p.Id == productoId);
            if (ProductoSeleccionado == null)
            {
                Console.WriteLine("Ingrese Id válido.");
                return;
            }
            Console.WriteLine("Ingrese la cantidad a vender:");
            int cantidad = int.Parse(Console.ReadLine());
            if (cantidad <= 0)
            {
                Console.WriteLine("debe de venderse por lo menos un producto.");
                return;
            }
            Venta NuevaVenta = new Venta
            {
                ClienteVenta = ClienteSeleccionado,
                Producto = ProductoSeleccionado,
                Cantidad = cantidad,
                FechaVenta = DateTime.Now
            };
            db.Ventas.Add(NuevaVenta);
            db.SaveChanges();
            Console.WriteLine("Venta registrada exitosamente.");
        }
        public static void ReporteVentas(AplicationDBContext db)
        {
            var ventasPorCliente = db.Ventas
                .GroupBy(i => i.ClienteVenta.Nombre)
                .ToList();
            Console.WriteLine("Reporte de Ventas por cliente:");
            foreach (var grupo in ventasPorCliente)
            {
                Console.WriteLine($"Cliente: {grupo.Key}");
                foreach (var venta in grupo)
                {
                    Console.WriteLine($"Producto: {venta.Producto.Nombre}, Cantidad: {venta.Cantidad}, Fecha: {venta.FechaVenta}");
                }
            }
        }
    }
}
