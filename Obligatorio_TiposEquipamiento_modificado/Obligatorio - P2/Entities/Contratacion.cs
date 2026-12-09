using System;
using System.Collections.Generic;
using System.Text;

namespace Entities
{
    public class Contratacion
    {
        public int IdContratacion { get; set; }
        public int IdSolicitud { get; set; }
        public DateTime FechaContratacion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string NombreCliente { get; set; }
        public string NombreEvento { get; set; }
    }
}
