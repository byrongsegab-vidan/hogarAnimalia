using System;
using System.Collections.Generic;
using System.Linq;
using hogarAnimalia.Negocio;
using EstadoMascotaLINQ = hogarAnimalia.Datos.EstadoMascota;

namespace hogarAnimalia.Datos
{
    /// <summary>
    /// Capa de Datos - Acceso a datos de EstadoMascota usando LINQ to SQL
    /// </summary>
    public class EstadoMascotaDAO
    {
        /// <summary>
        /// Busca un estado por su ID
        /// </summary>
        public Negocio.EstadoMascota BuscarPorId(int idEstado)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var estadoBD = (from e in dc.EstadoMascotas
                              where e.IdEstado == idEstado
                              select e).FirstOrDefault();

                if (estadoBD != null)
                {
                    return MapearEstadoMascota(estadoBD);
                }
            }
            return null;
        }

        /// <summary>
        /// Busca un estado por su nombre
        /// </summary>
        public Negocio.EstadoMascota BuscarPorNombre(string nombre)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var estadoBD = (from e in dc.EstadoMascotas
                              where e.Nombre == nombre
                              select e).FirstOrDefault();

                if (estadoBD != null)
                {
                    return MapearEstadoMascota(estadoBD);
                }
            }
            return null;
        }

        /// <summary>
        /// Lista todos los estados
        /// </summary>
        public List<Negocio.EstadoMascota> ListarTodos()
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var estadosBD = (from e in dc.EstadoMascotas
                               orderby e.Nombre ascending
                               select e).ToList();

                return estadosBD.Select(MapearEstadoMascota).ToList();
            }
        }

        /// <summary>
        /// Crea un nuevo estado
        /// </summary>
        public int CrearEstadoMascota(Negocio.EstadoMascota estado)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var estadoBD = new EstadoMascotaLINQ
                {
                    Nombre = estado.Nombre
                };

                dc.EstadoMascotas.InsertOnSubmit(estadoBD);
                dc.SubmitChanges();

                return estadoBD.IdEstado;
            }
        }

        /// <summary>
        /// Actualiza un estado existente
        /// </summary>
        public void ActualizarEstadoMascota(Negocio.EstadoMascota estado)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var estadoBD = (from e in dc.EstadoMascotas
                              where e.IdEstado == estado.IdEstado
                              select e).FirstOrDefault();

                if (estadoBD != null)
                {
                    estadoBD.Nombre = estado.Nombre;
                    dc.SubmitChanges();
                }
            }
        }

        /// <summary>
        /// Verifica si un estado tiene mascotas asignadas
        /// </summary>
        public bool TieneMascotasAsignadas(int idEstado)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                return (from m in dc.Mascotas
                       where m.IdEstado == idEstado
                       select m).Any();
            }
        }

        /// <summary>
        /// Elimina un estado
        /// </summary>
        public void EliminarEstadoMascota(int idEstado)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var estadoBD = (from e in dc.EstadoMascotas
                              where e.IdEstado == idEstado
                              select e).FirstOrDefault();

                if (estadoBD != null)
                {
                    dc.EstadoMascotas.DeleteOnSubmit(estadoBD);
                    dc.SubmitChanges();
                }
            }
        }

        /// <summary>
        /// Mapea un objeto EstadoMascota de LINQ a un objeto EstadoMascota de Negocio
        /// </summary>
        private Negocio.EstadoMascota MapearEstadoMascota(EstadoMascotaLINQ estadoBD)
        {
            return new Negocio.EstadoMascota
            {
                IdEstado = estadoBD.IdEstado,
                Nombre = estadoBD.Nombre ?? string.Empty
            };
        }
    }
}
