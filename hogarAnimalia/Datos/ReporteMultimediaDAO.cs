using System;
using System.Collections.Generic;
using System.Linq;
using hogarAnimalia.Negocio;
using ReporteMultimediaLINQ = hogarAnimalia.Datos.ReporteMultimedia;

namespace hogarAnimalia.Datos
{
    /// <summary>
    /// Capa de Datos - Acceso a datos de ReporteMultimedia usando LINQ to SQL
    /// </summary>
    public class ReporteMultimediaDAO
    {
        public Negocio.ReporteMultimedia BuscarPorId(int idMediaReporte)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var mediaBD = (from m in dc.ReporteMultimedias
                               where m.IdMediaReporte == idMediaReporte
                               select m).FirstOrDefault();

                return mediaBD != null ? MapearReporteMultimedia(mediaBD) : null;
            }
        }

        public List<Negocio.ReporteMultimedia> ListarPorReporte(int idReporte)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var mediasBD = (from m in dc.ReporteMultimedias
                                where m.IdReporte == idReporte
                                orderby m.FechaSubida descending, m.IdMediaReporte descending
                                select m).ToList();

                return mediasBD.Select(MapearReporteMultimedia).ToList();
            }
        }

        public List<Negocio.ReporteMultimedia> ListarTodos()
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var mediasBD = (from m in dc.ReporteMultimedias
                                orderby m.FechaSubida descending, m.IdMediaReporte descending
                                select m).ToList();

                return mediasBD.Select(MapearReporteMultimedia).ToList();
            }
        }

        public int CrearReporteMultimedia(Negocio.ReporteMultimedia media)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var mediaBD = new ReporteMultimediaLINQ
                {
                    IdReporte = media.IdReporte,
                    UrlArchivo = media.UrlArchivo,
                    TipoArchivo = media.TipoArchivo,
                    FechaSubida = media.FechaSubida
                };

                dc.ReporteMultimedias.InsertOnSubmit(mediaBD);
                dc.SubmitChanges();

                return mediaBD.IdMediaReporte;
            }
        }

        public void ActualizarReporteMultimedia(Negocio.ReporteMultimedia media)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var mediaBD = (from m in dc.ReporteMultimedias
                               where m.IdMediaReporte == media.IdMediaReporte
                               select m).FirstOrDefault();

                if (mediaBD != null)
                {
                    mediaBD.IdReporte = media.IdReporte;
                    mediaBD.UrlArchivo = media.UrlArchivo;
                    mediaBD.TipoArchivo = media.TipoArchivo;
                    mediaBD.FechaSubida = media.FechaSubida;

                    dc.SubmitChanges();
                }
            }
        }

        public void EliminarReporteMultimedia(int idMediaReporte)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var mediaBD = (from m in dc.ReporteMultimedias
                               where m.IdMediaReporte == idMediaReporte
                               select m).FirstOrDefault();

                if (mediaBD != null)
                {
                    dc.ReporteMultimedias.DeleteOnSubmit(mediaBD);
                    dc.SubmitChanges();
                }
            }
        }

        private Negocio.ReporteMultimedia MapearReporteMultimedia(ReporteMultimediaLINQ mediaBD)
        {
            return new Negocio.ReporteMultimedia
            {
                IdMediaReporte = mediaBD.IdMediaReporte,
                IdReporte = mediaBD.IdReporte,
                UrlArchivo = mediaBD.UrlArchivo ?? string.Empty,
                TipoArchivo = mediaBD.TipoArchivo ?? string.Empty,
                FechaSubida = mediaBD.FechaSubida
            };
        }
    }
}
