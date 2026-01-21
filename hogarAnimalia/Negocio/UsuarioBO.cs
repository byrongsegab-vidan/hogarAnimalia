using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using hogarAnimalia.Datos;

namespace hogarAnimalia.Negocio
{
    /// <summary>
    /// Capa de Negocio - Lógica de negocio para Usuario
    /// MODELO CASCADA: Esta capa se comunica con la capa de Datos (DAO)
    /// </summary>
    public class UsuarioBO
    {
        private UsuarioDAO dao = new UsuarioDAO();

        /// <summary>
        /// Valida las credenciales del usuario siguiendo el flujo de negocio
        /// </summary>
        /// <param name="correo">Correo electrónico del usuario</param>
        /// <param name="password">Contraseña en texto plano</param>
        /// <returns>Objeto Usuario si las credenciales son válidas</returns>
        /// <exception cref="Exception">Lanza excepciones con mensajes específicos según el error</exception>
        public Usuario ValidarLogin(string correo, string password)
        {
            // Validación de entrada
            if (string.IsNullOrWhiteSpace(correo))
            {
                throw new ArgumentException("El correo electrónico no puede estar vacío.");
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("La contraseña no puede estar vacía.");
            }

            // Validar formato de correo básico
            if (!correo.Contains("@") || !correo.Contains("."))
            {
                throw new ArgumentException("Ingrese un correo electrónico válido.");
            }

            // 1. Validar que el usuario exista en la base de datos por correo
            Usuario user = dao.BuscarPorEmail(correo);

            if (user == null)
            {
                throw new Exception("CORREO_NO_EXISTE");
            }

            // 2. Validar si el usuario está activo (NULL se considera activo)
            if (user.activo == false)
            {
                throw new Exception("USUARIO_INACTIVO");
            }

            // 3. Validar si la cuenta está bloqueada
            if (user.bloqueadoHasta != null && user.bloqueadoHasta > DateTime.Now)
            {
                throw new Exception("CUENTA_BLOQUEADA");
            }

            // 4. Cifrar la contraseña ingresada usando la capa de seguridad
            byte[] passwordCifrada = SeguridadBO.CifrarAES(password);

            // 5. Validar credenciales (correo y contraseña cifrada)
            Usuario loginUser = dao.LoginPorCorreo(correo, passwordCifrada);

            if (loginUser == null)
            {
                // 6. Incrementar intentos fallidos y bloquear si es necesario
                dao.IncrementarIntentos(user);

                // Recargar el usuario desde la BD para obtener los intentos actualizados
                Usuario userActualizado = dao.BuscarPorEmail(correo);
                
                if (userActualizado != null)
                {
                    // Si ya alcanzó 3 intentos, considerar la cuenta bloqueada
                    if (userActualizado.intentosFallidos >= 3)
                    {
                        throw new Exception("CUENTA_BLOQUEADA");
                    }
                }

                throw new Exception("CREDENCIALES_INVALIDAS");
            }

            // 7. Login correcto → resetear intentos fallidos
            dao.ResetIntentos(loginUser);
            loginUser.intentosFallidos = 0;
            loginUser.bloqueadoHasta = null;

            return loginUser;
        }

        /// <summary>
        /// Sube una foto de perfil para un usuario
        /// </summary>
        /// <param name="idUsuario">ID del usuario</param>
        /// <param name="file">Archivo de imagen subido</param>
        /// <returns>Ruta virtual de la imagen guardada</returns>
        /// <exception cref="ArgumentException">Lanza excepciones con mensajes específicos según el error</exception>
        public string SubirFotoPerfil(int idUsuario, HttpPostedFile file)
        {
            // Validaciones
            if (file == null || file.ContentLength == 0)
            {
                throw new ArgumentException("No se ha seleccionado ningún archivo.");
            }

            // Validar tipo de archivo
            string[] tiposPermitidos = { ".jpg", ".jpeg", ".png", ".gif" };
            string extension = Path.GetExtension(file.FileName).ToLower();
            
            if (string.IsNullOrEmpty(extension) || !tiposPermitidos.Contains(extension))
            {
                throw new ArgumentException("Tipo de archivo no permitido. Solo se permiten: JPG, JPEG, PNG, GIF");
            }

            // Validar tamaño (máximo 5MB)
            const int maxSizeBytes = 5 * 1024 * 1024; // 5MB
            if (file.ContentLength > maxSizeBytes)
            {
                throw new ArgumentException("El archivo es demasiado grande. Tamaño máximo: 5MB");
            }

            // Validar que el usuario exista
            Usuario user = dao.BuscarPorId(idUsuario);
            if (user == null)
            {
                throw new ArgumentException("El usuario no existe.");
            }

            // Generar nombre único
            string nombreArchivo = $"{idUsuario}_{DateTime.Now.Ticks}{extension}";
            string rutaVirtual = $"~/Imagenes/Perfiles/{nombreArchivo}";
            string rutaFisica = HttpContext.Current.Server.MapPath(rutaVirtual);

            // Crear directorio si no existe
            string directorio = Path.GetDirectoryName(rutaFisica);
            if (!Directory.Exists(directorio))
            {
                Directory.CreateDirectory(directorio);
            }

            // Eliminar foto anterior si existe
            if (!string.IsNullOrEmpty(user.fotoPerfil))
            {
                try
                {
                    string rutaFotoAnterior = HttpContext.Current.Server.MapPath(user.fotoPerfil);
                    if (File.Exists(rutaFotoAnterior))
                    {
                        File.Delete(rutaFotoAnterior);
                    }
                }
                catch
                {
                    // Si no se puede eliminar, continuar de todas formas
                }
            }

            // Guardar archivo
            file.SaveAs(rutaFisica);

            // Guardar ruta en BD
            dao.ActualizarFotoPerfil(idUsuario, rutaVirtual);

            return rutaVirtual;
        }

