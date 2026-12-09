using System;
using System.Collections.Generic;
using System.Text;

namespace Entities
{
    public class DetalleContratacion
    {
        public int IdDetalle { get; set; }
        public int IdContratacion { get; set; }
        public int IdEquipo { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
    }
}
