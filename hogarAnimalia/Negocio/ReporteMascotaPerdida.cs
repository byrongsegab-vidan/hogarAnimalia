using System;

namespace hogarAnimalia.Negocio
{
    public class ReporteMascotaPerdida
    {
        public int IdReporte { get; set; }
        public int? IdUsuario { get; set; }
        public int? IdMascota { get; set; }
        public string NombreContacto { get; set; }
        public string TelefonoContacto { get; set; }
        public string CorreoContacto { get; set; }
        public string NombreMascota { get; set; }
        public string DescripcionHechos { get; set; }
        public DateTime? FechaPerdida { get; set; }
        public string SectorPerdida { get; set; }
        public string CallePrincipalPerdida { get; set; }
        public string CalleSecundariaPerdida { get; set; }
        public string ReferenciaPerdida { get; set; }
        public string EstadoReporte { get; set; }
        public DateTime? FechaReporte { get; set; }
    }
}
