using System;
using System.Collections.Generic;
using hogarAnimalia.Datos;

namespace hogarAnimalia.Negocio
{
    /// <summary>
    /// Capa de Negocio - Logica de negocio para MascotaMultimedia
    /// </summary>
    public class MascotaMultimediaBO
    {
        private MascotaMultimediaDAO dao = new MascotaMultimediaDAO();
        private MascotaDAO mascotaDAO = new MascotaDAO();

        public MascotaMultimedia BuscarPorId(int idMedia)
        {
            if (idMedia <= 0)
            {
                throw new ArgumentException("El ID del archivo es invalido.");
            }

            return dao.BuscarPorId(idMedia);
        }

        public List<MascotaMultimedia> ListarPorMascota(int idMascota)
        {
            if (idMascota <= 0)
            {
                throw new ArgumentException("El ID de la mascota es invalido.");
            }

            return dao.ListarPorMascota(idMascota);
        }

        public List<MascotaMultimedia> ListarTodos()
        {
            return dao.ListarTodos();
        }

        public int CrearMascotaMultimedia(MascotaMultimedia media)
        {
            ValidarMascotaMultimedia(media);

            var mascota = mascotaDAO.BuscarPorId(media.IdMascota);
            if (mascota == null)
            {
                throw new ArgumentException("La mascota no existe.");
            }

            if (!media.FechaSubida.HasValue)
            {
                media.FechaSubida = DateTime.Now;
            }

            return dao.CrearMascotaMultimedia(media);
        }

        public void ActualizarMascotaMultimedia(MascotaMultimedia media)
        {
            if (media == null)
            {
                throw new ArgumentNullException(nameof(media), "El archivo no puede ser nulo.");
            }

            if (media.IdMedia <= 0)
            {
                throw new ArgumentException("El ID del archivo es invalido.");
            }

            var existente = dao.BuscarPorId(media.IdMedia);
            if (existente == null)
            {
                throw new Exception("El archivo no existe.");
            }

            ValidarMascotaMultimedia(media);

            var mascota = mascotaDAO.BuscarPorId(media.IdMascota);
            if (mascota == null)
            {
                throw new ArgumentException("La mascota no existe.");
            }

            dao.ActualizarMascotaMultimedia(media);
        }

        public void EliminarMascotaMultimedia(int idMedia)
        {
            if (idMedia <= 0)
            {
                throw new ArgumentException("El ID del archivo es invalido.");
            }

            var existente = dao.BuscarPorId(idMedia);
            if (existente == null)
            {
                throw new Exception("El archivo no existe.");
            }

            dao.EliminarMascotaMultimedia(idMedia);
        }

        private void ValidarMascotaMultimedia(MascotaMultimedia media)
        {
            if (media == null)
            {
                throw new ArgumentNullException(nameof(media), "El archivo no puede ser nulo.");
            }

            if (media.IdMascota <= 0)
            {
                throw new ArgumentException("El ID de la mascota es invalido.");
            }

            if (!ValidacionesBO.ValidarTextoRequerido(media.UrlArchivo, 5, 255))
            {
                throw new ArgumentException("La URL del archivo es requerida.");
            }

            if (!ValidacionesBO.ValidarTextoRequerido(media.TipoArchivo, 2, 20))
            {
                throw new ArgumentException("El tipo de archivo es requerido.");
            }

            if (!string.IsNullOrWhiteSpace(media.Formato) &&
                !ValidacionesBO.ValidarTextoRequerido(media.Formato, 1, 10))
            {
                throw new ArgumentException("El formato es invalido.");
            }

            media.UrlArchivo = ValidacionesBO.LimpiarTexto(media.UrlArchivo);
            media.TipoArchivo = ValidacionesBO.LimpiarTexto(media.TipoArchivo);
            media.Formato = ValidacionesBO.LimpiarTexto(media.Formato);
        }
    }
}
