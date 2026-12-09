using System;
using System.Collections.Generic;
using System.Text;

namespace Entities
{
    public class DetalleSolicitud
    {
        public int IdDetalle { get; set; }
        public int IdSolicitud { get; set; }
        public int IdEquipo { get; set; }
        public int Cantidad { get; set; }
    }
}
