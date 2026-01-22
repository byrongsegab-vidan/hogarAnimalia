using System;

namespace hogarAnimalia.Negocio
{
    public class AdopcionFinal
    {
        public int IdAdopcion { get; set; }
        public int IdSolicitud { get; set; }
        public string ResultadoFinal { get; set; }
        public string MotivoDecision { get; set; }
        public bool? NotificadoPorCorreo { get; set; }
        public DateTime? FechaDecision { get; set; }
        public DateTime? FechaEntrega { get; set; }
        public string UrlActaEntrega { get; set; }
    }
}
