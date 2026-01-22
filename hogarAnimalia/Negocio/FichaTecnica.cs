using System;

namespace hogarAnimalia.Negocio
{
    public class FichaTecnica
    {
        public int IdFicha { get; set; }
        public int IdMascota { get; set; }
        public string EdadAproximada { get; set; }
        public string Color { get; set; }
        public decimal? Peso { get; set; }
        public string EstadoSaludGeneral { get; set; }
        public string ConstantesFisiologicas { get; set; }
        public bool? Esterilizado { get; set; }
    }
}
