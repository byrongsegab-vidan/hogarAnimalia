using System;
using System.Collections.Generic;
using System.Linq;
using hogarAnimalia.Negocio;
using AdopcionFinalLINQ = hogarAnimalia.Datos.AdopcionFinal;

namespace hogarAnimalia.Datos
{
    /// <summary>
    /// Capa de Datos - Acceso a datos de AdopcionFinal usando LINQ to SQL
    /// </summary>
    public class AdopcionFinalDAO
    {
        public Negocio.AdopcionFinal BuscarPorId(int idAdopcion)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var adopcionBD = (from a in dc.AdopcionFinals
                                  where a.IdAdopcion == idAdopcion
                                  select a).FirstOrDefault();

                return adopcionBD != null ? MapearAdopcion(adopcionBD) : null;
            }
        }

        public Negocio.AdopcionFinal BuscarPorSolicitud(int idSolicitud)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var adopcionBD = (from a in dc.AdopcionFinals
                                  where a.IdSolicitud == idSolicitud
                                  select a).FirstOrDefault();

                return adopcionBD != null ? MapearAdopcion(adopcionBD) : null;
            }
        }

        public List<Negocio.AdopcionFinal> ListarTodos()
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var adopcionesBD = (from a in dc.AdopcionFinals
                                    orderby a.FechaDecision descending, a.IdAdopcion descending
                                    select a).ToList();

                return adopcionesBD.Select(MapearAdopcion).ToList();
            }
        }

        public int CrearAdopcion(Negocio.AdopcionFinal adopcion)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var adopcionBD = new AdopcionFinalLINQ
                {
                    IdSolicitud = adopcion.IdSolicitud,
                    ResultadoFinal = adopcion.ResultadoFinal,
                    MotivoDecision = adopcion.MotivoDecision,
                    NotificadoPorCorreo = adopcion.NotificadoPorCorreo,
                    FechaDecision = adopcion.FechaDecision,
                    FechaEntrega = adopcion.FechaEntrega,
                    UrlActaEntrega = adopcion.UrlActaEntrega
                };

                dc.AdopcionFinals.InsertOnSubmit(adopcionBD);
                dc.SubmitChanges();

                return adopcionBD.IdAdopcion;
            }
        }

        public void ActualizarAdopcion(Negocio.AdopcionFinal adopcion)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var adopcionBD = (from a in dc.AdopcionFinals
                                  where a.IdAdopcion == adopcion.IdAdopcion
                                  select a).FirstOrDefault();

                if (adopcionBD != null)
                {
                    adopcionBD.IdSolicitud = adopcion.IdSolicitud;
                    adopcionBD.ResultadoFinal = adopcion.ResultadoFinal;
                    adopcionBD.MotivoDecision = adopcion.MotivoDecision;
                    adopcionBD.NotificadoPorCorreo = adopcion.NotificadoPorCorreo;
                    adopcionBD.FechaDecision = adopcion.FechaDecision;
                    adopcionBD.FechaEntrega = adopcion.FechaEntrega;
                    adopcionBD.UrlActaEntrega = adopcion.UrlActaEntrega;

                    dc.SubmitChanges();
                }
            }
        }

        public void EliminarAdopcion(int idAdopcion)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var adopcionBD = (from a in dc.AdopcionFinals
                                  where a.IdAdopcion == idAdopcion
                                  select a).FirstOrDefault();

                if (adopcionBD != null)
                {
                    dc.AdopcionFinals.DeleteOnSubmit(adopcionBD);
                    dc.SubmitChanges();
                }
            }
        }

        private Negocio.AdopcionFinal MapearAdopcion(AdopcionFinalLINQ adopcionBD)
        {
            return new Negocio.AdopcionFinal
            {
                IdAdopcion = adopcionBD.IdAdopcion,
                IdSolicitud = adopcionBD.IdSolicitud,
                ResultadoFinal = adopcionBD.ResultadoFinal ?? string.Empty,
                MotivoDecision = adopcionBD.MotivoDecision ?? string.Empty,
                NotificadoPorCorreo = adopcionBD.NotificadoPorCorreo,
                FechaDecision = adopcionBD.FechaDecision,
                FechaEntrega = adopcionBD.FechaEntrega,
                UrlActaEntrega = adopcionBD.UrlActaEntrega ?? string.Empty
            };
        }
    }
}
