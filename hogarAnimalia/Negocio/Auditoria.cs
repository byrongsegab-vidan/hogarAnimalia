using System;

namespace hogarAnimalia.Negocio
{
    public class Auditoria
    {
        public int IdAuditoria { get; set; }
        public int? IdUsuario { get; set; }
        public string Accion { get; set; }
        public string TablaAfectada { get; set; }
        public int? IdRegistroAfectado { get; set; }
        public string DatosAnteriores { get; set; }
        public string DatosNuevos { get; set; }
        public DateTime? Fecha { get; set; }
        public string IpOrigen { get; set; }
    }
}
