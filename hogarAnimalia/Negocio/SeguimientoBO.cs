using System;
using System.Collections.Generic;
using hogarAnimalia.Datos;

namespace hogarAnimalia.Negocio
{
    /// <summary>
    /// Capa de Negocio - Logica de negocio para Seguimiento
    /// </summary>
    public class SeguimientoBO
    {
        private SeguimientoDAO dao = new SeguimientoDAO();
        private AdopcionFinalDAO adopcionDAO = new AdopcionFinalDAO();

        public Seguimiento BuscarPorId(int idSeguimiento)
        {
            if (idSeguimiento <= 0)
            {
                throw new ArgumentException("El ID del seguimiento es invalido.");
            }

            return dao.BuscarPorId(idSeguimiento);
        }

        public List<Seguimiento> ListarPorAdopcion(int idAdopcion)
        {
            if (idAdopcion <= 0)
            {
                throw new ArgumentException("El ID de la adopcion es invalido.");
            }

            return dao.ListarPorAdopcion(idAdopcion);
        }

        public List<Seguimiento> ListarTodos()
        {
            return dao.ListarTodos();
        }

        public int CrearSeguimiento(Seguimiento seguimiento)
        {
            ValidarSeguimiento(seguimiento);

            var adopcion = adopcionDAO.BuscarPorId(seguimiento.IdAdopcion);
            if (adopcion == null)
            {
                throw new ArgumentException("La adopcion no existe.");
            }

            return dao.CrearSeguimiento(seguimiento);
        }

        public void ActualizarSeguimiento(Seguimiento seguimiento)
        {
            if (seguimiento == null)
            {
                throw new ArgumentNullException(nameof(seguimiento), "El seguimiento no puede ser nulo.");
            }

            if (seguimiento.IdSeguimiento <= 0)
            {
                throw new ArgumentException("El ID del seguimiento es invalido.");
            }

            var existente = dao.BuscarPorId(seguimiento.IdSeguimiento);
            if (existente == null)
            {
                throw new Exception("El seguimiento no existe.");
            }

            ValidarSeguimiento(seguimiento);

            var adopcion = adopcionDAO.BuscarPorId(seguimiento.IdAdopcion);
            if (adopcion == null)
            {
                throw new ArgumentException("La adopcion no existe.");
            }

            dao.ActualizarSeguimiento(seguimiento);
        }

        public void EliminarSeguimiento(int idSeguimiento)
        {
            if (idSeguimiento <= 0)
            {
                throw new ArgumentException("El ID del seguimiento es invalido.");
            }

            var existente = dao.BuscarPorId(idSeguimiento);
            if (existente == null)
            {
                throw new Exception("El seguimiento no existe.");
            }

            dao.EliminarSeguimiento(idSeguimiento);
        }

        private void ValidarSeguimiento(Seguimiento seguimiento)
        {
            if (seguimiento == null)
            {
                throw new ArgumentNullException(nameof(seguimiento), "El seguimiento no puede ser nulo.");
            }

            if (seguimiento.IdAdopcion <= 0)
            {
                throw new ArgumentException("El ID de la adopcion es invalido.");
            }

            if (!string.IsNullOrWhiteSpace(seguimiento.TipoSeguimiento) &&
                !ValidacionesBO.ValidarTextoRequerido(seguimiento.TipoSeguimiento, 1, 50))
            {
                throw new ArgumentException("El tipo de seguimiento es invalido.");
            }

            if (!string.IsNullOrWhiteSpace(seguimiento.EstadoCondicion) &&
                !ValidacionesBO.ValidarTextoRequerido(seguimiento.EstadoCondicion, 1, 50))
            {
                throw new ArgumentException("El estado de condicion es invalido.");
            }

            if (seguimiento.FechaRealizada.HasValue &&
                seguimiento.FechaProgramada.HasValue &&
                seguimiento.FechaRealizada.Value.Date < seguimiento.FechaProgramada.Value.Date)
            {
                throw new ArgumentException("La fecha realizada no puede ser anterior a la programada.");
            }

            seguimiento.TipoSeguimiento = ValidacionesBO.LimpiarTexto(seguimiento.TipoSeguimiento);
            seguimiento.ObservacionTutor = ValidacionesBO.LimpiarTexto(seguimiento.ObservacionTutor);
            seguimiento.ObservacionInspector = ValidacionesBO.LimpiarTexto(seguimiento.ObservacionInspector);
            seguimiento.EstadoCondicion = ValidacionesBO.LimpiarTexto(seguimiento.EstadoCondicion);
        }
    }
}
