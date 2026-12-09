using System;
using System.Collections.Generic;
using System.Text;
namespace Entities
{
        public class Pago
        {
            public int IdPago { get; set; }
            public int IdContratacion { get; set; }
            public decimal Importe { get; set; }
            public DateTime FechaPago { get; set; }
            public string MetodoPago { get; set; } = "";
            public string Observaciones { get; set; } = "";
        }
}

