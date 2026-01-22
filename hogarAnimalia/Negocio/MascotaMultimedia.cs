using System;

namespace hogarAnimalia.Negocio
{
    public class MascotaMultimedia
    {
        public int IdMedia { get; set; }
        public int IdMascota { get; set; }
        public string UrlArchivo { get; set; }
        public string TipoArchivo { get; set; }
        public string Formato { get; set; }
        public bool? EsPrincipal { get; set; }
        public DateTime? FechaSubida { get; set; }
    }
}
