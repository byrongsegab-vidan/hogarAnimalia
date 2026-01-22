using System;
using System.Collections.Generic;
using System.Linq;
using hogarAnimalia.Negocio;
using SolicitudAdopcionLINQ = hogarAnimalia.Datos.SolicitudAdopcion;

namespace hogarAnimalia.Datos
{
    /// <summary>
    /// Capa de Datos - Acceso a datos de SolicitudAdopcion usando LINQ to SQL
    /// </summary>
    public class SolicitudAdopcionDAO
    {
        public Negocio.SolicitudAdopcion BuscarPorId(int idSolicitud)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var solicitudBD = (from s in dc.SolicitudAdopcions
                                   where s.IdSolicitud == idSolicitud
                                   select s).FirstOrDefault();

                return solicitudBD != null ? MapearSolicitud(solicitudBD) : null;
            }
        }

        public List<Negocio.SolicitudAdopcion> ListarTodos()
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var solicitudesBD = (from s in dc.SolicitudAdopcions
                                     orderby s.FechaSolicitud descending, s.IdSolicitud descending
                                     select s).ToList();

                return solicitudesBD.Select(MapearSolicitud).ToList();
            }
        }

        public List<Negocio.SolicitudAdopcion> ListarPorMascota(int idMascota)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var solicitudesBD = (from s in dc.SolicitudAdopcions
                                     where s.IdMascota == idMascota
                                     orderby s.FechaSolicitud descending, s.IdSolicitud descending
                                     select s).ToList();

                return solicitudesBD.Select(MapearSolicitud).ToList();
            }
        }

        public List<Negocio.SolicitudAdopcion> ListarPorUsuario(int idUsuario)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var solicitudesBD = (from s in dc.SolicitudAdopcions
                                     where s.IdUsuario == idUsuario
                                     orderby s.FechaSolicitud descending, s.IdSolicitud descending
                                     select s).ToList();

                return solicitudesBD.Select(MapearSolicitud).ToList();
            }
        }

        public int CrearSolicitud(Negocio.SolicitudAdopcion solicitud)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var solicitudBD = new SolicitudAdopcionLINQ
                {
                    IdMascota = solicitud.IdMascota,
                    IdUsuario = solicitud.IdUsuario,
                    EstadoSolicitud = solicitud.EstadoSolicitud,
                    FechaSolicitud = solicitud.FechaSolicitud
                };

                dc.SolicitudAdopcions.InsertOnSubmit(solicitudBD);
                dc.SubmitChanges();

                return solicitudBD.IdSolicitud;
            }
        }

        public void ActualizarSolicitud(Negocio.SolicitudAdopcion solicitud)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var solicitudBD = (from s in dc.SolicitudAdopcions
                                   where s.IdSolicitud == solicitud.IdSolicitud
                                   select s).FirstOrDefault();

                if (solicitudBD != null)
                {
                    solicitudBD.IdMascota = solicitud.IdMascota;
                    solicitudBD.IdUsuario = solicitud.IdUsuario;
                    solicitudBD.EstadoSolicitud = solicitud.EstadoSolicitud;
                    solicitudBD.FechaSolicitud = solicitud.FechaSolicitud;

                    dc.SubmitChanges();
                }
            }
        }

        public void EliminarSolicitud(int idSolicitud)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var solicitudBD = (from s in dc.SolicitudAdopcions
                                   where s.IdSolicitud == idSolicitud
                                   select s).FirstOrDefault();

                if (solicitudBD != null)
                {
                    dc.SolicitudAdopcions.DeleteOnSubmit(solicitudBD);
                    dc.SubmitChanges();
                }
            }
        }

        private Negocio.SolicitudAdopcion MapearSolicitud(SolicitudAdopcionLINQ solicitudBD)
        {
            return new Negocio.SolicitudAdopcion
            {
                IdSolicitud = solicitudBD.IdSolicitud,
                IdMascota = solicitudBD.IdMascota,
                IdUsuario = solicitudBD.IdUsuario,
                EstadoSolicitud = solicitudBD.EstadoSolicitud ?? string.Empty,
                FechaSolicitud = solicitudBD.FechaSolicitud
            };
        }
    }
}
