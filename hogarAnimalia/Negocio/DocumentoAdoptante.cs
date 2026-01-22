using System;

namespace hogarAnimalia.Negocio
{
    public class DocumentoAdoptante
    {
        public int IdDocumento { get; set; }
        public int IdUsuario { get; set; }
        public string TipoDocumento { get; set; }
        public string UrlDocumento { get; set; }
        public string EstadoValidacion { get; set; }
        public string ObservacionRechazo { get; set; }
        public DateTime? FechaSubida { get; set; }
    }
}
