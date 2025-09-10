using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad1.Domain
{
    public class DetalleFactura
    {
        public int Id_detalle { get; set; }
        public Factura Nro_factura { get; set; }
        public Articulo IdArticulo { get; set; }
        public int Cantidad { get; set; }
    }
}
