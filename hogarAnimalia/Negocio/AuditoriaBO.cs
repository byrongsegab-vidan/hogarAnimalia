using System;
using System.Collections.Generic;
using hogarAnimalia.Datos;

namespace hogarAnimalia.Negocio
{
    /// <summary>
    /// Capa de Negocio - Logica de negocio para Auditoria
    /// </summary>
    public class AuditoriaBO
    {
        private AuditoriaDAO dao = new AuditoriaDAO();
        private UsuarioDAO usuarioDAO = new UsuarioDAO();

        public Auditoria BuscarPorId(int idAuditoria)
        {
            if (idAuditoria <= 0)
            {
                throw new ArgumentException("El ID de la auditoria es invalido.");
            }

            return dao.BuscarPorId(idAuditoria);
        }

        public List<Auditoria> ListarTodos()
        {
            return dao.ListarTodos();
        }

        public List<Auditoria> ListarPorUsuario(int idUsuario)
        {
            if (idUsuario <= 0)
            {
                throw new ArgumentException("El ID del usuario es invalido.");
            }

            return dao.ListarPorUsuario(idUsuario);
        }

        public int CrearAuditoria(Auditoria auditoria)
        {
            ValidarAuditoria(auditoria);

            if (auditoria.IdUsuario.HasValue)
            {
                var usuario = usuarioDAO.BuscarPorId(auditoria.IdUsuario.Value);
                if (usuario == null)
                {
                    throw new ArgumentException("El usuario no existe.");
                }
            }

            if (!auditoria.Fecha.HasValue)
            {
                auditoria.Fecha = DateTime.Now;
            }

            return dao.CrearAuditoria(auditoria);
        }

        public void ActualizarAuditoria(Auditoria auditoria)
        {
            if (auditoria == null)
            {
                throw new ArgumentNullException(nameof(auditoria), "La auditoria no puede ser nula.");
            }

            if (auditoria.IdAuditoria <= 0)
            {
                throw new ArgumentException("El ID de la auditoria es invalido.");
            }

            var existente = dao.BuscarPorId(auditoria.IdAuditoria);
            if (existente == null)
            {
                throw new Exception("La auditoria no existe.");
            }

            ValidarAuditoria(auditoria);

            if (auditoria.IdUsuario.HasValue)
            {
                var usuario = usuarioDAO.BuscarPorId(auditoria.IdUsuario.Value);
                if (usuario == null)
                {
                    throw new ArgumentException("El usuario no existe.");
                }
            }

            dao.ActualizarAuditoria(auditoria);
        }

        public void EliminarAuditoria(int idAuditoria)
        {
            if (idAuditoria <= 0)
            {
                throw new ArgumentException("El ID de la auditoria es invalido.");
            }

            var existente = dao.BuscarPorId(idAuditoria);
            if (existente == null)
            {
                throw new Exception("La auditoria no existe.");
            }

            dao.EliminarAuditoria(idAuditoria);
        }

        private void ValidarAuditoria(Auditoria auditoria)
        {
            if (auditoria == null)
            {
                throw new ArgumentNullException(nameof(auditoria), "La auditoria no puede ser nula.");
            }

            if (!ValidacionesBO.ValidarTextoRequerido(auditoria.Accion, 2, 100))
            {
                throw new ArgumentException("La accion es requerida.");
            }

            if (!ValidacionesBO.ValidarTextoRequerido(auditoria.TablaAfectada, 1, 50))
            {
                throw new ArgumentException("La tabla afectada es requerida.");
            }

            if (!string.IsNullOrWhiteSpace(auditoria.IpOrigen) &&
                !ValidacionesBO.ValidarTextoRequerido(auditoria.IpOrigen, 1, 50))
            {
                throw new ArgumentException("La IP de origen es invalida.");
            }

            auditoria.Accion = ValidacionesBO.LimpiarTexto(auditoria.Accion);
            auditoria.TablaAfectada = ValidacionesBO.LimpiarTexto(auditoria.TablaAfectada);
            auditoria.IpOrigen = ValidacionesBO.LimpiarTexto(auditoria.IpOrigen);
            auditoria.DatosAnteriores = ValidacionesBO.LimpiarTexto(auditoria.DatosAnteriores);
            auditoria.DatosNuevos = ValidacionesBO.LimpiarTexto(auditoria.DatosNuevos);
        }
    }
}
