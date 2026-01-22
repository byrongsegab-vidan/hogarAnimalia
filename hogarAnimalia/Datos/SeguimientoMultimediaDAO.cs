using System;
using System.Collections.Generic;
using System.Linq;
using hogarAnimalia.Negocio;
using SeguimientoMultimediaLINQ = hogarAnimalia.Datos.SeguimientoMultimedia;

namespace hogarAnimalia.Datos
{
    /// <summary>
    /// Capa de Datos - Acceso a datos de SeguimientoMultimedia usando LINQ to SQL
    /// </summary>
    public class SeguimientoMultimediaDAO
    {
        public Negocio.SeguimientoMultimedia BuscarPorId(int idMediaSeguimiento)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var mediaBD = (from m in dc.SeguimientoMultimedias
                               where m.IdMediaSeguimiento == idMediaSeguimiento
                               select m).FirstOrDefault();

                return mediaBD != null ? MapearSeguimientoMultimedia(mediaBD) : null;
            }
        }

        public List<Negocio.SeguimientoMultimedia> ListarPorSeguimiento(int idSeguimiento)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var mediasBD = (from m in dc.SeguimientoMultimedias
                                where m.IdSeguimiento == idSeguimiento
                                orderby m.FechaSubida descending, m.IdMediaSeguimiento descending
                                select m).ToList();

                return mediasBD.Select(MapearSeguimientoMultimedia).ToList();
            }
        }

        public List<Negocio.SeguimientoMultimedia> ListarTodos()
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var mediasBD = (from m in dc.SeguimientoMultimedias
                                orderby m.FechaSubida descending, m.IdMediaSeguimiento descending
                                select m).ToList();

                return mediasBD.Select(MapearSeguimientoMultimedia).ToList();
            }
        }

        public int CrearSeguimientoMultimedia(Negocio.SeguimientoMultimedia media)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var mediaBD = new SeguimientoMultimediaLINQ
                {
                    IdSeguimiento = media.IdSeguimiento,
                    UrlArchivo = media.UrlArchivo,
                    TipoArchivo = media.TipoArchivo,
                    CargadoPor = media.CargadoPor,
                    FechaSubida = media.FechaSubida
                };

                dc.SeguimientoMultimedias.InsertOnSubmit(mediaBD);
                dc.SubmitChanges();

                return mediaBD.IdMediaSeguimiento;
            }
        }

        public void ActualizarSeguimientoMultimedia(Negocio.SeguimientoMultimedia media)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var mediaBD = (from m in dc.SeguimientoMultimedias
                               where m.IdMediaSeguimiento == media.IdMediaSeguimiento
                               select m).FirstOrDefault();

                if (mediaBD != null)
                {
                    mediaBD.IdSeguimiento = media.IdSeguimiento;
                    mediaBD.UrlArchivo = media.UrlArchivo;
                    mediaBD.TipoArchivo = media.TipoArchivo;
                    mediaBD.CargadoPor = media.CargadoPor;
                    mediaBD.FechaSubida = media.FechaSubida;

                    dc.SubmitChanges();
                }
            }
        }

        public void EliminarSeguimientoMultimedia(int idMediaSeguimiento)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var mediaBD = (from m in dc.SeguimientoMultimedias
                               where m.IdMediaSeguimiento == idMediaSeguimiento
                               select m).FirstOrDefault();

                if (mediaBD != null)
                {
                    dc.SeguimientoMultimedias.DeleteOnSubmit(mediaBD);
                    dc.SubmitChanges();
                }
            }
        }

        private Negocio.SeguimientoMultimedia MapearSeguimientoMultimedia(SeguimientoMultimediaLINQ mediaBD)
        {
            return new Negocio.SeguimientoMultimedia
            {
                IdMediaSeguimiento = mediaBD.IdMediaSeguimiento,
                IdSeguimiento = mediaBD.IdSeguimiento,
                UrlArchivo = mediaBD.UrlArchivo ?? string.Empty,
                TipoArchivo = mediaBD.TipoArchivo ?? string.Empty,
                CargadoPor = mediaBD.CargadoPor ?? string.Empty,
                FechaSubida = mediaBD.FechaSubida
            };
        }
    }
}
