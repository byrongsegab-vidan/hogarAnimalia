using System;

namespace hogarAnimalia.Negocio
{
    public class AgendaSanitaria
    {
        public int IdAgenda { get; set; }
        public int IdMascota { get; set; }
        public string TipoProcedimiento { get; set; }
        public DateTime? FechaProgramada { get; set; }
        public string Estado { get; set; }
        public bool? AutorizacionRequerida { get; set; }
    }
}
