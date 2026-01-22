using System;
using System.Collections.Generic;
using hogarAnimalia.Datos;

namespace hogarAnimalia.Negocio
{
    /// <summary>
    /// Capa de Negocio - Logica de negocio para AdopcionFinal
    /// </summary>
    public class AdopcionFinalBO
    {
        private AdopcionFinalDAO dao = new AdopcionFinalDAO();
        private SolicitudAdopcionDAO solicitudDAO = new SolicitudAdopcionDAO();

        public AdopcionFinal BuscarPorId(int idAdopcion)
        {
            if (idAdopcion <= 0)
            {
                throw new ArgumentException("El ID de la adopcion es invalido.");
            }

            return dao.BuscarPorId(idAdopcion);
        }

        public AdopcionFinal BuscarPorSolicitud(int idSolicitud)
        {
            if (idSolicitud <= 0)
            {
                throw new ArgumentException("El ID de la solicitud es invalido.");
            }

            return dao.BuscarPorSolicitud(idSolicitud);
        }

        public List<AdopcionFinal> ListarTodos()
        {
            return dao.ListarTodos();
        }

        public int CrearAdopcion(AdopcionFinal adopcion)
        {
            ValidarAdopcion(adopcion);

            var solicitud = solicitudDAO.BuscarPorId(adopcion.IdSolicitud);
            if (solicitud == null)
            {
                throw new ArgumentException("La solicitud no existe.");
            }

            var existente = dao.BuscarPorSolicitud(adopcion.IdSolicitud);
            if (existente != null)
            {
                throw new Exception("La solicitud ya tiene una adopcion final.");
            }

            if (!adopcion.FechaDecision.HasValue)
            {
                adopcion.FechaDecision = DateTime.Now;
            }

            return dao.CrearAdopcion(adopcion);
        }

        public void ActualizarAdopcion(AdopcionFinal adopcion)
        {
            if (adopcion == null)
            {
                throw new ArgumentNullException(nameof(adopcion), "La adopcion no puede ser nula.");
            }

            if (adopcion.IdAdopcion <= 0)
            {
                throw new ArgumentException("El ID de la adopcion es invalido.");
            }

            var existente = dao.BuscarPorId(adopcion.IdAdopcion);
            if (existente == null)
            {
                throw new Exception("La adopcion no existe.");
            }

            ValidarAdopcion(adopcion);

            var solicitud = solicitudDAO.BuscarPorId(adopcion.IdSolicitud);
            if (solicitud == null)
            {
                throw new ArgumentException("La solicitud no existe.");
            }

            dao.ActualizarAdopcion(adopcion);
        }

        public void EliminarAdopcion(int idAdopcion)
        {
            if (idAdopcion <= 0)
            {
                throw new ArgumentException("El ID de la adopcion es invalido.");
            }

            var existente = dao.BuscarPorId(idAdopcion);
            if (existente == null)
            {
                throw new Exception("La adopcion no existe.");
            }

            dao.EliminarAdopcion(idAdopcion);
        }

        private void ValidarAdopcion(AdopcionFinal adopcion)
        {
            if (adopcion == null)
            {
                throw new ArgumentNullException(nameof(adopcion), "La adopcion no puede ser nula.");
            }

            if (adopcion.IdSolicitud <= 0)
            {
                throw new ArgumentException("El ID de la solicitud es invalido.");
            }

            if (!string.IsNullOrWhiteSpace(adopcion.ResultadoFinal) &&
                !ValidacionesBO.ValidarTextoRequerido(adopcion.ResultadoFinal, 1, 20))
            {
                throw new ArgumentException("El resultado final es invalido.");
            }

            if (!string.IsNullOrWhiteSpace(adopcion.MotivoDecision) &&
                !ValidacionesBO.ValidarTextoRequerido(adopcion.MotivoDecision, 1, 255))
            {
                throw new ArgumentException("El motivo de la decision es invalido.");
            }

            if (!string.IsNullOrWhiteSpace(adopcion.UrlActaEntrega) &&
                !ValidacionesBO.ValidarTextoRequerido(adopcion.UrlActaEntrega, 5, 255))
            {
                throw new ArgumentException("La URL del acta es invalida.");
            }

            if (adopcion.FechaEntrega.HasValue &&
                adopcion.FechaDecision.HasValue &&
                adopcion.FechaEntrega.Value < adopcion.FechaDecision.Value)
            {
                throw new ArgumentException("La fecha de entrega no puede ser anterior a la fecha de decision.");
            }

            adopcion.ResultadoFinal = ValidacionesBO.LimpiarTexto(adopcion.ResultadoFinal);
            adopcion.MotivoDecision = ValidacionesBO.LimpiarTexto(adopcion.MotivoDecision);
            adopcion.UrlActaEntrega = ValidacionesBO.LimpiarTexto(adopcion.UrlActaEntrega);
        }
    }
}
