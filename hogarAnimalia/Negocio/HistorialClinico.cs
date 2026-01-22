using System;

namespace hogarAnimalia.Negocio
{
    public class HistorialClinico
    {
        public int IdHistorial { get; set; }
        public int IdMascota { get; set; }
        public string TipoEvento { get; set; }
        public string Descripcion { get; set; }
        public string Veterinario { get; set; }
        public DateTime? FechaRealizada { get; set; }
    }
}
