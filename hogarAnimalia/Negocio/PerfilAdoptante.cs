using System;

namespace hogarAnimalia.Negocio
{
    public class PerfilAdoptante
    {
        public int IdUsuario { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string SectorDomicilio { get; set; }
        public string CallePrincipal { get; set; }
        public string CalleSecundaria { get; set; }
        public string NumeroCasa { get; set; }
        public string ReferenciaUbicacion { get; set; }
        public string TelefonoContacto { get; set; }
        public string Ocupacion { get; set; }
        public string LugarTrabajo { get; set; }
        public decimal? IngresosMensuales { get; set; }
        public string ComposicionFamiliar { get; set; }
        public bool TieneOtrasMascotas { get; set; }
    }
}