        /// <summary>
        /// Registra un nuevo usuario como Adoptante con su perfil completo
        /// </summary>
        /// <param name="nombre">Nombre del usuario</param>
        /// <param name="apellido">Apellido del usuario</param>
        /// <param name="correo">Correo electrónico</param>
        /// <param name="password">Contraseña en texto plano</param>
        /// <param name="fotoPerfil">Ruta de la foto de perfil (opcional)</param>
        /// <param name="fechaNacimiento">Fecha de nacimiento</param>
        /// <param name="sectorDomicilio">Sector de domicilio</param>
        /// <param name="callePrincipal">Calle principal</param>
        /// <param name="calleSecundaria">Calle secundaria</param>
        /// <param name="numeroCasa">Número de casa</param>
        /// <param name="referenciaUbicacion">Referencia de ubicación</param>
        /// <param name="telefonoContacto">Teléfono de contacto</param>
        /// <param name="ocupacion">Ocupación</param>
        /// <param name="lugarTrabajo">Lugar de trabajo</param>
        /// <param name="ingresosMensuales">Ingresos mensuales</param>
        /// <param name="composicionFamiliar">Composición familiar</param>
        /// <param name="tieneOtrasMascotas">¿Tiene otras mascotas?</param>
        /// <returns>ID del usuario creado</returns>
        /// <exception cref="ArgumentException">Lanza excepciones con mensajes específicos según el error</exception>
        public int RegistrarAdoptante(string nombre, string apellido, string correo, string password,
            string fotoPerfil, DateTime fechaNacimiento, string sectorDomicilio, string callePrincipal,
            string calleSecundaria, string numeroCasa, string referenciaUbicacion, string telefonoContacto,
            string ocupacion, string lugarTrabajo, decimal? ingresosMensuales, string composicionFamiliar,
            bool tieneOtrasMascotas)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException("El nombre es requerido.");
            }

            if (string.IsNullOrWhiteSpace(apellido))
            {
                throw new ArgumentException("El apellido es requerido.");
            }

            if (string.IsNullOrWhiteSpace(correo))
            {
                throw new ArgumentException("El correo electrónico es requerido.");
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("La contraseña es requerida.");
            }

            // Validar formato de correo básico
            if (!correo.Contains("@") || !correo.Contains("."))
            {
                throw new ArgumentException("Ingrese un correo electrónico válido.");
            }

            // Verificar que el correo no exista
            if (dao.BuscarPorEmail(correo) != null)
            {
                throw new ArgumentException("El correo electrónico ya está registrado.");
            }

            // Validar fecha de nacimiento
            if (fechaNacimiento >= DateTime.Now)
            {
                throw new ArgumentException("La fecha de nacimiento no puede ser mayor a la fecha actual.");
            }

            // Cifrar contraseña
            byte[] passwordCifrada = SeguridadBO.CifrarAES(password);

            // Crear objeto Usuario
            Usuario nuevoUsuario = new Usuario
            {
                nombre = nombre.Trim(),
                apellido = apellido.Trim(),
                correo = correo.Trim().ToLower(),
                contrasena = passwordCifrada,
                activo = true,
                intentosFallidos = 0,
                bloqueadoHasta = null,
                fechaRegistro = DateTime.Now,
                fotoPerfil = string.IsNullOrWhiteSpace(fotoPerfil) ? null : fotoPerfil.Trim()
            };

