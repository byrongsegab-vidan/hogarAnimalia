using System;
using System.Collections.Generic;
using System.Linq;
using hogarAnimalia.Negocio;
using UsuarioLINQ = hogarAnimalia.Datos.Usuario;
using MenuLINQ = hogarAnimalia.Datos.Menu;
using RolMenuLINQ = hogarAnimalia.Datos.RolMenu;

namespace hogarAnimalia.Datos
{
    /// <summary>
    /// Capa de Datos - Acceso a datos de Menu usando LINQ to SQL
    /// </summary>
    public class MenuDAO
    {
        /// <summary>
        /// Obtiene todos los menús activos asignados a un rol específico
        /// </summary>
        /// <param name="idRol">ID del rol</param>
        /// <returns>Lista de menús ordenados por Orden</returns>
        public List<Negocio.Menu> ObtenerMenusPorRol(int idRol)
        {
            try
            {
                using (var dc = Conexion.ObtenerDataContext())
                {
                    var menus = (from rm in dc.RolMenus
                               join m in dc.Menus on rm.IdMenu equals m.IdMenu
                               where rm.IdRol == idRol && m.Activo == true
                               orderby m.Orden ascending
                               select m).ToList();

                    return menus.Select(MapearMenu).ToList();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"⚠️ Error en ObtenerMenusPorRol: {ex.Message}");
                System.Diagnostics.Debug.WriteLine("Las tablas Menu y RolMenu deben estar mapeadas en DataClasses.dbml");
                return new List<Negocio.Menu>();
            }
        }

        /// <summary>
        /// Obtiene todos los menús activos asignados a una lista de roles
        /// </summary>
        /// <param name="idsRol">Lista de IDs de roles</param>
        /// <returns>Lista de menús únicos ordenados por Orden</returns>
        public List<Negocio.Menu> ObtenerMenusPorRoles(List<int> idsRol)
        {
            try
            {
                using (var dc = Conexion.ObtenerDataContext())
                {
                    var menus = (from rm in dc.RolMenus
                               join m in dc.Menus on rm.IdMenu equals m.IdMenu
                               where idsRol.Contains(rm.IdRol) && m.Activo == true
                               orderby m.Orden ascending
                               select m).Distinct().ToList();

                    return menus.Select(MapearMenu).ToList();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"⚠️ Error en ObtenerMenusPorRoles: {ex.Message}");
                return new List<Negocio.Menu>();
            }
        }

        /// <summary>
        /// Obtiene todos los menús activos (para administración)
        /// </summary>
        /// <returns>Lista de todos los menús</returns>
        public List<Negocio.Menu> ListarTodosLosMenus()
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var menus = (from m in dc.Menus
                           orderby m.Orden ascending, m.Nombre ascending
                           select m).ToList();

