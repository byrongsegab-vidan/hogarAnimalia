using System;
using System.Collections.Generic;
using hogarAnimalia.Datos;

namespace hogarAnimalia.Negocio
{
    /// <summary>
    /// Capa de Negocio - Logica de negocio para Mascota
    /// </summary>
    public class MascotaBO
    {
        private MascotaDAO dao = new MascotaDAO();
        private EstadoMascotaDAO estadoDAO = new EstadoMascotaDAO();

        public Mascota BuscarPorId(int idMascota)
        {
            if (idMascota <= 0)
            {
                throw new ArgumentException("El ID de la mascota es invalido.");
            }

            return dao.BuscarPorId(idMascota);
        }

        public List<Mascota> ListarTodos()
        {
            return dao.ListarTodos();
        }

        public List<Mascota> ListarPorEstado(int idEstado)
        {
            if (idEstado <= 0)
            {
                throw new ArgumentException("El ID del estado es invalido.");
            }

            return dao.ListarPorEstado(idEstado);
        }

        public int CrearMascota(Mascota mascota)
        {
            ValidarMascota(mascota);

            if (mascota.IdEstado.HasValue)
            {
                var estado = estadoDAO.BuscarPorId(mascota.IdEstado.Value);
                if (estado == null)
                {
                    throw new ArgumentException("El estado no existe.");
                }
            }

            return dao.CrearMascota(mascota);
        }

        public void ActualizarMascota(Mascota mascota)
        {
            if (mascota == null)
            {
                throw new ArgumentNullException(nameof(mascota), "La mascota no puede ser nula.");
            }

            if (mascota.IdMascota <= 0)
            {
                throw new ArgumentException("El ID de la mascota es invalido.");
            }

            var existente = dao.BuscarPorId(mascota.IdMascota);
            if (existente == null)
            {
                throw new Exception("La mascota no existe.");
            }

            ValidarMascota(mascota);

            if (mascota.IdEstado.HasValue)
            {
                var estado = estadoDAO.BuscarPorId(mascota.IdEstado.Value);
                if (estado == null)
                {
                    throw new ArgumentException("El estado no existe.");
                }
            }

            dao.ActualizarMascota(mascota);
        }

        public void EliminarMascota(int idMascota)
        {
            if (idMascota <= 0)
            {
                throw new ArgumentException("El ID de la mascota es invalido.");
            }

            var existente = dao.BuscarPorId(idMascota);
            if (existente == null)
            {
                throw new Exception("La mascota no existe.");
            }

            if (dao.TieneDependencias(idMascota))
            {
                throw new Exception("No se puede eliminar la mascota porque tiene registros asociados.");
            }

            dao.EliminarMascota(idMascota);
        }

        private void ValidarMascota(Mascota mascota)
        {
            if (mascota == null)
            {
                throw new ArgumentNullException(nameof(mascota), "La mascota no puede ser nula.");
            }

            if (!ValidacionesBO.ValidarTextoRequerido(mascota.Nombre, 2, 50))
            {
                throw new ArgumentException("El nombre de la mascota es requerido (2-50).");
            }

            if (!ValidacionesBO.ValidarTextoRequerido(mascota.Especie, 2, 50))
            {
                throw new ArgumentException("La especie es requerida (2-50).");
            }

            if (!ValidacionesBO.ValidarTextoRequerido(mascota.Sexo, 1, 10))
            {
                throw new ArgumentException("El sexo es requerido.");
            }

            if (mascota.FechaIngreso.HasValue && mascota.FechaIngreso.Value.Date > DateTime.Now.Date)
            {
                throw new ArgumentException("La fecha de ingreso no puede ser futura.");
            }

            mascota.Nombre = ValidacionesBO.LimpiarTexto(mascota.Nombre);
            mascota.Especie = ValidacionesBO.LimpiarTexto(mascota.Especie);
            mascota.Raza = ValidacionesBO.LimpiarTexto(mascota.Raza);
            mascota.Sexo = ValidacionesBO.LimpiarTexto(mascota.Sexo);
            mascota.Procedencia = ValidacionesBO.LimpiarTexto(mascota.Procedencia);
            mascota.NombreResponsableEntrega = ValidacionesBO.LimpiarTexto(mascota.NombreResponsableEntrega);
            mascota.SectorHallazgo = ValidacionesBO.LimpiarTexto(mascota.SectorHallazgo);
            mascota.CallePrincipalHallazgo = ValidacionesBO.LimpiarTexto(mascota.CallePrincipalHallazgo);
            mascota.CalleSecundariaHallazgo = ValidacionesBO.LimpiarTexto(mascota.CalleSecundariaHallazgo);
            mascota.ReferenciaHallazgo = ValidacionesBO.LimpiarTexto(mascota.ReferenciaHallazgo);
        }
    }
}
