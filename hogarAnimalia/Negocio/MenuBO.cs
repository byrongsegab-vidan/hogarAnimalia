using System;
using System.Collections.Generic;
using System.Linq;
using hogarAnimalia.Datos;

namespace hogarAnimalia.Negocio
{
    /// <summary>
    /// Capa de Negocio - Lógica de negocio para gestión de menús
    /// </summary>
    public class MenuBO
    {
        private MenuDAO dao = new MenuDAO();
        private UsuarioDAO usuarioDAO = new UsuarioDAO();

        /// <summary>
        /// Obtiene los menús que puede ver un usuario según sus roles
        /// </summary>
        /// <param name="idUsuario">ID del usuario</param>
        /// <returns>Lista de menús ordenados</returns>
        public List<Menu> ObtenerMenusPorUsuario(int idUsuario)
        {
            // Obtener roles del usuario
            List<string> nombresRoles = usuarioDAO.ObtenerRolesUsuario(idUsuario);

            if (nombresRoles == null || nombresRoles.Count == 0)
            {
                return new List<Menu>();
            }

            // Obtener IDs de roles
            List<int> idsRoles = new List<int>();
            using (var dc = Conexion.ObtenerDataContext())
            {
                idsRoles = (from r in dc.Rols
                          where nombresRoles.Contains(r.Nombre)
                          select r.IdRol).ToList();
            }

            if (idsRoles.Count == 0)
            {
                return new List<Menu>();
            }

            // Obtener menús de esos roles
            return dao.ObtenerMenusPorRoles(idsRoles);
        }

        /// <summary>
        /// Obtiene los menús asignados a un rol específico
        /// </summary>
        /// <param name="idRol">ID del rol</param>
        /// <returns>Lista de menús</returns>
        public List<Menu> ObtenerMenusPorRol(int idRol)
        {
            return dao.ObtenerMenusPorRol(idRol);
        }

        /// <summary>
        /// Lista todos los menús (para administración)
        /// </summary>
        /// <returns>Lista de todos los menús</returns>
        public List<Menu> ListarTodosLosMenus()
        {
            return dao.ListarTodosLosMenus();
        }

        /// <summary>
        /// Busca un menú por su ID
        /// </summary>
        /// <param name="idMenu">ID del menú</param>
        /// <returns>Menú o null si no existe</returns>
        public Menu BuscarMenuPorId(int idMenu)
        {
            return dao.BuscarPorId(idMenu);
        }

        /// <summary>
        /// Crea un nuevo menú
        /// </summary>
        /// <param name="nombre">Nombre del menú</param>
        /// <param name="url">URL del menú</param>
        /// <param name="icono">Icono del menú (Bootstrap Icons)</param>
        /// <param name="orden">Orden de visualización</param>
        /// <param name="descripcion">Descripción del menú</param>
        /// <param name="idMenuPadre">ID del menú padre (para submenús, null si no tiene)</param>
        /// <returns>ID del menú creado</returns>
        public int CrearMenu(string nombre, string url, string icono = "", int orden = 0, string descripcion = "", int? idMenuPadre = null, bool activo = true)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException("El nombre del menú es requerido.");
            }

            if (string.IsNullOrWhiteSpace(url))
            {
                throw new ArgumentException("La URL del menú es requerida.");
            }