                return menus.Select(MapearMenu).ToList();
            }
        }

        /// <summary>
        /// Busca un menú por su ID
        /// </summary>
        /// <param name="idMenu">ID del menú</param>
        /// <returns>Menú o null si no existe</returns>
        public Negocio.Menu BuscarPorId(int idMenu)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var menuBD = (from m in dc.Menus
                            where m.IdMenu == idMenu
                            select m).FirstOrDefault();

                if (menuBD != null)
                {
                    return MapearMenu(menuBD);
                }
            }
            return null;
        }

        /// <summary>
        /// Crea un nuevo menú
        /// </summary>
        /// <param name="menu">Objeto Menu con los datos</param>
        /// <returns>ID del menú creado</returns>
        public int CrearMenu(Negocio.Menu menu)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var menuBD = new MenuLINQ
                {
                    Nombre = menu.Nombre,
                    Url = menu.Url,
                    Icono = menu.Icono ?? string.Empty,
                    Orden = menu.Orden,
                    Activo = menu.Activo,
                    Descripcion = menu.Descripcion ?? string.Empty,
                    IdMenuPadre = menu.IdMenuPadre
                };

                dc.Menus.InsertOnSubmit(menuBD);
                dc.SubmitChanges();

                return menuBD.IdMenu;
            }
        }

        /// <summary>
        /// Actualiza un menú existente
        /// </summary>
        /// <param name="menu">Objeto Menu con los datos actualizados</param>
        public void ActualizarMenu(Negocio.Menu menu)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var menuBD = (from m in dc.Menus
                            where m.IdMenu == menu.IdMenu
                            select m).FirstOrDefault();

                if (menuBD != null)
                {
                    menuBD.Nombre = menu.Nombre;
                    menuBD.Url = menu.Url;
                    menuBD.Icono = menu.Icono ?? string.Empty;
                    menuBD.Orden = menu.Orden;
                    menuBD.Activo = menu.Activo;
                    menuBD.Descripcion = menu.Descripcion ?? string.Empty;
                    menuBD.IdMenuPadre = menu.IdMenuPadre;

                    dc.SubmitChanges();
                }
            }
        }

        /// <summary>
        /// Elimina un menú (soft delete - desactiva)
        /// </summary>
        /// <param name="idMenu">ID del menú</param>
        public void EliminarMenu(int idMenu)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var menuBD = (from m in dc.Menus
                            where m.IdMenu == idMenu
                            select m).FirstOrDefault();

                if (menuBD != null)
                {
                    menuBD.Activo = false;
                    dc.SubmitChanges();
                }
            }
        }

        /// <summary>
        /// Asigna un menú a un rol
        /// </summary>
        /// <param name="idRol">ID del rol</param>
        /// <param name="idMenu">ID del menú</param>
        public void AsignarMenuARol(int idRol, int idMenu)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                // Verificar si ya existe la asignación
                var existe = (from rm in dc.RolMenus
                            where rm.IdRol == idRol && rm.IdMenu == idMenu
                            select rm).FirstOrDefault();

                if (existe == null)
                {
                    var rolMenu = new RolMenuLINQ
                    {
                        IdRol = idRol,
                        IdMenu = idMenu
                    };

                    dc.RolMenus.InsertOnSubmit(rolMenu);
                    dc.SubmitChanges();
                }
            }
        }

        /// <summary>
        /// Quita un menú de un rol
        /// </summary>
        /// <param name="idRol">ID del rol</param>
        /// <param name="idMenu">ID del menú</param>
        public void QuitarMenuDeRol(int idRol, int idMenu)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var rolMenu = (from rm in dc.RolMenus
                             where rm.IdRol == idRol && rm.IdMenu == idMenu
                             select rm).FirstOrDefault();

                if (rolMenu != null)
                {
                    dc.RolMenus.DeleteOnSubmit(rolMenu);
                    dc.SubmitChanges();
                }
            }
        }

        /// <summary>
        /// Obtiene los roles asignados a un menú
        /// </summary>
        /// <param name="idMenu">ID del menú</param>
        /// <returns>Lista de IDs de roles</returns>
        public List<int> ObtenerRolesDelMenu(int idMenu)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var roles = (from rm in dc.RolMenus
                           where rm.IdMenu == idMenu
                           select rm.IdRol).ToList();

                return roles;
            }
        }

        /// <summary>
        /// Mapea un objeto Menu de LINQ to SQL a un objeto Menu de Negocio
        /// </summary>
        private Negocio.Menu MapearMenu(MenuLINQ menuBD)
        {
            return new Negocio.Menu
            {
                IdMenu = menuBD.IdMenu,
                Nombre = menuBD.Nombre,
                Url = menuBD.Url,
                Icono = menuBD.Icono,
                Orden = menuBD.Orden ?? 0,
                Activo = menuBD.Activo ?? true,
                Descripcion = menuBD.Descripcion,
                IdMenuPadre = menuBD.IdMenuPadre
            };
        }
    }
}
