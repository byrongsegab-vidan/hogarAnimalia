using System;
using System.Collections.Generic;
using hogarAnimalia.Datos;

namespace hogarAnimalia.Negocio
{
    /// <summary>
    /// Capa de Negocio - Logica de negocio para AgendaSanitaria
    /// </summary>
    public class AgendaSanitariaBO
    {
        private AgendaSanitariaDAO dao = new AgendaSanitariaDAO();
        private MascotaDAO mascotaDAO = new MascotaDAO();

        public AgendaSanitaria BuscarPorId(int idAgenda)
        {
            if (idAgenda <= 0)
            {
                throw new ArgumentException("El ID de la agenda es invalido.");
            }

            return dao.BuscarPorId(idAgenda);
        }

        public List<AgendaSanitaria> ListarPorMascota(int idMascota)
        {
            if (idMascota <= 0)
            {
                throw new ArgumentException("El ID de la mascota es invalido.");
            }

            return dao.ListarPorMascota(idMascota);
        }

        public List<AgendaSanitaria> ListarTodos()
        {
            return dao.ListarTodos();
        }

        public int CrearAgendaSanitaria(AgendaSanitaria agenda)
        {
            ValidarAgendaSanitaria(agenda);

            var mascota = mascotaDAO.BuscarPorId(agenda.IdMascota);
            if (mascota == null)
            {
                throw new ArgumentException("La mascota no existe.");
            }

            return dao.CrearAgendaSanitaria(agenda);
        }

        public void ActualizarAgendaSanitaria(AgendaSanitaria agenda)
        {
            if (agenda == null)
            {
                throw new ArgumentNullException(nameof(agenda), "La agenda no puede ser nula.");
            }

            if (agenda.IdAgenda <= 0)
            {
                throw new ArgumentException("El ID de la agenda es invalido.");
            }

            var existente = dao.BuscarPorId(agenda.IdAgenda);
            if (existente == null)
            {
                throw new Exception("La agenda no existe.");
            }

            ValidarAgendaSanitaria(agenda);

            var mascota = mascotaDAO.BuscarPorId(agenda.IdMascota);
            if (mascota == null)
            {
                throw new ArgumentException("La mascota no existe.");
            }

            dao.ActualizarAgendaSanitaria(agenda);
        }

        public void EliminarAgendaSanitaria(int idAgenda)
        {
            if (idAgenda <= 0)
            {
                throw new ArgumentException("El ID de la agenda es invalido.");
            }

            var existente = dao.BuscarPorId(idAgenda);
            if (existente == null)
            {
                throw new Exception("La agenda no existe.");
            }

            dao.EliminarAgendaSanitaria(idAgenda);
        }

        private void ValidarAgendaSanitaria(AgendaSanitaria agenda)
        {
            if (agenda == null)
            {
                throw new ArgumentNullException(nameof(agenda), "La agenda no puede ser nula.");
            }

            if (agenda.IdMascota <= 0)
            {
                throw new ArgumentException("El ID de la mascota es invalido.");
            }

            if (!ValidacionesBO.ValidarTextoRequerido(agenda.TipoProcedimiento, 2, 50))
            {
                throw new ArgumentException("El tipo de procedimiento es requerido (2-50).");
            }

            if (!string.IsNullOrWhiteSpace(agenda.Estado) &&
                !ValidacionesBO.ValidarTextoRequerido(agenda.Estado, 1, 20))
            {
                throw new ArgumentException("El estado es invalido.");
            }

            agenda.TipoProcedimiento = ValidacionesBO.LimpiarTexto(agenda.TipoProcedimiento);
            agenda.Estado = ValidacionesBO.LimpiarTexto(agenda.Estado);
        }
    }
}
