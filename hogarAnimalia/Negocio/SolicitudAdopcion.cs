using System;

namespace hogarAnimalia.Negocio
{
    public class SolicitudAdopcion
    {
        public int IdSolicitud { get; set; }
        public int IdMascota { get; set; }
        public int IdUsuario { get; set; }
        public string EstadoSolicitud { get; set; }
        public DateTime? FechaSolicitud { get; set; }
    }
}
