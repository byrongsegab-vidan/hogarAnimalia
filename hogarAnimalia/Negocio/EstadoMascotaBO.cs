using System;
using System.Collections.Generic;
using System.Linq;
using hogarAnimalia.Datos;

namespace hogarAnimalia.Negocio
{
    /// <summary>
    /// Capa de Negocio - Lógica de negocio para EstadoMascota
    /// </summary>
    public class EstadoMascotaBO
    {
        private EstadoMascotaDAO dao = new EstadoMascotaDAO();

        /// <summary>
        /// Busca un estado por su ID
        /// </summary>
        public EstadoMascota BuscarPorId(int idEstado)
        {
            if (idEstado <= 0)
            {
                throw new ArgumentException("El ID del estado es inv&aacute;lido.");
            }

            return dao.BuscarPorId(idEstado);
        }

        /// <summary>
        /// Busca un estado por su nombre
        /// </summary>
        public EstadoMascota BuscarPorNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException("El nombre del estado es requerido.");
            }

            return dao.BuscarPorNombre(nombre);
        }

        /// <summary>
        /// Lista todos los estados
        /// </summary>
        public List<EstadoMascota> ListarTodos()
        {
            return dao.ListarTodos();
        }

        /// <summary>
        /// Crea un nuevo estado
        /// </summary>
        public int CrearEstadoMascota(string nombre)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException("El nombre del estado es requerido.");
            }

            // Verificar que no exista un estado con el mismo nombre
            var estadoExistente = dao.BuscarPorNombre(nombre.Trim());
            if (estadoExistente != null)
            {
                throw new Exception("Ya existe un estado con ese nombre.");
            }

            var estado = new EstadoMascota
            {
                Nombre = nombre.Trim()
            };

            return dao.CrearEstadoMascota(estado);
        }

        /// <summary>
        /// Actualiza un estado existente
        /// </summary>
        public void ActualizarEstadoMascota(EstadoMascota estado)
        {
            if (estado == null)
            {
                throw new ArgumentNullException(nameof(estado), "El estado no puede ser nulo.");
            }

            if (estado.IdEstado <= 0)
            {
                throw new ArgumentException("El ID del estado es inv&aacute;lido.");
            }

            // Verificar que el estado exista
            var estadoExistente = dao.BuscarPorId(estado.IdEstado);
            if (estadoExistente == null)
            {
                throw new Exception("El estado no existe.");
            }

            // Validaciones
            if (string.IsNullOrWhiteSpace(estado.Nombre))
            {
                throw new ArgumentException("El nombre del estado es requerido.");
            }

            // Verificar que no exista otro estado con el mismo nombre (excepto el actual)
            var estadoConMismoNombre = dao.BuscarPorNombre(estado.Nombre.Trim());
            if (estadoConMismoNombre != null && estadoConMismoNombre.IdEstado != estado.IdEstado)
            {
                throw new Exception("Ya existe otro estado con ese nombre.");
            }

            estado.Nombre = estado.Nombre.Trim();
            dao.ActualizarEstadoMascota(estado);
        }

        /// <summary>
        /// Elimina un estado
        /// </summary>
        public void EliminarEstadoMascota(int idEstado)
        {
            if (idEstado <= 0)
            {
                throw new ArgumentException("El ID del estado es inv&aacute;lido.");
            }

            var estado = dao.BuscarPorId(idEstado);
            if (estado == null)
            {
                throw new Exception("El estado no existe.");
            }

            // Verificar que no tenga mascotas asignadas
            if (dao.TieneMascotasAsignadas(idEstado))
            {
                throw new Exception("No se puede eliminar el estado porque tiene mascotas asignadas.");
            }

            dao.EliminarEstadoMascota(idEstado);
        }
    }
}
