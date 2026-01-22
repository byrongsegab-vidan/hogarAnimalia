using System;
using System.Collections.Generic;
using hogarAnimalia.Datos;

namespace hogarAnimalia.Negocio
{
    /// <summary>
    /// Capa de Negocio - Logica de negocio para SeguimientoMultimedia
    /// </summary>
    public class SeguimientoMultimediaBO
    {
        private SeguimientoMultimediaDAO dao = new SeguimientoMultimediaDAO();
        private SeguimientoDAO seguimientoDAO = new SeguimientoDAO();

        public SeguimientoMultimedia BuscarPorId(int idMediaSeguimiento)
        {
            if (idMediaSeguimiento <= 0)
            {
                throw new ArgumentException("El ID del archivo es invalido.");
            }

            return dao.BuscarPorId(idMediaSeguimiento);
        }

        public List<SeguimientoMultimedia> ListarPorSeguimiento(int idSeguimiento)
        {
            if (idSeguimiento <= 0)
            {
                throw new ArgumentException("El ID del seguimiento es invalido.");
            }

            return dao.ListarPorSeguimiento(idSeguimiento);
        }

        public List<SeguimientoMultimedia> ListarTodos()
        {
            return dao.ListarTodos();
        }

        public int CrearSeguimientoMultimedia(SeguimientoMultimedia media)
        {
            ValidarSeguimientoMultimedia(media);

            var seguimiento = seguimientoDAO.BuscarPorId(media.IdSeguimiento);
            if (seguimiento == null)
            {
                throw new ArgumentException("El seguimiento no existe.");
            }

            if (!media.FechaSubida.HasValue)
            {
                media.FechaSubida = DateTime.Now;
            }

            return dao.CrearSeguimientoMultimedia(media);
        }

        public void ActualizarSeguimientoMultimedia(SeguimientoMultimedia media)
        {
            if (media == null)
            {
                throw new ArgumentNullException(nameof(media), "El archivo no puede ser nulo.");
            }

            if (media.IdMediaSeguimiento <= 0)
            {
                throw new ArgumentException("El ID del archivo es invalido.");
            }

            var existente = dao.BuscarPorId(media.IdMediaSeguimiento);
            if (existente == null)
            {
                throw new Exception("El archivo no existe.");
            }

            ValidarSeguimientoMultimedia(media);

            var seguimiento = seguimientoDAO.BuscarPorId(media.IdSeguimiento);
            if (seguimiento == null)
            {
                throw new ArgumentException("El seguimiento no existe.");
            }

            dao.ActualizarSeguimientoMultimedia(media);
        }

        public void EliminarSeguimientoMultimedia(int idMediaSeguimiento)
        {
            if (idMediaSeguimiento <= 0)
            {
                throw new ArgumentException("El ID del archivo es invalido.");
            }

            var existente = dao.BuscarPorId(idMediaSeguimiento);
            if (existente == null)
            {
                throw new Exception("El archivo no existe.");
            }

            dao.EliminarSeguimientoMultimedia(idMediaSeguimiento);
        }

        private void ValidarSeguimientoMultimedia(SeguimientoMultimedia media)
        {
            if (media == null)
            {
                throw new ArgumentNullException(nameof(media), "El archivo no puede ser nulo.");
            }

            if (media.IdSeguimiento <= 0)
            {
                throw new ArgumentException("El ID del seguimiento es invalido.");
            }

            if (!ValidacionesBO.ValidarTextoRequerido(media.UrlArchivo, 5, 255))
            {
                throw new ArgumentException("La URL del archivo es requerida.");
            }

            if (!ValidacionesBO.ValidarTextoRequerido(media.TipoArchivo, 2, 20))
            {
                throw new ArgumentException("El tipo de archivo es requerido.");
            }

            if (!ValidacionesBO.ValidarTextoRequerido(media.CargadoPor, 1, 20))
            {
                throw new ArgumentException("El campo 'cargado por' es requerido.");
            }

            media.UrlArchivo = ValidacionesBO.LimpiarTexto(media.UrlArchivo);
            media.TipoArchivo = ValidacionesBO.LimpiarTexto(media.TipoArchivo);
            media.CargadoPor = ValidacionesBO.LimpiarTexto(media.CargadoPor);
        }
    }
}
