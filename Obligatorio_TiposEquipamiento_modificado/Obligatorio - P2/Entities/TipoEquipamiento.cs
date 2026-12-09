

namespace Entities
{
    public class TipoEquipamiento
    {
        public int TipoEquipamientoId { get; set; }
        public string Nombre { get; set; } = "";
        public string Descripcion { get; set; } = "";
        public string Modalidad { get; set; } = "";
        public decimal PrecioDiario { get; set; }
        public bool Activo { get; set; } = true;
    }
}
