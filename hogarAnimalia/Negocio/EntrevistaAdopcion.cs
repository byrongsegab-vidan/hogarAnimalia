using System;

namespace hogarAnimalia.Negocio
{
    public class EntrevistaAdopcion
    {
        public int IdEntrevista { get; set; }
        public int IdSolicitud { get; set; }
        public string ObservacionesEtologo { get; set; }
        public string ResultadoEntrevista { get; set; }
        public DateTime? Fecha { get; set; }
    }
}
