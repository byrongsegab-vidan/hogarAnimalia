using System;

namespace hogarAnimalia.Negocio
{
    /// <summary>
    /// Entidad de negocio que representa una opción de menú
    /// </summary>
    public class Menu
    {
        public int IdMenu { get; set; }
        public string Nombre { get; set; }
        public string Url { get; set; }
        public string Icono { get; set; }
        public int Orden { get; set; }
        public bool Activo { get; set; }
        public string Descripcion { get; set; }
        public int? IdMenuPadre { get; set; }

        // Propiedades de navegación
        public Menu MenuPadre { get; set; }
    }
}
