using Actividad1.Domain;
using Actividad1.Data.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad1.Data.Implementations
{
    public class FacturaRepository : IFacturaRepository
    {
        public bool Delete(int id)
        {
            // Preparar parámetros
            List<SpParameter> param = new List<SpParameter>()
            {
                new SpParameter()
                {
                    Name = "@nro_factura",
                    Valor = id
                }
            };

            // Eliminamos el registro correspondiente a través del SP
            return DataHelper.GetInstance().ExecuteSpDml("SP_REGISTRAR_BAJA_Factura", param);
            //throw new NotImplementedException();
        }

        public List<Factura> GetAll()
        {
            List<Factura> lst = new List<Factura>();

            var dt = DataHelper.GetInstance().ExecuteSPQuery("SP_RECUPERAR_FACTURAS");
            foreach(DataRow row in dt.Rows)
            {
                Factura f = new Factura();
                f.nroFactura = (int)row["nro_factura"];
                f.Fecha = (DateTime)row["fecha"];
                FormaPago formaPago = new FormaPago();
                formaPago.idFormaPago = (int)row["id_forma_pago"];
                formaPago.Nombre = (string)row["forma_pago"];
                f.formaPago = formaPago;
                f.cliente = (string)row["cliente"];
                lst.Add(f);
            }
            return lst;
        }

        public Factura GetByID(int id)
        {
            List<SpParameter> param = new List<SpParameter>()
            {
                new SpParameter(){
                    Name = "@nro_factura",
                    Valor = id,
                }
            };
            var dt = DataHelper.GetInstance().ExecuteSPQuery("SP_RECUPERAR_FACTURA_POR_CODIGO", param);

            // Si vino un registro, lo mapeamos a Product y lo retornamos
            if (dt != null && dt.Rows.Count > 0)
            {

                Factura f = new Factura()
                {
                    nroFactura = (int)dt.Rows[0]["nro_factura"],
                    Fecha = (DateTime)dt.Rows[0]["fecha"],
                    formaPago = null,
                    cliente = (string)dt.Rows[0]["cliente"]



                };

                return f;
            }

            return null;
        }
        

        public bool Save(Factura factura)
        {
            List<SpParameter> param = new List<SpParameter>()
            {
                new SpParameter("@nro_factura", factura.nroFactura),
                new SpParameter("@fecha", factura.Fecha),
  
                new SpParameter("@cliente",factura.cliente)
            };

            return DataHelper.GetInstance().ExecuteSpDml("SP_GUARDAR_FACTURA", param);
        }
    }
}
