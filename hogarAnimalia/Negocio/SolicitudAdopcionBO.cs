using System;
using System.Collections.Generic;
using hogarAnimalia.Datos;

namespace hogarAnimalia.Negocio
{
    /// <summary>
    /// Capa de Negocio - Logica de negocio para SolicitudAdopcion
    /// </summary>
    public class SolicitudAdopcionBO
    {
        private SolicitudAdopcionDAO dao = new SolicitudAdopcionDAO();
        private MascotaDAO mascotaDAO = new MascotaDAO();
        private UsuarioDAO usuarioDAO = new UsuarioDAO();

        public SolicitudAdopcion BuscarPorId(int idSolicitud)
        {
            if (idSolicitud <= 0)
            {
                throw new ArgumentException("El ID de la solicitud es invalido.");
            }

            return dao.BuscarPorId(idSolicitud);
        }

        public List<SolicitudAdopcion> ListarTodos()
        {
            return dao.ListarTodos();
        }

        public List<SolicitudAdopcion> ListarPorMascota(int idMascota)
        {
            if (idMascota <= 0)
            {
                throw new ArgumentException("El ID de la mascota es invalido.");
            }

            return dao.ListarPorMascota(idMascota);
        }

        public List<SolicitudAdopcion> ListarPorUsuario(int idUsuario)
        {
            if (idUsuario <= 0)
            {
                throw new ArgumentException("El ID del usuario es invalido.");
            }

            return dao.ListarPorUsuario(idUsuario);
        }

        public int CrearSolicitud(SolicitudAdopcion solicitud)
        {
            ValidarSolicitud(solicitud);

            var mascota = mascotaDAO.BuscarPorId(solicitud.IdMascota);
            if (mascota == null)
            {
                throw new ArgumentException("La mascota no existe.");
            }

            var usuario = usuarioDAO.BuscarPorId(solicitud.IdUsuario);
            if (usuario == null)
            {
                throw new ArgumentException("El usuario no existe.");
            }

            if (string.IsNullOrWhiteSpace(solicitud.EstadoSolicitud))
            {
                solicitud.EstadoSolicitud = "Pendiente";
            }

            if (!solicitud.FechaSolicitud.HasValue)
            {
                solicitud.FechaSolicitud = DateTime.Now;
            }

            return dao.CrearSolicitud(solicitud);
        }

        public void ActualizarSolicitud(SolicitudAdopcion solicitud)
        {
            if (solicitud == null)
            {
                throw new ArgumentNullException(nameof(solicitud), "La solicitud no puede ser nula.");
            }

            if (solicitud.IdSolicitud <= 0)
            {
                throw new ArgumentException("El ID de la solicitud es invalido.");
            }

            var existente = dao.BuscarPorId(solicitud.IdSolicitud);
            if (existente == null)
            {
                throw new Exception("La solicitud no existe.");
            }

            ValidarSolicitud(solicitud);

            var mascota = mascotaDAO.BuscarPorId(solicitud.IdMascota);
            if (mascota == null)
            {
                throw new ArgumentException("La mascota no existe.");
            }

            var usuario = usuarioDAO.BuscarPorId(solicitud.IdUsuario);
            if (usuario == null)
            {
                throw new ArgumentException("El usuario no existe.");
            }

            dao.ActualizarSolicitud(solicitud);
        }

        public void EliminarSolicitud(int idSolicitud)
        {
            if (idSolicitud <= 0)
            {
                throw new ArgumentException("El ID de la solicitud es invalido.");
            }

            var existente = dao.BuscarPorId(idSolicitud);
            if (existente == null)
            {
                throw new Exception("La solicitud no existe.");
            }

            dao.EliminarSolicitud(idSolicitud);
        }

        private void ValidarSolicitud(SolicitudAdopcion solicitud)
        {
            if (solicitud == null)
            {
                throw new ArgumentNullException(nameof(solicitud), "La solicitud no puede ser nula.");
            }

            if (solicitud.IdMascota <= 0)
            {
                throw new ArgumentException("El ID de la mascota es invalido.");
            }

            if (solicitud.IdUsuario <= 0)
            {
                throw new ArgumentException("El ID del usuario es invalido.");
            }

            if (!string.IsNullOrWhiteSpace(solicitud.EstadoSolicitud) &&
                !ValidacionesBO.ValidarTextoRequerido(solicitud.EstadoSolicitud, 1, 30))
            {
                throw new ArgumentException("El estado de la solicitud es invalido.");
            }

            solicitud.EstadoSolicitud = ValidacionesBO.LimpiarTexto(solicitud.EstadoSolicitud);
        }
    }
}
