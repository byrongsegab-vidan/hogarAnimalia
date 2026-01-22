using System;
using System.Collections.Generic;
using hogarAnimalia.Datos;

namespace hogarAnimalia.Negocio
{
    /// <summary>
    /// Capa de Negocio - Logica de negocio para FichaTecnica
    /// </summary>
    public class FichaTecnicaBO
    {
        private FichaTecnicaDAO dao = new FichaTecnicaDAO();
        private MascotaDAO mascotaDAO = new MascotaDAO();

        public FichaTecnica BuscarPorId(int idFicha)
        {
            if (idFicha <= 0)
            {
                throw new ArgumentException("El ID de la ficha es invalido.");
            }

            return dao.BuscarPorId(idFicha);
        }

        public FichaTecnica BuscarPorMascota(int idMascota)
        {
            if (idMascota <= 0)
            {
                throw new ArgumentException("El ID de la mascota es invalido.");
            }

            return dao.BuscarPorMascota(idMascota);
        }

        public List<FichaTecnica> ListarTodos()
        {
            return dao.ListarTodos();
        }

        public int CrearFichaTecnica(FichaTecnica ficha)
        {
            ValidarFichaTecnica(ficha);

            var mascota = mascotaDAO.BuscarPorId(ficha.IdMascota);
            if (mascota == null)
            {
                throw new ArgumentException("La mascota no existe.");
            }

            var existente = dao.BuscarPorMascota(ficha.IdMascota);
            if (existente != null)
            {
                throw new Exception("La mascota ya tiene una ficha tecnica.");
            }

            return dao.CrearFichaTecnica(ficha);
        }

        public void ActualizarFichaTecnica(FichaTecnica ficha)
        {
            if (ficha == null)
            {
                throw new ArgumentNullException(nameof(ficha), "La ficha no puede ser nula.");
            }

            if (ficha.IdFicha <= 0)
            {
                throw new ArgumentException("El ID de la ficha es invalido.");
            }

            var existente = dao.BuscarPorId(ficha.IdFicha);
            if (existente == null)
            {
                throw new Exception("La ficha tecnica no existe.");
            }

            ValidarFichaTecnica(ficha);

            var mascota = mascotaDAO.BuscarPorId(ficha.IdMascota);
            if (mascota == null)
            {
                throw new ArgumentException("La mascota no existe.");
            }

            dao.ActualizarFichaTecnica(ficha);
        }

        public void EliminarFichaTecnica(int idFicha)
        {
            if (idFicha <= 0)
            {
                throw new ArgumentException("El ID de la ficha es invalido.");
            }

            var existente = dao.BuscarPorId(idFicha);
            if (existente == null)
            {
                throw new Exception("La ficha tecnica no existe.");
            }

            dao.EliminarFichaTecnica(idFicha);
        }

        private void ValidarFichaTecnica(FichaTecnica ficha)
        {
            if (ficha == null)
            {
                throw new ArgumentNullException(nameof(ficha), "La ficha no puede ser nula.");
            }

            if (ficha.IdMascota <= 0)
            {
                throw new ArgumentException("El ID de la mascota es invalido.");
            }

            if (!string.IsNullOrWhiteSpace(ficha.EdadAproximada) &&
                !ValidacionesBO.ValidarTextoRequerido(ficha.EdadAproximada, 1, 50))
            {
                throw new ArgumentException("La edad aproximada es invalida.");
            }

            if (!string.IsNullOrWhiteSpace(ficha.Color) &&
                !ValidacionesBO.ValidarTextoRequerido(ficha.Color, 1, 50))
            {
                throw new ArgumentException("El color es invalido.");
            }

            if (ficha.Peso.HasValue && ficha.Peso.Value < 0)
            {
                throw new ArgumentException("El peso no puede ser negativo.");
            }

            ficha.EdadAproximada = ValidacionesBO.LimpiarTexto(ficha.EdadAproximada);
            ficha.Color = ValidacionesBO.LimpiarTexto(ficha.Color);
            ficha.EstadoSaludGeneral = ValidacionesBO.LimpiarTexto(ficha.EstadoSaludGeneral);
            ficha.ConstantesFisiologicas = ValidacionesBO.LimpiarTexto(ficha.ConstantesFisiologicas);
        }
    }
}
