using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad1.Domain
{
    public class Factura
    {
        public int nroFactura { get; set; }
        public DateTime Fecha{ get; set; }
        public FormaPago formaPago { get; set; }
        public string cliente { get; set; }
        public List<DetalleFactura>? Detalles { get; set; }
        public override string ToString()
        {
            return nroFactura + " - " + Fecha + " - " + formaPago + " - " + cliente;
        }
    }
}
