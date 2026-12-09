using System;
using System.Collections.Generic;
using System.Text;

    namespace Entities
    {
        public class Devolucion
        {
            public int IdDevolucion { get; set; }
            public int IdContratacion { get; set; }
            public DateTime FechaDevolucion { get; set; }
            public string Observaciones { get; set; } = "";
        }
    }
