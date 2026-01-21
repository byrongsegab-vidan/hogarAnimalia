using System;

namespace hogarAnimalia.Negocio
{
    public class Usuario
    {
        public int idUsuario { get; set; }

        public string nombre { get; set; }
        public string apellido { get; set; }
        public string correo { get; set; }

        public byte[] contrasena { get; set; }

        public bool activo { get; set; }
        public int intentosFallidos { get; set; }
        public DateTime? bloqueadoHasta { get; set; }

        public DateTime fechaRegistro { get; set; }
        public string fotoPerfil { get; set; }
    }
}
