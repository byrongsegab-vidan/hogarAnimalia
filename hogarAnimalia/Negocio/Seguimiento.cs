using System;

namespace hogarAnimalia.Negocio
{
    public class Seguimiento
    {
        public int IdSeguimiento { get; set; }
        public int IdAdopcion { get; set; }
        public DateTime? FechaProgramada { get; set; }
        public DateTime? FechaRealizada { get; set; }
        public string TipoSeguimiento { get; set; }
        public string ObservacionTutor { get; set; }
        public string ObservacionInspector { get; set; }
        public string EstadoCondicion { get; set; }
    }
}
