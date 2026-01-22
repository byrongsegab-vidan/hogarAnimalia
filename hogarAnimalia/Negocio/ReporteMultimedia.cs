using System;

namespace hogarAnimalia.Negocio
{
    public class ReporteMultimedia
    {
        public int IdMediaReporte { get; set; }
        public int IdReporte { get; set; }
        public string UrlArchivo { get; set; }
        public string TipoArchivo { get; set; }
        public DateTime? FechaSubida { get; set; }
    }
}
