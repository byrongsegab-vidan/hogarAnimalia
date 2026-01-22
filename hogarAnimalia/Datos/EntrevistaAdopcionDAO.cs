using System;
using System.Collections.Generic;
using System.Linq;
using hogarAnimalia.Negocio;
using EntrevistaAdopcionLINQ = hogarAnimalia.Datos.EntrevistaAdopcion;

namespace hogarAnimalia.Datos
{
    /// <summary>
    /// Capa de Datos - Acceso a datos de EntrevistaAdopcion usando LINQ to SQL
    /// </summary>
    public class EntrevistaAdopcionDAO
    {
        public Negocio.EntrevistaAdopcion BuscarPorId(int idEntrevista)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var entrevistaBD = (from e in dc.EntrevistaAdopcions
                                    where e.IdEntrevista == idEntrevista
                                    select e).FirstOrDefault();

                return entrevistaBD != null ? MapearEntrevista(entrevistaBD) : null;
            }
        }

        public List<Negocio.EntrevistaAdopcion> ListarPorSolicitud(int idSolicitud)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var entrevistasBD = (from e in dc.EntrevistaAdopcions
                                     where e.IdSolicitud == idSolicitud
                                     orderby e.Fecha descending, e.IdEntrevista descending
                                     select e).ToList();

                return entrevistasBD.Select(MapearEntrevista).ToList();
            }
        }

        public List<Negocio.EntrevistaAdopcion> ListarTodos()
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var entrevistasBD = (from e in dc.EntrevistaAdopcions
                                     orderby e.Fecha descending, e.IdEntrevista descending
                                     select e).ToList();

                return entrevistasBD.Select(MapearEntrevista).ToList();
            }
        }

        public int CrearEntrevista(Negocio.EntrevistaAdopcion entrevista)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var entrevistaBD = new EntrevistaAdopcionLINQ
                {
                    IdSolicitud = entrevista.IdSolicitud,
                    ObservacionesEtologo = entrevista.ObservacionesEtologo,
                    ResultadoEntrevista = entrevista.ResultadoEntrevista,
                    Fecha = entrevista.Fecha
                };

                dc.EntrevistaAdopcions.InsertOnSubmit(entrevistaBD);
                dc.SubmitChanges();

                return entrevistaBD.IdEntrevista;
            }
        }

        public void ActualizarEntrevista(Negocio.EntrevistaAdopcion entrevista)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var entrevistaBD = (from e in dc.EntrevistaAdopcions
                                    where e.IdEntrevista == entrevista.IdEntrevista
                                    select e).FirstOrDefault();

                if (entrevistaBD != null)
                {
                    entrevistaBD.IdSolicitud = entrevista.IdSolicitud;
                    entrevistaBD.ObservacionesEtologo = entrevista.ObservacionesEtologo;
                    entrevistaBD.ResultadoEntrevista = entrevista.ResultadoEntrevista;
                    entrevistaBD.Fecha = entrevista.Fecha;

                    dc.SubmitChanges();
                }
            }
        }

        public void EliminarEntrevista(int idEntrevista)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var entrevistaBD = (from e in dc.EntrevistaAdopcions
                                    where e.IdEntrevista == idEntrevista
                                    select e).FirstOrDefault();

                if (entrevistaBD != null)
                {
                    dc.EntrevistaAdopcions.DeleteOnSubmit(entrevistaBD);
                    dc.SubmitChanges();
                }
            }
        }

        private Negocio.EntrevistaAdopcion MapearEntrevista(EntrevistaAdopcionLINQ entrevistaBD)
        {
            return new Negocio.EntrevistaAdopcion
            {
                IdEntrevista = entrevistaBD.IdEntrevista,
                IdSolicitud = entrevistaBD.IdSolicitud,
                ObservacionesEtologo = entrevistaBD.ObservacionesEtologo ?? string.Empty,
                ResultadoEntrevista = entrevistaBD.ResultadoEntrevista ?? string.Empty,
                Fecha = entrevistaBD.Fecha
            };
        }
    }
}
