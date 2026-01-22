using System;

namespace hogarAnimalia.Negocio
{
    public class Mascota
    {
        public int IdMascota { get; set; }
        public string Nombre { get; set; }
        public string Especie { get; set; }
        public string Raza { get; set; }
        public string Sexo { get; set; }
        public string Procedencia { get; set; }
        public string NombreResponsableEntrega { get; set; }
        public string SectorHallazgo { get; set; }
        public string CallePrincipalHallazgo { get; set; }
        public string CalleSecundariaHallazgo { get; set; }
        public string ReferenciaHallazgo { get; set; }
        public DateTime? FechaIngreso { get; set; }
        public bool? EsCasoSensible { get; set; }
        public int? IdEstado { get; set; }
    }
}
