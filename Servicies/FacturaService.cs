using Actividad1.Data;
using Actividad1.Data.Implementations;
using Actividad1.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad1.Servicies
{
    public class FacturaService
    {
        private IFacturaRepository _repository;
        public FacturaService()
        {
            _repository = new FacturaRepository();
        }
        public List<Factura> GetFacturas() {
            return _repository.GetAll();
        }
        public Factura? GetFacturaById(int id) 
        {
            return _repository.GetByID(id);
        }
        public bool SaveFactura(Factura factura)
        {
           

            return _repository.Save(factura);
        }

        public bool DeleteFactura(int id)
        {
            // Verificamos que exista un producto con el mismo código
            var productEnBD = _repository.GetByID(id);

            // Si existe, lo eliminamos

            return productEnBD != null ? _repository.Delete(id) : false;

            // Operador ternario - Sintaxis
            // <expresión_lógica> ? <valor_true> : <valor_false>

            // La línea de arriba es equivalente a este bloque comentado
            /*
             *  bool exito;
             *  if (productEnBD != null)
             *  {
             *      exito = _repository.Delete(id);
             *  }
             *  else
             *  {
             *      exito = false;
             *  }
             *   return exito;
             */
        }

    }
}
