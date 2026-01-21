using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Linq;
using hogarAnimalia.Negocio;
using UsuarioLINQ = hogarAnimalia.Datos.Usuario;

namespace hogarAnimalia.Datos
{
    /// <summary>
    /// Capa de Datos - Acceso a datos de Usuario usando LINQ to SQL
    /// MODELO CASCADA: Esta capa se comunica directamente con la base de datos
    /// </summary>
    public class UsuarioDAO
    {
        /// <summary>
        /// Busca un usuario por su correo electrónico
        /// </summary>
        /// <param name="email">Correo electrónico a buscar</param>
        /// <returns>Objeto Usuario si existe, null si no existe</returns>
        public Negocio.Usuario BuscarPorEmail(string email)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var usuarioBD = (from u in dc.Usuarios
                                where u.Correo == email
                                select u).FirstOrDefault();

                if (usuarioBD != null)
                {
                    return MapearUsuario(usuarioBD);
                }
            }
            return null;
        }

        /// <summary>
        /// Valida las credenciales del usuario usando correo electrónico y contraseña cifrada
        /// </summary>
        /// <param name="correo">Correo electrónico del usuario</param>
        /// <param name="passwordCifrada">Contraseña cifrada en bytes</param>
        /// <returns>Objeto Usuario si las credenciales son correctas, null si no</returns>
        public Negocio.Usuario LoginPorCorreo(string correo, byte[] passwordCifrada)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                // Obtener el usuario por correo (sin filtrar por contraseña todavía)
                var usuarioBD = (from u in dc.Usuarios
                                where u.Correo == correo
                                select u).FirstOrDefault();

                if (usuarioBD == null)
                {
                    return null;
                }

                // Comparar contraseñas manualmente en memoria
                // Obtener los bytes de la contraseña almacenada
                byte[] contrasenaBD = usuarioBD.Contrasena?.ToArray() ?? new byte[0];
                byte[] contrasenaIngresada = passwordCifrada ?? new byte[0];

                // Comparar los arrays de bytes
                if (contrasenaBD.Length != contrasenaIngresada.Length)
                {
                    return null;
                }

                bool passwordsMatch = true;
                for (int i = 0; i < contrasenaBD.Length; i++)
                {
                    if (contrasenaBD[i] != contrasenaIngresada[i])
                    {
                        passwordsMatch = false;
                        break;
                    }
                }

                if (passwordsMatch)
                {
                    return MapearUsuario(usuarioBD);
                }
            }
            return null;
        }

        /// <summary>
        /// Incrementa los intentos fallidos de login y bloquea la cuenta si es necesario
        /// </summary>
        /// <param name="user">Usuario al que se le incrementarán los intentos</param>
        public void IncrementarIntentos(Negocio.Usuario user)
        {
            try
            {
                using (var dc = Conexion.ObtenerDataContext())
                {
                    // Obtener el usuario directamente desde la BD
                    var usuarioBD = (from u in dc.Usuarios
                                    where u.IdUsuario == user.idUsuario
                                    select u).FirstOrDefault();

                    if (usuarioBD != null)
                    {
                        // Calcular nuevos intentos
                        int intentosActuales = usuarioBD.IntentosFallidos ?? 0;
                        int nuevosIntentos = intentosActuales + 1;
                        
                        usuarioBD.IntentosFallidos = nuevosIntentos;
                        
                        // Si llega a 3 intentos, bloquear por 15 minutos
                        if (nuevosIntentos >= 3)
                        {
                            usuarioBD.BloqueadoHasta = DateTime.Now.AddMinutes(15);
                            System.Diagnostics.Debug.WriteLine($"⚠️ Usuario {user.correo} bloqueado hasta: {usuarioBD.BloqueadoHasta}");
                        }

                        // Forzar detección de cambios y guardar
                        dc.SubmitChanges();
                        
                        // Verificar que se guardó
                        System.Diagnostics.Debug.WriteLine($"✅ Intentos incrementados para usuario {user.correo} (ID: {user.idUsuario}). Nuevos intentos: {nuevosIntentos}");
                        System.Diagnostics.Debug.WriteLine($"   Bloqueado hasta: {(usuarioBD.BloqueadoHasta?.ToString() ?? "NULL")}");
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"❌ ERROR: No se encontró usuario con ID {user.idUsuario} para incrementar intentos");
                    }
                }
            }
            catch (Exception ex)
            {
                // Log completo del error
                System.Diagnostics.Debug.WriteLine($"❌ ERROR al incrementar intentos para usuario {user.idUsuario}:");
                System.Diagnostics.Debug.WriteLine($"   Mensaje: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"   StackTrace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"   InnerException: {ex.InnerException.Message}");
                }
                throw; // Lanzar para que se maneje en la capa superior
            }
        }

        /// <summary>
        /// Resetea los intentos fallidos y desbloquea la cuenta
        /// </summary>
        /// <param name="user">Usuario al que se le resetearán los intentos</param>
        public void ResetIntentos(Negocio.Usuario user)
        {
            try
            {
                using (var dc = Conexion.ObtenerDataContext())
                {
                    var usuarioBD = (from u in dc.Usuarios
                                    where u.IdUsuario == user.idUsuario
                                    select u).FirstOrDefault();

                    if (usuarioBD != null)
                    {
                        usuarioBD.IntentosFallidos = 0;
                        usuarioBD.BloqueadoHasta = null;
                        dc.SubmitChanges();
                        
                        System.Diagnostics.Debug.WriteLine($"Intentos reseteados para usuario {user.idUsuario}");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al resetear intentos: {ex.Message}\n{ex.StackTrace}");
                throw;
            }
        }

        /// <summary>
        /// Guarda un token de recuperación de contraseña
        /// </summary>
        /// <param name="idUsuario">ID del usuario</param>
        /// <param name="token">Token generado</param>
        /// <param name="expiracion">Fecha de expiración del token</param>
        public void GuardarTokenRecuperacion(int idUsuario, string token, DateTime expiracion)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var usuarioBD = (from u in dc.Usuarios
                                where u.IdUsuario == idUsuario
                                select u).FirstOrDefault();

                if (usuarioBD != null)
                {
                    usuarioBD.TokenRecuperacion = token;
                    usuarioBD.ExpiracionToken = expiracion;
                    dc.SubmitChanges();
                }
            }
        }

        /// <summary>
        /// Valida un token de recuperación de contraseña
        /// </summary>
        /// <param name="token">Token a validar</param>
        /// <returns>Usuario si el token es válido, null si no</returns>
        public Negocio.Usuario ValidarTokenRecuperacion(string token)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var usuarioBD = (from u in dc.Usuarios
                                where u.TokenRecuperacion == token
                                   && u.ExpiracionToken > DateTime.Now
                                select u).FirstOrDefault();

                if (usuarioBD != null)
                {
                    return MapearUsuario(usuarioBD);
                }
            }
            return null;
        }

        /// <summary>
        /// Actualiza la contraseña de un usuario
        /// </summary>
        /// <param name="idUsuario">ID del usuario</param>
        /// <param name="nuevaContrasena">Nueva contraseña cifrada</param>
        public void ActualizarContrasena(int idUsuario, byte[] nuevaContrasena)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var usuarioBD = (from u in dc.Usuarios
                                where u.IdUsuario == idUsuario
                                select u).FirstOrDefault();

                if (usuarioBD != null)
                {
                    usuarioBD.Contrasena = new Binary(nuevaContrasena);
                    usuarioBD.IntentosFallidos = 0;
                    usuarioBD.BloqueadoHasta = null;
                    // Limpiar token después de usar
                    usuarioBD.TokenRecuperacion = null;
                    usuarioBD.ExpiracionToken = null;
                    dc.SubmitChanges();
                }
            }
        }

        /// <summary>
        /// Busca un usuario por su ID
        /// </summary>
        /// <param name="idUsuario">ID del usuario a buscar</param>
        /// <returns>Objeto Usuario si existe, null si no existe</returns>
        public Negocio.Usuario BuscarPorId(int idUsuario)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var usuarioBD = (from u in dc.Usuarios
                                where u.IdUsuario == idUsuario
                                select u).FirstOrDefault();

                if (usuarioBD != null)
                {
                    return MapearUsuario(usuarioBD);
                }
            }
            return null;
        }

        /// <summary>
        /// Actualiza la foto de perfil de un usuario
        /// </summary>
        /// <param name="idUsuario">ID del usuario</param>
        /// <param name="rutaFoto">Ruta de la foto de perfil</param>
        public void ActualizarFotoPerfil(int idUsuario, string rutaFoto)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var usuarioBD = (from u in dc.Usuarios
                                where u.IdUsuario == idUsuario
                                select u).FirstOrDefault();

                if (usuarioBD != null)
                {
                    usuarioBD.FotoPerfil = rutaFoto;
                    dc.SubmitChanges();
                    
                    System.Diagnostics.Debug.WriteLine($"✅ Foto de perfil actualizada para usuario {idUsuario}: {rutaFoto}");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"❌ ERROR: No se encontró usuario con ID {idUsuario}");
                }
            }
        }

        /// <summary>
        /// Obtiene la ruta de la foto de perfil de un usuario
        /// </summary>
        /// <param name="idUsuario">ID del usuario</param>
        /// <returns>Ruta de la foto de perfil o string vacío si no tiene</returns>
        public string ObtenerFotoPerfil(int idUsuario)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var usuarioBD = (from u in dc.Usuarios
                                where u.IdUsuario == idUsuario
                                select u).FirstOrDefault();

                return usuarioBD?.FotoPerfil ?? string.Empty;
            }
        }

        /// <summary>
        /// Busca un rol por su nombre
        /// </summary>
        /// <param name="nombreRol">Nombre del rol a buscar</param>
        /// <returns>ID del rol si existe, null si no existe</returns>
        public int? BuscarRolPorNombre(string nombreRol)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var rol = (from r in dc.Rols
                          where r.Nombre == nombreRol
                          select r).FirstOrDefault();

                return rol?.IdRol;
            }
        }

        /// <summary>
        /// Crea un nuevo usuario en la base de datos
        /// </summary>
        /// <param name="usuario">Objeto Usuario con los datos a insertar</param>
        /// <returns>ID del usuario creado</returns>
        public int CrearUsuario(Negocio.Usuario usuario)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var usuarioBD = new UsuarioLINQ
                {
                    Nombre = usuario.nombre,
                    Apellido = usuario.apellido,
                    Correo = usuario.correo,
                    Contrasena = new System.Data.Linq.Binary(usuario.contrasena),
                    Activo = usuario.activo,
                    IntentosFallidos = usuario.intentosFallidos,
                    BloqueadoHasta = usuario.bloqueadoHasta,
                    FechaRegistro = usuario.fechaRegistro,
                    FotoPerfil = usuario.fotoPerfil
                };

                dc.Usuarios.InsertOnSubmit(usuarioBD);
                dc.SubmitChanges();

                return usuarioBD.IdUsuario;
            }
        }

        /// <summary>
        /// Asigna un rol a un usuario (relación N:M)
        /// </summary>
        /// <param name="idUsuario">ID del usuario</param>
        /// <param name="idRol">ID del rol</param>
        public void AsignarRol(int idUsuario, int idRol)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                // Verificar si ya existe la relación
                var existe = (from ur in dc.UsuarioRols
                             where ur.IdUsuario == idUsuario && ur.IdRol == idRol
                             select ur).FirstOrDefault();

                if (existe == null)
                {
                    var usuarioRol = new UsuarioRol
                    {
                        IdUsuario = idUsuario,
                        IdRol = idRol
                    };

                    dc.UsuarioRols.InsertOnSubmit(usuarioRol);
                    dc.SubmitChanges();
                }
            }
        }

        /// <summary>
        /// Crea un perfil de adoptante en la base de datos
        /// </summary>
        public void CrearPerfilAdoptante(int idUsuario, DateTime fechaNacimiento, string sectorDomicilio, 
            string callePrincipal, string calleSecundaria, string numeroCasa, string referenciaUbicacion,
            string telefonoContacto, string ocupacion, string lugarTrabajo, decimal? ingresosMensuales,
            string composicionFamiliar, bool tieneOtrasMascotas)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var perfilBD = new Datos.PerfilAdoptante
                {
                    IdUsuario = idUsuario,
                    FechaNacimiento = fechaNacimiento,
                    SectorDomicilio = sectorDomicilio,
                    CallePrincipal = callePrincipal,
                    CalleSecundaria = calleSecundaria,
                    NumeroCasa = numeroCasa,
                    ReferenciaUbicacion = referenciaUbicacion,
                    TelefonoContacto = telefonoContacto,
                    Ocupacion = ocupacion,
                    LugarTrabajo = lugarTrabajo,
                    IngresosMensuales = ingresosMensuales,
                    ComposicionFamiliar = composicionFamiliar,
                    TieneOtrasMascotas = tieneOtrasMascotas
                };
                dc.PerfilAdoptantes.InsertOnSubmit(perfilBD);
                dc.SubmitChanges();
                System.Diagnostics.Debug.WriteLine($"✅ Perfil de adoptante creado para usuario {idUsuario}");
            }
        }

        /// <summary>
        /// Obtiene los nombres de los roles de un usuario
        /// </summary>
        /// <param name="idUsuario">ID del usuario</param>
        /// <returns>Lista de nombres de roles</returns>
        public System.Collections.Generic.List<string> ObtenerRolesUsuario(int idUsuario)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var roles = (from ur in dc.UsuarioRols
                           join r in dc.Rols on ur.IdRol equals r.IdRol
                           where ur.IdUsuario == idUsuario
                           select r.Nombre).ToList();
                return roles;
            }
        }

        /// <summary>
        /// Obtiene los roles (ID y Nombre) de un usuario
        /// </summary>
        public List<Negocio.Rol> ObtenerRolesUsuarioDetalle(int idUsuario)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var roles = (from ur in dc.UsuarioRols
                           join r in dc.Rols on ur.IdRol equals r.IdRol
                           where ur.IdUsuario == idUsuario
                           select new Negocio.Rol
                           {
                               IdRol = r.IdRol,
                               Nombre = r.Nombre
                           }).ToList();

                return roles;
            }
        }

        /// <summary>
        /// Quita un rol de un usuario (relación N:M)
        /// </summary>
        public void QuitarRol(int idUsuario, int idRol)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var usuarioRol = (from ur in dc.UsuarioRols
                                 where ur.IdUsuario == idUsuario && ur.IdRol == idRol
                                 select ur).FirstOrDefault();

                if (usuarioRol != null)
                {
                    dc.UsuarioRols.DeleteOnSubmit(usuarioRol);
                    dc.SubmitChanges();
                }
            }
        }

        /// <summary>
        /// Obtiene el perfil de adoptante de un usuario
        /// </summary>
        /// <param name="idUsuario">ID del usuario</param>
        /// <returns>Perfil de adoptante o null si no existe</returns>
        public Negocio.PerfilAdoptante ObtenerPerfilAdoptante(int idUsuario)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var perfilBD = (from p in dc.PerfilAdoptantes
                              where p.IdUsuario == idUsuario
                              select p).FirstOrDefault();

                if (perfilBD != null)
                {
                    return new Negocio.PerfilAdoptante
                    {
                        IdUsuario = perfilBD.IdUsuario,
                        FechaNacimiento = perfilBD.FechaNacimiento,
                        SectorDomicilio = perfilBD.SectorDomicilio,
                        CallePrincipal = perfilBD.CallePrincipal,
                        CalleSecundaria = perfilBD.CalleSecundaria,
                        NumeroCasa = perfilBD.NumeroCasa,
                        ReferenciaUbicacion = perfilBD.ReferenciaUbicacion,
                        TelefonoContacto = perfilBD.TelefonoContacto,
                        Ocupacion = perfilBD.Ocupacion,
                        LugarTrabajo = perfilBD.LugarTrabajo,
                        IngresosMensuales = perfilBD.IngresosMensuales,
                        ComposicionFamiliar = perfilBD.ComposicionFamiliar,
                        TieneOtrasMascotas = perfilBD.TieneOtrasMascotas ?? false
                    };
                }
            }
            return null;
        }

        /// <summary>
        /// Lista todos los usuarios
        /// </summary>
        /// <returns>Lista de usuarios</returns>
        public List<Negocio.Usuario> ListarTodos()
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var usuariosBD = (from u in dc.Usuarios
                                orderby u.FechaRegistro descending, u.Nombre ascending
                                select u).ToList();

                return usuariosBD.Select(MapearUsuario).ToList();
            }
        }

        /// <summary>
        /// Actualiza los datos de un usuario
        /// </summary>
        /// <param name="usuario">Objeto Usuario con los datos actualizados</param>
        public void ActualizarUsuario(Negocio.Usuario usuario)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var usuarioBD = (from u in dc.Usuarios
                                where u.IdUsuario == usuario.idUsuario
                                select u).FirstOrDefault();

                if (usuarioBD != null)
                {
                    usuarioBD.Nombre = usuario.nombre;
                    usuarioBD.Apellido = usuario.apellido;
                    usuarioBD.Correo = usuario.correo;
                    usuarioBD.Activo = usuario.activo;
                    
                    // Solo actualizar contraseña si se proporciona una nueva
                    if (usuario.contrasena != null && usuario.contrasena.Length > 0)
                    {
                        usuarioBD.Contrasena = new Binary(usuario.contrasena);
                    }
                    
                    usuarioBD.FotoPerfil = usuario.fotoPerfil;
                    dc.SubmitChanges();
                }
            }
        }

        /// <summary>
        /// Elimina un usuario (soft delete - desactiva)
        /// </summary>
        /// <param name="idUsuario">ID del usuario</param>
        public void EliminarUsuario(int idUsuario)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var usuarioBD = (from u in dc.Usuarios
                                where u.IdUsuario == idUsuario
                                select u).FirstOrDefault();

                if (usuarioBD != null)
                {
                    usuarioBD.Activo = false;
                    dc.SubmitChanges();
                }
            }
        }

        /// <summary>
        /// Mapea un objeto Usuario de la BD (LINQ) a un objeto Usuario de Negocio
        /// </summary>
        /// <param name="usuarioBD">Usuario de la base de datos (LINQ)</param>
        /// <returns>Objeto Usuario de la capa de negocio</returns>
        private Negocio.Usuario MapearUsuario(UsuarioLINQ usuarioBD)
        {
            return new Negocio.Usuario
            {
                idUsuario = usuarioBD.IdUsuario,
                nombre = usuarioBD.Nombre ?? string.Empty,
                apellido = usuarioBD.Apellido ?? string.Empty,
                correo = usuarioBD.Correo ?? string.Empty,
                contrasena = usuarioBD.Contrasena?.ToArray() ?? new byte[0],
                activo = usuarioBD.Activo ?? false,
                intentosFallidos = usuarioBD.IntentosFallidos ?? 0,
                bloqueadoHasta = usuarioBD.BloqueadoHasta,
                fechaRegistro = usuarioBD.FechaRegistro ?? DateTime.Now,
                fotoPerfil = usuarioBD.FotoPerfil ?? string.Empty
            };
        }
    }
}
