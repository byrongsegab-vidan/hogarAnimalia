using System;
using System.Collections.Generic;
using System.Linq;
using hogarAnimalia.Negocio;
using SeguimientoLINQ = hogarAnimalia.Datos.Seguimiento;

namespace hogarAnimalia.Datos
{
    /// <summary>
    /// Capa de Datos - Acceso a datos de Seguimiento usando LINQ to SQL
    /// </summary>
    public class SeguimientoDAO
    {
        public Negocio.Seguimiento BuscarPorId(int idSeguimiento)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var seguimientoBD = (from s in dc.Seguimientos
                                     where s.IdSeguimiento == idSeguimiento
                                     select s).FirstOrDefault();

                return seguimientoBD != null ? MapearSeguimiento(seguimientoBD) : null;
            }
        }

        public List<Negocio.Seguimiento> ListarPorAdopcion(int idAdopcion)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var seguimientosBD = (from s in dc.Seguimientos
                                      where s.IdAdopcion == idAdopcion
                                      orderby s.FechaProgramada descending, s.IdSeguimiento descending
                                      select s).ToList();

                return seguimientosBD.Select(MapearSeguimiento).ToList();
            }
        }

        public List<Negocio.Seguimiento> ListarTodos()
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var seguimientosBD = (from s in dc.Seguimientos
                                      orderby s.FechaProgramada descending, s.IdSeguimiento descending
                                      select s).ToList();

                return seguimientosBD.Select(MapearSeguimiento).ToList();
            }
        }

        public int CrearSeguimiento(Negocio.Seguimiento seguimiento)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var seguimientoBD = new SeguimientoLINQ
                {
                    IdAdopcion = seguimiento.IdAdopcion,
                    FechaProgramada = seguimiento.FechaProgramada,
                    FechaRealizada = seguimiento.FechaRealizada,
                    TipoSeguimiento = seguimiento.TipoSeguimiento,
                    ObservacionTutor = seguimiento.ObservacionTutor,
                    ObservacionInspector = seguimiento.ObservacionInspector,
                    EstadoCondicion = seguimiento.EstadoCondicion
                };

                dc.Seguimientos.InsertOnSubmit(seguimientoBD);
                dc.SubmitChanges();

                return seguimientoBD.IdSeguimiento;
            }
        }

        public void ActualizarSeguimiento(Negocio.Seguimiento seguimiento)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var seguimientoBD = (from s in dc.Seguimientos
                                     where s.IdSeguimiento == seguimiento.IdSeguimiento
                                     select s).FirstOrDefault();

                if (seguimientoBD != null)
                {
                    seguimientoBD.IdAdopcion = seguimiento.IdAdopcion;
                    seguimientoBD.FechaProgramada = seguimiento.FechaProgramada;
                    seguimientoBD.FechaRealizada = seguimiento.FechaRealizada;
                    seguimientoBD.TipoSeguimiento = seguimiento.TipoSeguimiento;
                    seguimientoBD.ObservacionTutor = seguimiento.ObservacionTutor;
                    seguimientoBD.ObservacionInspector = seguimiento.ObservacionInspector;
                    seguimientoBD.EstadoCondicion = seguimiento.EstadoCondicion;

                    dc.SubmitChanges();
                }
            }
        }

        public void EliminarSeguimiento(int idSeguimiento)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var seguimientoBD = (from s in dc.Seguimientos
                                     where s.IdSeguimiento == idSeguimiento
                                     select s).FirstOrDefault();

                if (seguimientoBD != null)
                {
                    dc.Seguimientos.DeleteOnSubmit(seguimientoBD);
                    dc.SubmitChanges();
                }
            }
        }

        private Negocio.Seguimiento MapearSeguimiento(SeguimientoLINQ seguimientoBD)
        {
            return new Negocio.Seguimiento
            {
                IdSeguimiento = seguimientoBD.IdSeguimiento,
                IdAdopcion = seguimientoBD.IdAdopcion,
                FechaProgramada = seguimientoBD.FechaProgramada,
                FechaRealizada = seguimientoBD.FechaRealizada,
                TipoSeguimiento = seguimientoBD.TipoSeguimiento ?? string.Empty,
                ObservacionTutor = seguimientoBD.ObservacionTutor ?? string.Empty,
                ObservacionInspector = seguimientoBD.ObservacionInspector ?? string.Empty,
                EstadoCondicion = seguimientoBD.EstadoCondicion ?? string.Empty
            };
        }
    }
}
