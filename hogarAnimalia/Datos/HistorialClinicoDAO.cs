using System;
using System.Collections.Generic;
using System.Linq;
using hogarAnimalia.Negocio;
using HistorialClinicoLINQ = hogarAnimalia.Datos.HistorialClinico;

namespace hogarAnimalia.Datos
{
    /// <summary>
    /// Capa de Datos - Acceso a datos de HistorialClinico usando LINQ to SQL
    /// </summary>
    public class HistorialClinicoDAO
    {
        /// <summary>
        /// Busca un historial clinico por su ID
        /// </summary>
        public Negocio.HistorialClinico BuscarPorId(int idHistorial)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var historialBD = (from h in dc.HistorialClinicos
                                   where h.IdHistorial == idHistorial
                                   select h).FirstOrDefault();

                return historialBD != null ? MapearHistorialClinico(historialBD) : null;
            }
        }

        /// <summary>
        /// Lista historial clinico por mascota
        /// </summary>
        public List<Negocio.HistorialClinico> ListarPorMascota(int idMascota)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var historialesBD = (from h in dc.HistorialClinicos
                                     where h.IdMascota == idMascota
                                     orderby h.FechaRealizada descending, h.IdHistorial descending
                                     select h).ToList();

                return historialesBD.Select(MapearHistorialClinico).ToList();
            }
        }

        /// <summary>
        /// Lista todo el historial clinico
        /// </summary>
        public List<Negocio.HistorialClinico> ListarTodos()
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var historialesBD = (from h in dc.HistorialClinicos
                                     orderby h.FechaRealizada descending, h.IdHistorial descending
                                     select h).ToList();

                return historialesBD.Select(MapearHistorialClinico).ToList();
            }
        }

        /// <summary>
        /// Crea un registro de historial clinico
        /// </summary>
        public int CrearHistorialClinico(Negocio.HistorialClinico historial)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var historialBD = new HistorialClinicoLINQ
                {
                    IdMascota = historial.IdMascota,
                    TipoEvento = historial.TipoEvento,
                    Descripcion = historial.Descripcion,
                    Veterinario = historial.Veterinario,
                    FechaRealizada = historial.FechaRealizada
                };

                dc.HistorialClinicos.InsertOnSubmit(historialBD);
                dc.SubmitChanges();

                return historialBD.IdHistorial;
            }
        }

        /// <summary>
        /// Actualiza un registro de historial clinico
        /// </summary>
        public void ActualizarHistorialClinico(Negocio.HistorialClinico historial)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var historialBD = (from h in dc.HistorialClinicos
                                   where h.IdHistorial == historial.IdHistorial
                                   select h).FirstOrDefault();

                if (historialBD != null)
                {
                    historialBD.IdMascota = historial.IdMascota;
                    historialBD.TipoEvento = historial.TipoEvento;
                    historialBD.Descripcion = historial.Descripcion;
                    historialBD.Veterinario = historial.Veterinario;
                    historialBD.FechaRealizada = historial.FechaRealizada;

                    dc.SubmitChanges();
                }
            }
        }

        /// <summary>
        /// Elimina un registro de historial clinico
        /// </summary>
        public void EliminarHistorialClinico(int idHistorial)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var historialBD = (from h in dc.HistorialClinicos
                                   where h.IdHistorial == idHistorial
                                   select h).FirstOrDefault();

                if (historialBD != null)
                {
                    dc.HistorialClinicos.DeleteOnSubmit(historialBD);
                    dc.SubmitChanges();
                }
            }
        }

        /// <summary>
        /// Mapea un objeto HistorialClinico de LINQ a un objeto HistorialClinico de Negocio
        /// </summary>
        private Negocio.HistorialClinico MapearHistorialClinico(HistorialClinicoLINQ historialBD)
        {
            return new Negocio.HistorialClinico
            {
                IdHistorial = historialBD.IdHistorial,
                IdMascota = historialBD.IdMascota,
                TipoEvento = historialBD.TipoEvento ?? string.Empty,
                Descripcion = historialBD.Descripcion ?? string.Empty,
                Veterinario = historialBD.Veterinario ?? string.Empty,
                FechaRealizada = historialBD.FechaRealizada
            };
        }
    }
}