            // Crear usuario en la BD
            int idUsuario = dao.CrearUsuario(nuevoUsuario);

            // Buscar el rol "Adoptante"
            int? idRolAdoptante = dao.BuscarRolPorNombre("Adoptante");

            if (idRolAdoptante == null)
            {
                throw new Exception("No se encontró el rol 'Adoptante' en la base de datos.");
            }

            // Asignar rol Adoptante
            dao.AsignarRol(idUsuario, idRolAdoptante.Value);

            // Crear perfil de adoptante
            dao.CrearPerfilAdoptante(
                idUsuario,
                fechaNacimiento,
                string.IsNullOrWhiteSpace(sectorDomicilio) ? null : sectorDomicilio.Trim(),
                string.IsNullOrWhiteSpace(callePrincipal) ? null : callePrincipal.Trim(),
                string.IsNullOrWhiteSpace(calleSecundaria) ? null : calleSecundaria.Trim(),
                string.IsNullOrWhiteSpace(numeroCasa) ? null : numeroCasa.Trim(),
                string.IsNullOrWhiteSpace(referenciaUbicacion) ? null : referenciaUbicacion.Trim(),
                string.IsNullOrWhiteSpace(telefonoContacto) ? null : telefonoContacto.Trim(),
                string.IsNullOrWhiteSpace(ocupacion) ? null : ocupacion.Trim(),
                string.IsNullOrWhiteSpace(lugarTrabajo) ? null : lugarTrabajo.Trim(),
                ingresosMensuales,
                string.IsNullOrWhiteSpace(composicionFamiliar) ? null : composicionFamiliar.Trim(),
                tieneOtrasMascotas
            );

