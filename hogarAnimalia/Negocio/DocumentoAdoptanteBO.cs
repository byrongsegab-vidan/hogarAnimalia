using System;
using System.Collections.Generic;
using hogarAnimalia.Datos;

namespace hogarAnimalia.Negocio
{
    /// <summary>
    /// Capa de Negocio - Logica de negocio para DocumentoAdoptante
    /// </summary>
    public class DocumentoAdoptanteBO
    {
        private DocumentoAdoptanteDAO dao = new DocumentoAdoptanteDAO();
        private UsuarioDAO usuarioDAO = new UsuarioDAO();

        public DocumentoAdoptante BuscarPorId(int idDocumento)
        {
            if (idDocumento <= 0)
            {
                throw new ArgumentException("El ID del documento es invalido.");
            }

            return dao.BuscarPorId(idDocumento);
        }

        public List<DocumentoAdoptante> ListarPorUsuario(int idUsuario)
        {
            if (idUsuario <= 0)
            {
                throw new ArgumentException("El ID del usuario es invalido.");
            }

            return dao.ListarPorUsuario(idUsuario);
        }

        public List<DocumentoAdoptante> ListarTodos()
        {
            return dao.ListarTodos();
        }

        public int CrearDocumento(DocumentoAdoptante documento)
        {
            ValidarDocumento(documento);

            var usuario = usuarioDAO.BuscarPorId(documento.IdUsuario);
            if (usuario == null)
            {
                throw new ArgumentException("El usuario no existe.");
            }

            if (string.IsNullOrWhiteSpace(documento.EstadoValidacion))
            {
                documento.EstadoValidacion = "Pendiente";
            }

            if (!documento.FechaSubida.HasValue)
            {
                documento.FechaSubida = DateTime.Now;
            }

            return dao.CrearDocumento(documento);
        }

        public void ActualizarDocumento(DocumentoAdoptante documento)
        {
            if (documento == null)
            {
                throw new ArgumentNullException(nameof(documento), "El documento no puede ser nulo.");
            }

            if (documento.IdDocumento <= 0)
            {
                throw new ArgumentException("El ID del documento es invalido.");
            }

            var existente = dao.BuscarPorId(documento.IdDocumento);
            if (existente == null)
            {
                throw new Exception("El documento no existe.");
            }

            ValidarDocumento(documento);

            var usuario = usuarioDAO.BuscarPorId(documento.IdUsuario);
            if (usuario == null)
            {
                throw new ArgumentException("El usuario no existe.");
            }

            dao.ActualizarDocumento(documento);
        }

        public void EliminarDocumento(int idDocumento)
        {
            if (idDocumento <= 0)
            {
                throw new ArgumentException("El ID del documento es invalido.");
            }

            var existente = dao.BuscarPorId(idDocumento);
            if (existente == null)
            {
                throw new Exception("El documento no existe.");
            }

            dao.EliminarDocumento(idDocumento);
        }

        private void ValidarDocumento(DocumentoAdoptante documento)
        {
            if (documento == null)
            {
                throw new ArgumentNullException(nameof(documento), "El documento no puede ser nulo.");
            }

            if (documento.IdUsuario <= 0)
            {
                throw new ArgumentException("El ID del usuario es invalido.");
            }

            if (!ValidacionesBO.ValidarTextoRequerido(documento.TipoDocumento, 1, 50))
            {
                throw new ArgumentException("El tipo de documento es requerido.");
            }

            if (!ValidacionesBO.ValidarTextoRequerido(documento.UrlDocumento, 5, 255))
            {
                throw new ArgumentException("La URL del documento es requerida.");
            }

            if (!string.IsNullOrWhiteSpace(documento.EstadoValidacion) &&
                !ValidacionesBO.ValidarTextoRequerido(documento.EstadoValidacion, 1, 20))
            {
                throw new ArgumentException("El estado de validacion es invalido.");
            }

            if (!string.IsNullOrWhiteSpace(documento.ObservacionRechazo) &&
                !ValidacionesBO.ValidarTextoRequerido(documento.ObservacionRechazo, 1, 255))
            {
                throw new ArgumentException("La observacion de rechazo es invalida.");
            }

            documento.TipoDocumento = ValidacionesBO.LimpiarTexto(documento.TipoDocumento);
            documento.UrlDocumento = ValidacionesBO.LimpiarTexto(documento.UrlDocumento);
            documento.EstadoValidacion = ValidacionesBO.LimpiarTexto(documento.EstadoValidacion);
            documento.ObservacionRechazo = ValidacionesBO.LimpiarTexto(documento.ObservacionRechazo);
        }
    }
}
