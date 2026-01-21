using System;
using System.Collections.Generic;
using System.Linq;
using hogarAnimalia.Negocio;
using RolLINQ = hogarAnimalia.Datos.Rol;

namespace hogarAnimalia.Datos
{
    /// <summary>
    /// Capa de Datos - Acceso a datos de Rol usando LINQ to SQL
    /// </summary>
    public class RolDAO
    {
        /// <summary>
        /// Busca un rol por su ID
        /// </summary>
        public Negocio.Rol BuscarPorId(int idRol)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var rolBD = (from r in dc.Rols
                            where r.IdRol == idRol
                            select r).FirstOrDefault();

                if (rolBD != null)
                {
                    return MapearRol(rolBD);
                }
            }
            return null;
        }

        /// <summary>
        /// Busca un rol por su nombre
        /// </summary>
        public Negocio.Rol BuscarPorNombre(string nombreRol)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var rolBD = (from r in dc.Rols
                            where r.Nombre == nombreRol
                            select r).FirstOrDefault();

                if (rolBD != null)
                {
                    return MapearRol(rolBD);
                }
            }
            return null;
        }

        /// <summary>
        /// Lista todos los roles
        /// </summary>
        public List<Negocio.Rol> ListarTodos()
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var rolesBD = (from r in dc.Rols
                            orderby r.Nombre ascending
                            select r).ToList();

                return rolesBD.Select(MapearRol).ToList();
            }
        }

        /// <summary>
        /// Crea un nuevo rol
        /// </summary>
        public int CrearRol(Negocio.Rol rol)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var rolBD = new RolLINQ
                {
                    Nombre = rol.Nombre
                };

                dc.Rols.InsertOnSubmit(rolBD);
                dc.SubmitChanges();

                return rolBD.IdRol;
            }
        }

        /// <summary>
        /// Actualiza un rol existente
        /// </summary>
        public void ActualizarRol(Negocio.Rol rol)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var rolBD = (from r in dc.Rols
                            where r.IdRol == rol.IdRol
                            select r).FirstOrDefault();

                if (rolBD != null)
                {
                    rolBD.Nombre = rol.Nombre;
                    dc.SubmitChanges();
                }
            }
        }

        /// <summary>
        /// Elimina un rol
        /// </summary>
        public void EliminarRol(int idRol)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var rolBD = (from r in dc.Rols
                            where r.IdRol == idRol
                            select r).FirstOrDefault();

                if (rolBD != null)
                {
                    dc.Rols.DeleteOnSubmit(rolBD);
                    dc.SubmitChanges();
                }
            }
        }

        /// <summary>
        /// Mapea un objeto Rol de LINQ a un objeto Rol de Negocio
        /// </summary>
        private Negocio.Rol MapearRol(RolLINQ rolBD)
        {
            return new Negocio.Rol
            {
                IdRol = rolBD.IdRol,
                Nombre = rolBD.Nombre ?? string.Empty
            };
        }
    }
}