            // Verificar que no exista un menú con el mismo nombre
            var menusExistentes = dao.ListarTodosLosMenus();
            if (menusExistentes.Any(m => m.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase)))
            {
                throw new Exception("Ya existe un menú con ese nombre.");
            }

            var menu = new Menu
            {
                Nombre = nombre.Trim(),
                Url = url.Trim(),
                Icono = icono?.Trim() ?? "",
                Orden = orden,
                Activo = activo,
                Descripcion = descripcion?.Trim() ?? "",
                IdMenuPadre = idMenuPadre
            };

            return dao.CrearMenu(menu);
        }

        /// <summary>
        /// Actualiza un menú existente
        /// </summary>
        /// <param name="menu">Objeto Menu con los datos actualizados</param>
        public void ActualizarMenu(Menu menu)
        {
            if (menu == null)
            {
                throw new ArgumentNullException(nameof(menu), "El menú no puede ser nulo.");
            }

            if (menu.IdMenu <= 0)
            {
                throw new ArgumentException("El ID del menú es inválido.");
            }

            // Verificar que el menú exista
            var menuExistente = dao.BuscarPorId(menu.IdMenu);
            if (menuExistente == null)
            {
                throw new Exception("El menú no existe.");
            }

            // Validaciones
            if (string.IsNullOrWhiteSpace(menu.Nombre))
            {
                throw new ArgumentException("El nombre del menú es requerido.");
            }

            if (string.IsNullOrWhiteSpace(menu.Url))
            {
                throw new ArgumentException("La URL del menú es requerida.");
            }

            // Verificar que no exista otro menú con el mismo nombre (excepto el actual)
            var menusExistentes = dao.ListarTodosLosMenus();
            if (menusExistentes.Any(m => m.IdMenu != menu.IdMenu && m.Nombre.Equals(menu.Nombre, StringComparison.OrdinalIgnoreCase)))
            {
                throw new Exception("Ya existe otro menú con ese nombre.");
            }

            dao.ActualizarMenu(menu);
        }

        /// <summary>
        /// Elimina un menú (soft delete)
        /// </summary>
        /// <param name="idMenu">ID del menú</param>
        public void EliminarMenu(int idMenu)
        {
            if (idMenu <= 0)
            {
                throw new ArgumentException("El ID del menú es inválido.");
            }

            var menu = dao.BuscarPorId(idMenu);
            if (menu == null)
            {
                throw new Exception("El menú no existe.");
            }

            dao.EliminarMenu(idMenu);
        }

        /// <summary>
        /// Asigna un menú a un rol
        /// </summary>
        /// <param name="idRol">ID del rol</param>
        /// <param name="idMenu">ID del menú</param>
        public void AsignarMenuARol(int idRol, int idMenu)
        {
            if (idRol <= 0)
            {
                throw new ArgumentException("El ID del rol es inválido.");
            }

            if (idMenu <= 0)
            {
                throw new ArgumentException("El ID del menú es inválido.");
            }

            // Verificar que el menú exista
            var menu = dao.BuscarPorId(idMenu);
            if (menu == null)
            {
                throw new Exception("El menú no existe.");
            }

            // Verificar que el rol exista
            using (var dc = Conexion.ObtenerDataContext())
            {
                var rol = (from r in dc.Rols
                          where r.IdRol == idRol
                          select r).FirstOrDefault();

                if (rol == null)
                {
                    throw new Exception("El rol no existe.");
                }
            }

            dao.AsignarMenuARol(idRol, idMenu);
        }

        /// <summary>
        /// Quita un menú de un rol
        /// </summary>
        /// <param name="idRol">ID del rol</param>
        /// <param name="idMenu">ID del menú</param>
        public void QuitarMenuDeRol(int idRol, int idMenu)
        {
            if (idRol <= 0)
            {
                throw new ArgumentException("El ID del rol es inválido.");
            }

            if (idMenu <= 0)
            {
                throw new ArgumentException("El ID del menú es inválido.");
            }

            dao.QuitarMenuDeRol(idRol, idMenu);
        }

        /// <summary>
        /// Obtiene los roles asignados a un menú
        /// </summary>
        /// <param name="idMenu">ID del menú</param>
        /// <returns>Lista de IDs de roles</returns>
        public List<int> ObtenerRolesDelMenu(int idMenu)
        {
            if (idMenu <= 0)
            {
                throw new ArgumentException("El ID del menú es inválido.");
            }

            return dao.ObtenerRolesDelMenu(idMenu);
        }
    }
}
