using System;
using System.Collections.Generic;
using System.Linq;
using hogarAnimalia.Negocio;
using MascotaMultimediaLINQ = hogarAnimalia.Datos.MascotaMultimedia;

namespace hogarAnimalia.Datos
{
    /// <summary>
    /// Capa de Datos - Acceso a datos de MascotaMultimedia usando LINQ to SQL
    /// </summary>
    public class MascotaMultimediaDAO
    {
        public Negocio.MascotaMultimedia BuscarPorId(int idMedia)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var mediaBD = (from m in dc.MascotaMultimedias
                               where m.IdMedia == idMedia
                               select m).FirstOrDefault();

                return mediaBD != null ? MapearMascotaMultimedia(mediaBD) : null;
            }
        }

        public List<Negocio.MascotaMultimedia> ListarPorMascota(int idMascota)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var mediasBD = (from m in dc.MascotaMultimedias
                                where m.IdMascota == idMascota
                                orderby m.EsPrincipal descending, m.FechaSubida descending, m.IdMedia descending
                                select m).ToList();

                return mediasBD.Select(MapearMascotaMultimedia).ToList();
            }
        }

        public List<Negocio.MascotaMultimedia> ListarTodos()
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var mediasBD = (from m in dc.MascotaMultimedias
                                orderby m.IdMedia descending
                                select m).ToList();

                return mediasBD.Select(MapearMascotaMultimedia).ToList();
            }
        }

        public int CrearMascotaMultimedia(Negocio.MascotaMultimedia media)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var mediaBD = new MascotaMultimediaLINQ
                {
                    IdMascota = media.IdMascota,
                    UrlArchivo = media.UrlArchivo,
                    TipoArchivo = media.TipoArchivo,
                    Formato = media.Formato,
                    EsPrincipal = media.EsPrincipal,
                    FechaSubida = media.FechaSubida
                };

                dc.MascotaMultimedias.InsertOnSubmit(mediaBD);
                dc.SubmitChanges();

                return mediaBD.IdMedia;
            }
        }

        public void ActualizarMascotaMultimedia(Negocio.MascotaMultimedia media)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var mediaBD = (from m in dc.MascotaMultimedias
                               where m.IdMedia == media.IdMedia
                               select m).FirstOrDefault();

                if (mediaBD != null)
                {
                    mediaBD.IdMascota = media.IdMascota;
                    mediaBD.UrlArchivo = media.UrlArchivo;
                    mediaBD.TipoArchivo = media.TipoArchivo;
                    mediaBD.Formato = media.Formato;
                    mediaBD.EsPrincipal = media.EsPrincipal;
                    mediaBD.FechaSubida = media.FechaSubida;

                    dc.SubmitChanges();
                }
            }
        }

        public void EliminarMascotaMultimedia(int idMedia)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var mediaBD = (from m in dc.MascotaMultimedias
                               where m.IdMedia == idMedia
                               select m).FirstOrDefault();

                if (mediaBD != null)
                {
                    dc.MascotaMultimedias.DeleteOnSubmit(mediaBD);
                    dc.SubmitChanges();
                }
            }
        }

        private Negocio.MascotaMultimedia MapearMascotaMultimedia(MascotaMultimediaLINQ mediaBD)
        {
            return new Negocio.MascotaMultimedia
            {
                IdMedia = mediaBD.IdMedia,
                IdMascota = mediaBD.IdMascota,
                UrlArchivo = mediaBD.UrlArchivo ?? string.Empty,
                TipoArchivo = mediaBD.TipoArchivo ?? string.Empty,
                Formato = mediaBD.Formato ?? string.Empty,
                EsPrincipal = mediaBD.EsPrincipal,
                FechaSubida = mediaBD.FechaSubida
            };
        }
    }
}
