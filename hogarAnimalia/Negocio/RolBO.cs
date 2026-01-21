using System;
using System.Collections.Generic;
using System.Linq;
using hogarAnimalia.Datos;

namespace hogarAnimalia.Negocio
{
    /// <summary>
    /// Capa de Negocio - Lógica de negocio para Rol
    /// </summary>
    public class RolBO
    {
        private RolDAO dao = new RolDAO();

        /// <summary>
        /// Busca un rol por su ID
        /// </summary>
        public Rol BuscarPorId(int idRol)
        {
            if (idRol <= 0)
            {
                throw new ArgumentException("El ID del rol es inválido.");
            }

            return dao.BuscarPorId(idRol);
        }

        /// <summary>
        /// Busca un rol por su nombre
        /// </summary>
        public Rol BuscarPorNombre(string nombreRol)
        {
            if (string.IsNullOrWhiteSpace(nombreRol))
            {
                throw new ArgumentException("El nombre del rol es requerido.");
            }

            return dao.BuscarPorNombre(nombreRol);
        }

        /// <summary>
        /// Lista todos los roles
        /// </summary>
        public List<Rol> ListarTodos()
        {
            return dao.ListarTodos();
        }

        /// <summary>
        /// Crea un nuevo rol
        /// </summary>
        public int CrearRol(string nombre)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException("El nombre del rol es requerido.");
            }

            // Verificar que no exista un rol con el mismo nombre
            var rolExistente = dao.BuscarPorNombre(nombre.Trim());
            if (rolExistente != null)
            {
                throw new Exception("Ya existe un rol con ese nombre.");
            }

            var rol = new Rol
            {
                Nombre = nombre.Trim()
            };

            return dao.CrearRol(rol);
        }

        /// <summary>
        /// Actualiza un rol existente
        /// </summary>
        public void ActualizarRol(Rol rol)
        {
            if (rol == null)
            {
                throw new ArgumentNullException(nameof(rol), "El rol no puede ser nulo.");
            }

            if (rol.IdRol <= 0)
            {
                throw new ArgumentException("El ID del rol es inválido.");
            }

            // Verificar que el rol exista
            var rolExistente = dao.BuscarPorId(rol.IdRol);
            if (rolExistente == null)
            {
                throw new Exception("El rol no existe.");
            }

            // Validaciones
            if (string.IsNullOrWhiteSpace(rol.Nombre))
            {
                throw new ArgumentException("El nombre del rol es requerido.");
            }

            // Verificar que no exista otro rol con el mismo nombre (excepto el actual)
            var rolConMismoNombre = dao.BuscarPorNombre(rol.Nombre.Trim());
            if (rolConMismoNombre != null && rolConMismoNombre.IdRol != rol.IdRol)
            {
                throw new Exception("Ya existe otro rol con ese nombre.");
            }

            rol.Nombre = rol.Nombre.Trim();
            dao.ActualizarRol(rol);
        }

        /// <summary>
        /// Elimina un rol
        /// </summary>
        public void EliminarRol(int idRol)
        {
            if (idRol <= 0)
            {
                throw new ArgumentException("El ID del rol es inválido.");
            }

            var rol = dao.BuscarPorId(idRol);
            if (rol == null)
            {
                throw new Exception("El rol no existe.");
            }

            // Verificar que no tenga usuarios asignados
            using (var dc = Conexion.ObtenerDataContext())
            {
                var tieneUsuarios = (from ur in dc.UsuarioRols
                                    where ur.IdRol == idRol
                                    select ur).Any();

                if (tieneUsuarios)
                {
                    throw new Exception("No se puede eliminar el rol porque tiene usuarios asignados.");
                }
            }

            dao.EliminarRol(idRol);
        }
    }
}
