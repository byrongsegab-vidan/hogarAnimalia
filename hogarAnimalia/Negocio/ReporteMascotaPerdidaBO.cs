using System;
using System.Collections.Generic;
using hogarAnimalia.Datos;

namespace hogarAnimalia.Negocio
{
    /// <summary>
    /// Capa de Negocio - Logica de negocio para ReporteMascotaPerdida
    /// </summary>
    public class ReporteMascotaPerdidaBO
    {
        private ReporteMascotaPerdidaDAO dao = new ReporteMascotaPerdidaDAO();
        private MascotaDAO mascotaDAO = new MascotaDAO();
        private UsuarioDAO usuarioDAO = new UsuarioDAO();

        public ReporteMascotaPerdida BuscarPorId(int idReporte)
        {
            if (idReporte <= 0)
            {
                throw new ArgumentException("El ID del reporte es invalido.");
            }

            return dao.BuscarPorId(idReporte);
        }

        public List<ReporteMascotaPerdida> ListarTodos()
        {
            return dao.ListarTodos();
        }

        public List<ReporteMascotaPerdida> ListarPorMascota(int idMascota)
        {
            if (idMascota <= 0)
            {
                throw new ArgumentException("El ID de la mascota es invalido.");
            }

            return dao.ListarPorMascota(idMascota);
        }

        public List<ReporteMascotaPerdida> ListarPorUsuario(int idUsuario)
        {
            if (idUsuario <= 0)
            {
                throw new ArgumentException("El ID del usuario es invalido.");
            }

            return dao.ListarPorUsuario(idUsuario);
        }

        public int CrearReporte(ReporteMascotaPerdida reporte)
        {
            ValidarReporte(reporte);

            if (reporte.IdMascota.HasValue)
            {
                var mascota = mascotaDAO.BuscarPorId(reporte.IdMascota.Value);
                if (mascota == null)
                {
                    throw new ArgumentException("La mascota no existe.");
                }
            }

            if (reporte.IdUsuario.HasValue)
            {
                var usuario = usuarioDAO.BuscarPorId(reporte.IdUsuario.Value);
                if (usuario == null)
                {
                    throw new ArgumentException("El usuario no existe.");
                }
            }

            if (string.IsNullOrWhiteSpace(reporte.EstadoReporte))
            {
                reporte.EstadoReporte = "Pendiente";
            }

            if (!reporte.FechaReporte.HasValue)
            {
                reporte.FechaReporte = DateTime.Now;
            }

            return dao.CrearReporte(reporte);
        }

        public void ActualizarReporte(ReporteMascotaPerdida reporte)
        {
            if (reporte == null)
            {
                throw new ArgumentNullException(nameof(reporte), "El reporte no puede ser nulo.");
            }

            if (reporte.IdReporte <= 0)
            {
                throw new ArgumentException("El ID del reporte es invalido.");
            }

            var existente = dao.BuscarPorId(reporte.IdReporte);
            if (existente == null)
            {
                throw new Exception("El reporte no existe.");
            }

            ValidarReporte(reporte);

            if (reporte.IdMascota.HasValue)
            {
                var mascota = mascotaDAO.BuscarPorId(reporte.IdMascota.Value);
                if (mascota == null)
                {
                    throw new ArgumentException("La mascota no existe.");
                }
            }

            if (reporte.IdUsuario.HasValue)
            {
                var usuario = usuarioDAO.BuscarPorId(reporte.IdUsuario.Value);
                if (usuario == null)
                {
                    throw new ArgumentException("El usuario no existe.");
                }
            }

            dao.ActualizarReporte(reporte);
        }

        public void EliminarReporte(int idReporte)
        {
            if (idReporte <= 0)
            {
                throw new ArgumentException("El ID del reporte es invalido.");
            }

            var existente = dao.BuscarPorId(idReporte);
            if (existente == null)
            {
                throw new Exception("El reporte no existe.");
            }

            dao.EliminarReporte(idReporte);
        }

        private void ValidarReporte(ReporteMascotaPerdida reporte)
        {
            if (reporte == null)
            {
                throw new ArgumentNullException(nameof(reporte), "El reporte no puede ser nulo.");
            }

            if (!ValidacionesBO.ValidarTextoRequerido(reporte.NombreContacto, 2, 100))
            {
                throw new ArgumentException("El nombre de contacto es requerido.");
            }

            if (!ValidacionesBO.ValidarTelefono(reporte.TelefonoContacto))
            {
                throw new ArgumentException("El telefono de contacto es invalido.");
            }

            if (!ValidacionesBO.ValidarEmail(reporte.CorreoContacto))
            {
                throw new ArgumentException("El correo de contacto es invalido.");
            }

            if (!ValidacionesBO.ValidarTextoRequerido(reporte.NombreMascota, 2, 50))
            {
                throw new ArgumentException("El nombre de la mascota es requerido.");
            }

            if (!string.IsNullOrWhiteSpace(reporte.DescripcionHechos) &&
                !ValidacionesBO.ValidarTextoRequerido(reporte.DescripcionHechos, 1, 255))
            {
                throw new ArgumentException("La descripcion es invalida.");
            }

            if (reporte.FechaPerdida.HasValue &&
                reporte.FechaPerdida.Value.Date > DateTime.Now.Date)
            {
                throw new ArgumentException("La fecha de perdida no puede ser futura.");
            }

            if (!string.IsNullOrWhiteSpace(reporte.EstadoReporte) &&
                !ValidacionesBO.ValidarTextoRequerido(reporte.EstadoReporte, 1, 30))
            {
                throw new ArgumentException("El estado del reporte es invalido.");
            }

            reporte.NombreContacto = ValidacionesBO.LimpiarTexto(reporte.NombreContacto);
            reporte.TelefonoContacto = ValidacionesBO.LimpiarTexto(reporte.TelefonoContacto);
            reporte.CorreoContacto = ValidacionesBO.LimpiarTexto(reporte.CorreoContacto);
            reporte.NombreMascota = ValidacionesBO.LimpiarTexto(reporte.NombreMascota);
            reporte.DescripcionHechos = ValidacionesBO.LimpiarTexto(reporte.DescripcionHechos);
            reporte.SectorPerdida = ValidacionesBO.LimpiarTexto(reporte.SectorPerdida);
            reporte.CallePrincipalPerdida = ValidacionesBO.LimpiarTexto(reporte.CallePrincipalPerdida);
            reporte.CalleSecundariaPerdida = ValidacionesBO.LimpiarTexto(reporte.CalleSecundariaPerdida);
            reporte.ReferenciaPerdida = ValidacionesBO.LimpiarTexto(reporte.ReferenciaPerdida);
            reporte.EstadoReporte = ValidacionesBO.LimpiarTexto(reporte.EstadoReporte);
        }
    }
}
