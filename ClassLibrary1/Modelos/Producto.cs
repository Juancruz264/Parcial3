using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1.Modelos
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
       public string Descripcion { get; set; }
       public decimal Precio { get; set; }
        public int CantidadVentas { get; set; }


    }
}
