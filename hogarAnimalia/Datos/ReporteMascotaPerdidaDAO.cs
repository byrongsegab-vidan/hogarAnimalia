using System;
using System.Collections.Generic;
using System.Linq;
using hogarAnimalia.Negocio;
using ReporteMascotaPerdidaLINQ = hogarAnimalia.Datos.ReporteMascotaPerdida;

namespace hogarAnimalia.Datos
{
    /// <summary>
    /// Capa de Datos - Acceso a datos de ReporteMascotaPerdida usando LINQ to SQL
    /// </summary>
    public class ReporteMascotaPerdidaDAO
    {
        public Negocio.ReporteMascotaPerdida BuscarPorId(int idReporte)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var reporteBD = (from r in dc.ReporteMascotaPerdidas
                                 where r.IdReporte == idReporte
                                 select r).FirstOrDefault();

                return reporteBD != null ? MapearReporte(reporteBD) : null;
            }
        }

        public List<Negocio.ReporteMascotaPerdida> ListarTodos()
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var reportesBD = (from r in dc.ReporteMascotaPerdidas
                                  orderby r.FechaReporte descending, r.IdReporte descending
                                  select r).ToList();

                return reportesBD.Select(MapearReporte).ToList();
            }
        }

        public List<Negocio.ReporteMascotaPerdida> ListarPorMascota(int idMascota)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var reportesBD = (from r in dc.ReporteMascotaPerdidas
                                  where r.IdMascota == idMascota
                                  orderby r.FechaReporte descending, r.IdReporte descending
                                  select r).ToList();

                return reportesBD.Select(MapearReporte).ToList();
            }
        }

        public List<Negocio.ReporteMascotaPerdida> ListarPorUsuario(int idUsuario)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var reportesBD = (from r in dc.ReporteMascotaPerdidas
                                  where r.IdUsuario == idUsuario
                                  orderby r.FechaReporte descending, r.IdReporte descending
                                  select r).ToList();

                return reportesBD.Select(MapearReporte).ToList();
            }
        }

        public int CrearReporte(Negocio.ReporteMascotaPerdida reporte)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var reporteBD = new ReporteMascotaPerdidaLINQ
                {
                    IdUsuario = reporte.IdUsuario,
                    IdMascota = reporte.IdMascota,
                    NombreContacto = reporte.NombreContacto,
                    TelefonoContacto = reporte.TelefonoContacto,
                    CorreoContacto = reporte.CorreoContacto,
                    NombreMascota = reporte.NombreMascota,
                    DescripcionHechos = reporte.DescripcionHechos,
                    FechaPerdida = reporte.FechaPerdida,
                    SectorPerdida = reporte.SectorPerdida,
                    CallePrincipalPerdida = reporte.CallePrincipalPerdida,
                    CalleSecundariaPerdida = reporte.CalleSecundariaPerdida,
                    ReferenciaPerdida = reporte.ReferenciaPerdida,
                    EstadoReporte = reporte.EstadoReporte,
                    FechaReporte = reporte.FechaReporte
                };

                dc.ReporteMascotaPerdidas.InsertOnSubmit(reporteBD);
                dc.SubmitChanges();

                return reporteBD.IdReporte;
            }
        }

        public void ActualizarReporte(Negocio.ReporteMascotaPerdida reporte)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var reporteBD = (from r in dc.ReporteMascotaPerdidas
                                 where r.IdReporte == reporte.IdReporte
                                 select r).FirstOrDefault();

                if (reporteBD != null)
                {
                    reporteBD.IdUsuario = reporte.IdUsuario;
                    reporteBD.IdMascota = reporte.IdMascota;
                    reporteBD.NombreContacto = reporte.NombreContacto;
                    reporteBD.TelefonoContacto = reporte.TelefonoContacto;
                    reporteBD.CorreoContacto = reporte.CorreoContacto;
                    reporteBD.NombreMascota = reporte.NombreMascota;
                    reporteBD.DescripcionHechos = reporte.DescripcionHechos;
                    reporteBD.FechaPerdida = reporte.FechaPerdida;
                    reporteBD.SectorPerdida = reporte.SectorPerdida;
                    reporteBD.CallePrincipalPerdida = reporte.CallePrincipalPerdida;
                    reporteBD.CalleSecundariaPerdida = reporte.CalleSecundariaPerdida;
                    reporteBD.ReferenciaPerdida = reporte.ReferenciaPerdida;
                    reporteBD.EstadoReporte = reporte.EstadoReporte;
                    reporteBD.FechaReporte = reporte.FechaReporte;

                    dc.SubmitChanges();
                }
            }
        }

        public void EliminarReporte(int idReporte)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var reporteBD = (from r in dc.ReporteMascotaPerdidas
                                 where r.IdReporte == idReporte
                                 select r).FirstOrDefault();

                if (reporteBD != null)
                {
                    dc.ReporteMascotaPerdidas.DeleteOnSubmit(reporteBD);
                    dc.SubmitChanges();
                }
            }
        }

        private Negocio.ReporteMascotaPerdida MapearReporte(ReporteMascotaPerdidaLINQ reporteBD)
        {
            return new Negocio.ReporteMascotaPerdida
            {
                IdReporte = reporteBD.IdReporte,
                IdUsuario = reporteBD.IdUsuario,
                IdMascota = reporteBD.IdMascota,
                NombreContacto = reporteBD.NombreContacto ?? string.Empty,
                TelefonoContacto = reporteBD.TelefonoContacto ?? string.Empty,
                CorreoContacto = reporteBD.CorreoContacto ?? string.Empty,
                NombreMascota = reporteBD.NombreMascota ?? string.Empty,
                DescripcionHechos = reporteBD.DescripcionHechos ?? string.Empty,
                FechaPerdida = reporteBD.FechaPerdida,
                SectorPerdida = reporteBD.SectorPerdida ?? string.Empty,
                CallePrincipalPerdida = reporteBD.CallePrincipalPerdida ?? string.Empty,
                CalleSecundariaPerdida = reporteBD.CalleSecundariaPerdida ?? string.Empty,
                ReferenciaPerdida = reporteBD.ReferenciaPerdida ?? string.Empty,
                EstadoReporte = reporteBD.EstadoReporte ?? string.Empty,
                FechaReporte = reporteBD.FechaReporte
            };
        }
    }
}
