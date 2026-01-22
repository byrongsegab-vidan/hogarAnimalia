using System;
using System.Collections.Generic;
using hogarAnimalia.Datos;

namespace hogarAnimalia.Negocio
{
    /// <summary>
    /// Capa de Negocio - Logica de negocio para ReporteMultimedia
    /// </summary>
    public class ReporteMultimediaBO
    {
        private ReporteMultimediaDAO dao = new ReporteMultimediaDAO();
        private ReporteMascotaPerdidaDAO reporteDAO = new ReporteMascotaPerdidaDAO();

        public ReporteMultimedia BuscarPorId(int idMediaReporte)
        {
            if (idMediaReporte <= 0)
            {
                throw new ArgumentException("El ID del archivo es invalido.");
            }

            return dao.BuscarPorId(idMediaReporte);
        }

        public List<ReporteMultimedia> ListarPorReporte(int idReporte)
        {
            if (idReporte <= 0)
            {
                throw new ArgumentException("El ID del reporte es invalido.");
            }

            return dao.ListarPorReporte(idReporte);
        }

        public List<ReporteMultimedia> ListarTodos()
        {
            return dao.ListarTodos();
        }

        public int CrearReporteMultimedia(ReporteMultimedia media)
        {
            ValidarReporteMultimedia(media);

            var reporte = reporteDAO.BuscarPorId(media.IdReporte);
            if (reporte == null)
            {
                throw new ArgumentException("El reporte no existe.");
            }

            if (!media.FechaSubida.HasValue)
            {
                media.FechaSubida = DateTime.Now;
            }

            return dao.CrearReporteMultimedia(media);
        }

        public void ActualizarReporteMultimedia(ReporteMultimedia media)
        {
            if (media == null)
            {
                throw new ArgumentNullException(nameof(media), "El archivo no puede ser nulo.");
            }

            if (media.IdMediaReporte <= 0)
            {
                throw new ArgumentException("El ID del archivo es invalido.");
            }

            var existente = dao.BuscarPorId(media.IdMediaReporte);
            if (existente == null)
            {
                throw new Exception("El archivo no existe.");
            }

            ValidarReporteMultimedia(media);

            var reporte = reporteDAO.BuscarPorId(media.IdReporte);
            if (reporte == null)
            {
                throw new ArgumentException("El reporte no existe.");
            }

            dao.ActualizarReporteMultimedia(media);
        }

        public void EliminarReporteMultimedia(int idMediaReporte)
        {
            if (idMediaReporte <= 0)
            {
                throw new ArgumentException("El ID del archivo es invalido.");
            }

            var existente = dao.BuscarPorId(idMediaReporte);
            if (existente == null)
            {
                throw new Exception("El archivo no existe.");
            }

            dao.EliminarReporteMultimedia(idMediaReporte);
        }

        private void ValidarReporteMultimedia(ReporteMultimedia media)
        {
            if (media == null)
            {
                throw new ArgumentNullException(nameof(media), "El archivo no puede ser nulo.");
            }

            if (media.IdReporte <= 0)
            {
                throw new ArgumentException("El ID del reporte es invalido.");
            }

            if (!ValidacionesBO.ValidarTextoRequerido(media.UrlArchivo, 5, 255))
            {
                throw new ArgumentException("La URL del archivo es requerida.");
            }

            if (!ValidacionesBO.ValidarTextoRequerido(media.TipoArchivo, 2, 20))
            {
                throw new ArgumentException("El tipo de archivo es requerido.");
            }

            media.UrlArchivo = ValidacionesBO.LimpiarTexto(media.UrlArchivo);
            media.TipoArchivo = ValidacionesBO.LimpiarTexto(media.TipoArchivo);
        }
    }
}
