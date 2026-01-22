using System;
using System.Collections.Generic;
using System.Linq;
using hogarAnimalia.Negocio;
using AuditoriaLINQ = hogarAnimalia.Datos.Auditoria;

namespace hogarAnimalia.Datos
{
    /// <summary>
    /// Capa de Datos - Acceso a datos de Auditoria usando LINQ to SQL
    /// </summary>
    public class AuditoriaDAO
    {
        public Negocio.Auditoria BuscarPorId(int idAuditoria)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var auditoriaBD = (from a in dc.Auditorias
                                   where a.IdAuditoria == idAuditoria
                                   select a).FirstOrDefault();

                return auditoriaBD != null ? MapearAuditoria(auditoriaBD) : null;
            }
        }

        public List<Negocio.Auditoria> ListarTodos()
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var auditoriasBD = (from a in dc.Auditorias
                                    orderby a.Fecha descending, a.IdAuditoria descending
                                    select a).ToList();

                return auditoriasBD.Select(MapearAuditoria).ToList();
            }
        }

        public List<Negocio.Auditoria> ListarPorUsuario(int idUsuario)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var auditoriasBD = (from a in dc.Auditorias
                                    where a.IdUsuario == idUsuario
                                    orderby a.Fecha descending, a.IdAuditoria descending
                                    select a).ToList();

                return auditoriasBD.Select(MapearAuditoria).ToList();
            }
        }

        public int CrearAuditoria(Negocio.Auditoria auditoria)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var auditoriaBD = new AuditoriaLINQ
                {
                    IdUsuario = auditoria.IdUsuario,
                    Accion = auditoria.Accion,
                    TablaAfectada = auditoria.TablaAfectada,
                    IdRegistroAfectado = auditoria.IdRegistroAfectado,
                    DatosAnteriores = auditoria.DatosAnteriores,
                    DatosNuevos = auditoria.DatosNuevos,
                    Fecha = auditoria.Fecha,
                    IpOrigen = auditoria.IpOrigen
                };

                dc.Auditorias.InsertOnSubmit(auditoriaBD);
                dc.SubmitChanges();

                return auditoriaBD.IdAuditoria;
            }
        }

        public void ActualizarAuditoria(Negocio.Auditoria auditoria)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var auditoriaBD = (from a in dc.Auditorias
                                   where a.IdAuditoria == auditoria.IdAuditoria
                                   select a).FirstOrDefault();

                if (auditoriaBD != null)
                {
                    auditoriaBD.IdUsuario = auditoria.IdUsuario;
                    auditoriaBD.Accion = auditoria.Accion;
                    auditoriaBD.TablaAfectada = auditoria.TablaAfectada;
                    auditoriaBD.IdRegistroAfectado = auditoria.IdRegistroAfectado;
                    auditoriaBD.DatosAnteriores = auditoria.DatosAnteriores;
                    auditoriaBD.DatosNuevos = auditoria.DatosNuevos;
                    auditoriaBD.Fecha = auditoria.Fecha;
                    auditoriaBD.IpOrigen = auditoria.IpOrigen;

                    dc.SubmitChanges();
                }
            }
        }

        public void EliminarAuditoria(int idAuditoria)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var auditoriaBD = (from a in dc.Auditorias
                                   where a.IdAuditoria == idAuditoria
                                   select a).FirstOrDefault();

                if (auditoriaBD != null)
                {
                    dc.Auditorias.DeleteOnSubmit(auditoriaBD);
                    dc.SubmitChanges();
                }
            }
        }

        private Negocio.Auditoria MapearAuditoria(AuditoriaLINQ auditoriaBD)
        {
            return new Negocio.Auditoria
            {
                IdAuditoria = auditoriaBD.IdAuditoria,
                IdUsuario = auditoriaBD.IdUsuario,
                Accion = auditoriaBD.Accion ?? string.Empty,
                TablaAfectada = auditoriaBD.TablaAfectada ?? string.Empty,
                IdRegistroAfectado = auditoriaBD.IdRegistroAfectado,
                DatosAnteriores = auditoriaBD.DatosAnteriores ?? string.Empty,
                DatosNuevos = auditoriaBD.DatosNuevos ?? string.Empty,
                Fecha = auditoriaBD.Fecha,
                IpOrigen = auditoriaBD.IpOrigen ?? string.Empty
            };
        }
    }
}