            return idUsuario;
        }

        /// <summary>
        /// Lista todos los usuarios
        /// </summary>
        /// <returns>Lista de usuarios</returns>
        public List<Usuario> ListarTodos()
        {
            return dao.ListarTodos();
        }

        /// <summary>
        /// Asigna un rol a un usuario
        /// </summary>
        public void AsignarRolUsuario(int idUsuario, int idRol)
        {
            if (idUsuario <= 0)
            {
                throw new ArgumentException("El ID del usuario es inválido.");
            }

            if (idRol <= 0)
            {
                throw new ArgumentException("El ID del rol es inválido.");
            }

            dao.AsignarRol(idUsuario, idRol);
        }

        /// <summary>
        /// Quita un rol de un usuario
        /// </summary>
        public void QuitarRolUsuario(int idUsuario, int idRol)
        {
            if (idUsuario <= 0)
            {
                throw new ArgumentException("El ID del usuario es inválido.");
            }

            if (idRol <= 0)
            {
                throw new ArgumentException("El ID del rol es inválido.");
            }

            dao.QuitarRol(idUsuario, idRol);
        }

        /// <summary>
        /// Obtiene los roles (ID y Nombre) de un usuario
        /// </summary>
        public List<Rol> ObtenerRolesUsuarioDetalle(int idUsuario)
        {
            if (idUsuario <= 0)
            {
                throw new ArgumentException("El ID del usuario es inválido.");
            }

            return dao.ObtenerRolesUsuarioDetalle(idUsuario);
        }

        /// <summary>
        /// Busca un usuario por su ID
        /// </summary>
        /// <param name="idUsuario">ID del usuario</param>
        /// <returns>Usuario o null si no existe</returns>
        public Usuario BuscarPorId(int idUsuario)
        {
            if (idUsuario <= 0)
            {
                throw new ArgumentException("El ID del usuario es inválido.");
            }

            return dao.BuscarPorId(idUsuario);
        }

        /// <summary>
        /// Crea un nuevo usuario (sin perfil de adoptante)
        /// </summary>
        /// <param name="nombre">Nombre del usuario</param>
        /// <param name="apellido">Apellido del usuario</param>
        /// <param name="correo">Correo electrónico</param>
        /// <param name="password">Contraseña en texto plano</param>
        /// <param name="activo">Si el usuario está activo</param>
        /// <returns>ID del usuario creado</returns>
        public int CrearUsuario(string nombre, string apellido, string correo, string password, bool activo = true)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException("El nombre es requerido.");
            }

            if (string.IsNullOrWhiteSpace(apellido))
            {
                throw new ArgumentException("El apellido es requerido.");
            }

            if (string.IsNullOrWhiteSpace(correo))
            {
                throw new ArgumentException("El correo electrónico es requerido.");
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("La contraseña es requerida.");
            }

            // Validar formato de correo
            if (!ValidacionesBO.ValidarEmail(correo))
            {
                throw new ArgumentException(ValidacionesBO.MensajeErrorEmail);
            }

            // Validar contraseña
            if (!ValidacionesBO.ValidarPassword(password, 6))
            {
                throw new ArgumentException(ValidacionesBO.MensajeErrorPassword(6));
            }

            // Verificar que el correo no exista
            if (dao.BuscarPorEmail(correo) != null)
            {
                throw new ArgumentException("El correo electrónico ya está registrado.");
            }

            // Cifrar contraseña
            byte[] passwordCifrada = SeguridadBO.CifrarAES(password);

            // Crear objeto Usuario
            Usuario nuevoUsuario = new Usuario
            {
                nombre = nombre.Trim(),
                apellido = apellido.Trim(),
                correo = correo.Trim().ToLower(),
                contrasena = passwordCifrada,
                activo = activo,
                intentosFallidos = 0,
                bloqueadoHasta = null,
                fechaRegistro = DateTime.Now,
                fotoPerfil = null
            };

            // Crear usuario en la BD
            return dao.CrearUsuario(nuevoUsuario);
        }

        /// <summary>
        /// Actualiza los datos de un usuario
        /// </summary>
        /// <param name="usuario">Objeto Usuario con los datos actualizados</param>
        /// <param name="actualizarPassword">Si debe actualizar la contraseña</param>
        /// <param name="nuevaPassword">Nueva contraseña (solo si actualizarPassword es true)</param>
        public void ActualizarUsuario(Usuario usuario, bool actualizarPassword = false, string nuevaPassword = null)
        {
            if (usuario == null)
            {
                throw new ArgumentNullException(nameof(usuario), "El usuario no puede ser nulo.");
            }

            if (usuario.idUsuario <= 0)
            {
                throw new ArgumentException("El ID del usuario es inválido.");
            }

            // Verificar que el usuario exista
            var usuarioExistente = dao.BuscarPorId(usuario.idUsuario);
            if (usuarioExistente == null)
            {
                throw new Exception("El usuario no existe.");
            }

            // Validaciones
            if (string.IsNullOrWhiteSpace(usuario.nombre))
            {
                throw new ArgumentException("El nombre es requerido.");
            }

            if (string.IsNullOrWhiteSpace(usuario.apellido))
            {
                throw new ArgumentException("El apellido es requerido.");
            }

            if (string.IsNullOrWhiteSpace(usuario.correo))
            {
                throw new ArgumentException("El correo electrónico es requerido.");
            }

            // Validar formato de correo
            if (!ValidacionesBO.ValidarEmail(usuario.correo))
            {
                throw new ArgumentException(ValidacionesBO.MensajeErrorEmail);
            }

            // Verificar que no exista otro usuario con el mismo correo (excepto el actual)
            var usuarioConMismoCorreo = dao.BuscarPorEmail(usuario.correo);
            if (usuarioConMismoCorreo != null && usuarioConMismoCorreo.idUsuario != usuario.idUsuario)
            {
                throw new ArgumentException("El correo electrónico ya está registrado por otro usuario.");
            }

            // Si se debe actualizar la contraseña
            if (actualizarPassword)
            {
                if (string.IsNullOrWhiteSpace(nuevaPassword))
                {
                    throw new ArgumentException("Debe proporcionar una nueva contraseña.");
                }

                if (!ValidacionesBO.ValidarPassword(nuevaPassword, 6))
                {
                    throw new ArgumentException(ValidacionesBO.MensajeErrorPassword(6));
                }

                // Cifrar nueva contraseña
                usuario.contrasena = SeguridadBO.CifrarAES(nuevaPassword);
            }
            else
            {
                // Mantener la contraseña actual
                usuario.contrasena = usuarioExistente.contrasena;
            }

            dao.ActualizarUsuario(usuario);
        }

        /// <summary>
        /// Elimina un usuario (soft delete - desactiva)
        /// </summary>
        /// <param name="idUsuario">ID del usuario</param>
        public void EliminarUsuario(int idUsuario)
        {
            if (idUsuario <= 0)
            {
                throw new ArgumentException("El ID del usuario es inválido.");
            }

            var usuario = dao.BuscarPorId(idUsuario);
            if (usuario == null)
            {
                throw new Exception("El usuario no existe.");
            }

            dao.EliminarUsuario(idUsuario);
        }
    }
}
