using System;
using System.Collections.Generic;
using System.Text;

    namespace Entities
    {
        public class DetalleDevolucion
        {
            public int IdDetalleDevolucion { get; set; }
            public int IdDevolucion { get; set; }
            public int IdEquipo { get; set; }
            public int CantidadDevuelta { get; set; }
            public int CantidadDanada { get; set; }
            public string Observaciones { get; set; } = "";
        }
    }

