using System;
using System.Collections.Generic;
using System.Text;

    namespace Entities
    {
        public class SolicitudAlquiler
        {
            public int IdSolicitud { get; set; }
            public string NombreCliente { get; set; }
            public string NombreEvento { get; set; }

            public DateTime FechaSolicitud { get; set; }
            public DateTime FechaInicio { get; set; }
            public DateTime FechaFin { get; set; }
            public string Descripcion { get; set; }
            public string Estado { get; set; }
        }     
    }
    


