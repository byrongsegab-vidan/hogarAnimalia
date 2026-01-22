using System;
using System.Collections.Generic;
using System.Linq;
using hogarAnimalia.Negocio;
using AgendaSanitariaLINQ = hogarAnimalia.Datos.AgendaSanitaria;

namespace hogarAnimalia.Datos
{
    /// <summary>
    /// Capa de Datos - Acceso a datos de AgendaSanitaria usando LINQ to SQL
    /// </summary>
    public class AgendaSanitariaDAO
    {
        public Negocio.AgendaSanitaria BuscarPorId(int idAgenda)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var agendaBD = (from a in dc.AgendaSanitarias
                                where a.IdAgenda == idAgenda
                                select a).FirstOrDefault();

                return agendaBD != null ? MapearAgendaSanitaria(agendaBD) : null;
            }
        }

        public List<Negocio.AgendaSanitaria> ListarPorMascota(int idMascota)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var agendasBD = (from a in dc.AgendaSanitarias
                                 where a.IdMascota == idMascota
                                 orderby a.FechaProgramada descending, a.IdAgenda descending
                                 select a).ToList();

                return agendasBD.Select(MapearAgendaSanitaria).ToList();
            }
        }

        public List<Negocio.AgendaSanitaria> ListarTodos()
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var agendasBD = (from a in dc.AgendaSanitarias
                                 orderby a.FechaProgramada descending, a.IdAgenda descending
                                 select a).ToList();

                return agendasBD.Select(MapearAgendaSanitaria).ToList();
            }
        }

        public int CrearAgendaSanitaria(Negocio.AgendaSanitaria agenda)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var agendaBD = new AgendaSanitariaLINQ
                {
                    IdMascota = agenda.IdMascota,
                    TipoProcedimiento = agenda.TipoProcedimiento,
                    FechaProgramada = agenda.FechaProgramada,
                    Estado = agenda.Estado,
                    AutorizacionRequerida = agenda.AutorizacionRequerida
                };

                dc.AgendaSanitarias.InsertOnSubmit(agendaBD);
                dc.SubmitChanges();

                return agendaBD.IdAgenda;
            }
        }

        public void ActualizarAgendaSanitaria(Negocio.AgendaSanitaria agenda)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var agendaBD = (from a in dc.AgendaSanitarias
                                where a.IdAgenda == agenda.IdAgenda
                                select a).FirstOrDefault();

                if (agendaBD != null)
                {
                    agendaBD.IdMascota = agenda.IdMascota;
                    agendaBD.TipoProcedimiento = agenda.TipoProcedimiento;
                    agendaBD.FechaProgramada = agenda.FechaProgramada;
                    agendaBD.Estado = agenda.Estado;
                    agendaBD.AutorizacionRequerida = agenda.AutorizacionRequerida;

                    dc.SubmitChanges();
                }
            }
        }

        public void EliminarAgendaSanitaria(int idAgenda)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var agendaBD = (from a in dc.AgendaSanitarias
                                where a.IdAgenda == idAgenda
                                select a).FirstOrDefault();

                if (agendaBD != null)
                {
                    dc.AgendaSanitarias.DeleteOnSubmit(agendaBD);
                    dc.SubmitChanges();
                }
            }
        }

        private Negocio.AgendaSanitaria MapearAgendaSanitaria(AgendaSanitariaLINQ agendaBD)
        {
            return new Negocio.AgendaSanitaria
            {
                IdAgenda = agendaBD.IdAgenda,
                IdMascota = agendaBD.IdMascota,
                TipoProcedimiento = agendaBD.TipoProcedimiento ?? string.Empty,
                FechaProgramada = agendaBD.FechaProgramada,
                Estado = agendaBD.Estado ?? string.Empty,
                AutorizacionRequerida = agendaBD.AutorizacionRequerida
            };
        }
    }
}
