using System;
using System.Collections.Generic;
using hogarAnimalia.Datos;

namespace hogarAnimalia.Negocio
{
    /// <summary>
    /// Capa de Negocio - Logica de negocio para HistorialClinico
    /// </summary>
    public class HistorialClinicoBO
    {
        private HistorialClinicoDAO dao = new HistorialClinicoDAO();
        private MascotaDAO mascotaDAO = new MascotaDAO();

        public HistorialClinico BuscarPorId(int idHistorial)
        {
            if (idHistorial <= 0)
            {
                throw new ArgumentException("El ID del historial es invalido.");
            }

            return dao.BuscarPorId(idHistorial);
        }

        public List<HistorialClinico> ListarPorMascota(int idMascota)
        {
            if (idMascota <= 0)
            {
                throw new ArgumentException("El ID de la mascota es invalido.");
            }

            return dao.ListarPorMascota(idMascota);
        }

        public List<HistorialClinico> ListarTodos()
        {
            return dao.ListarTodos();
        }

        public int CrearHistorialClinico(HistorialClinico historial)
        {
            ValidarHistorialClinico(historial);

            var mascota = mascotaDAO.BuscarPorId(historial.IdMascota);
            if (mascota == null)
            {
                throw new ArgumentException("La mascota no existe.");
            }

            return dao.CrearHistorialClinico(historial);
        }

        public void ActualizarHistorialClinico(HistorialClinico historial)
        {
            if (historial == null)
            {
                throw new ArgumentNullException(nameof(historial), "El historial no puede ser nulo.");
            }

            if (historial.IdHistorial <= 0)
            {
                throw new ArgumentException("El ID del historial es invalido.");
            }

            var existente = dao.BuscarPorId(historial.IdHistorial);
            if (existente == null)
            {
                throw new Exception("El historial clinico no existe.");
            }

            ValidarHistorialClinico(historial);

            var mascota = mascotaDAO.BuscarPorId(historial.IdMascota);
            if (mascota == null)
            {
                throw new ArgumentException("La mascota no existe.");
            }

            dao.ActualizarHistorialClinico(historial);
        }

        public void EliminarHistorialClinico(int idHistorial)
        {
            if (idHistorial <= 0)
            {
                throw new ArgumentException("El ID del historial es invalido.");
            }

            var existente = dao.BuscarPorId(idHistorial);
            if (existente == null)
            {
                throw new Exception("El historial clinico no existe.");
            }

            dao.EliminarHistorialClinico(idHistorial);
        }

        private void ValidarHistorialClinico(HistorialClinico historial)
        {
            if (historial == null)
            {
                throw new ArgumentNullException(nameof(historial), "El historial no puede ser nulo.");
            }

            if (historial.IdMascota <= 0)
            {
                throw new ArgumentException("El ID de la mascota es invalido.");
            }

            if (!ValidacionesBO.ValidarTextoRequerido(historial.TipoEvento, 2, 50))
            {
                throw new ArgumentException("El tipo de evento es requerido (2-50).");
            }

            if (!string.IsNullOrWhiteSpace(historial.Descripcion) &&
                !ValidacionesBO.ValidarTextoRequerido(historial.Descripcion, 1, 255))
            {
                throw new ArgumentException("La descripcion es invalida.");
            }

            if (!string.IsNullOrWhiteSpace(historial.Veterinario) &&
                !ValidacionesBO.ValidarTextoRequerido(historial.Veterinario, 1, 100))
            {
                throw new ArgumentException("El veterinario es invalido.");
            }

            if (historial.FechaRealizada.HasValue && historial.FechaRealizada.Value.Date > DateTime.Now.Date)
            {
                throw new ArgumentException("La fecha realizada no puede ser futura.");
            }

            historial.TipoEvento = ValidacionesBO.LimpiarTexto(historial.TipoEvento);
            historial.Descripcion = ValidacionesBO.LimpiarTexto(historial.Descripcion);
            historial.Veterinario = ValidacionesBO.LimpiarTexto(historial.Veterinario);
        }
    }
}
