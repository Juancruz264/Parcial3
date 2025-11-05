using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1.Modelos
{
    public class Venta
    {
        public int Id { get; set; }
        public Cliente ClienteVenta { get; set; }
        public Producto Producto { get; set; }
        public int Cantidad { get; set; }
        public DateTime FechaVenta { get; set; }
    }
}
