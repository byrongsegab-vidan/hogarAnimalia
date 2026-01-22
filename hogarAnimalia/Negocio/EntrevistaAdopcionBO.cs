using System;
using System.Collections.Generic;
using hogarAnimalia.Datos;

namespace hogarAnimalia.Negocio
{
    /// <summary>
    /// Capa de Negocio - Logica de negocio para EntrevistaAdopcion
    /// </summary>
    public class EntrevistaAdopcionBO
    {
        private EntrevistaAdopcionDAO dao = new EntrevistaAdopcionDAO();
        private SolicitudAdopcionDAO solicitudDAO = new SolicitudAdopcionDAO();

        public EntrevistaAdopcion BuscarPorId(int idEntrevista)
        {
            if (idEntrevista <= 0)
            {
                throw new ArgumentException("El ID de la entrevista es invalido.");
            }

            return dao.BuscarPorId(idEntrevista);
        }

        public List<EntrevistaAdopcion> ListarPorSolicitud(int idSolicitud)
        {
            if (idSolicitud <= 0)
            {
                throw new ArgumentException("El ID de la solicitud es invalido.");
            }

            return dao.ListarPorSolicitud(idSolicitud);
        }

        public List<EntrevistaAdopcion> ListarTodos()
        {
            return dao.ListarTodos();
        }

        public int CrearEntrevista(EntrevistaAdopcion entrevista)
        {
            ValidarEntrevista(entrevista);

            var solicitud = solicitudDAO.BuscarPorId(entrevista.IdSolicitud);
            if (solicitud == null)
            {
                throw new ArgumentException("La solicitud no existe.");
            }

            if (!entrevista.Fecha.HasValue)
            {
                entrevista.Fecha = DateTime.Now;
            }

            return dao.CrearEntrevista(entrevista);
        }

        public void ActualizarEntrevista(EntrevistaAdopcion entrevista)
        {
            if (entrevista == null)
            {
                throw new ArgumentNullException(nameof(entrevista), "La entrevista no puede ser nula.");
            }

            if (entrevista.IdEntrevista <= 0)
            {
                throw new ArgumentException("El ID de la entrevista es invalido.");
            }

            var existente = dao.BuscarPorId(entrevista.IdEntrevista);
            if (existente == null)
            {
                throw new Exception("La entrevista no existe.");
            }

            ValidarEntrevista(entrevista);

            var solicitud = solicitudDAO.BuscarPorId(entrevista.IdSolicitud);
            if (solicitud == null)
            {
                throw new ArgumentException("La solicitud no existe.");
            }

            dao.ActualizarEntrevista(entrevista);
        }

        public void EliminarEntrevista(int idEntrevista)
        {
            if (idEntrevista <= 0)
            {
                throw new ArgumentException("El ID de la entrevista es invalido.");
            }

            var existente = dao.BuscarPorId(idEntrevista);
            if (existente == null)
            {
                throw new Exception("La entrevista no existe.");
            }

            dao.EliminarEntrevista(idEntrevista);
        }

        private void ValidarEntrevista(EntrevistaAdopcion entrevista)
        {
            if (entrevista == null)
            {
                throw new ArgumentNullException(nameof(entrevista), "La entrevista no puede ser nula.");
            }

            if (entrevista.IdSolicitud <= 0)
            {
                throw new ArgumentException("El ID de la solicitud es invalido.");
            }

            if (!string.IsNullOrWhiteSpace(entrevista.ResultadoEntrevista) &&
                !ValidacionesBO.ValidarTextoRequerido(entrevista.ResultadoEntrevista, 1, 20))
            {
                throw new ArgumentException("El resultado de la entrevista es invalido.");
            }

            entrevista.ObservacionesEtologo = ValidacionesBO.LimpiarTexto(entrevista.ObservacionesEtologo);
            entrevista.ResultadoEntrevista = ValidacionesBO.LimpiarTexto(entrevista.ResultadoEntrevista);
        }
    }
}
