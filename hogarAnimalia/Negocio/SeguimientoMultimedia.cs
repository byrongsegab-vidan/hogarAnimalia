using System;

namespace hogarAnimalia.Negocio
{
    public class SeguimientoMultimedia
    {
        public int IdMediaSeguimiento { get; set; }
        public int IdSeguimiento { get; set; }
        public string UrlArchivo { get; set; }
        public string TipoArchivo { get; set; }
        public string CargadoPor { get; set; }
        public DateTime? FechaSubida { get; set; }
    }
}
