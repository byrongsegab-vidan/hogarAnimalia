using System;
using System.Collections.Generic;
using System.Linq;
using hogarAnimalia.Negocio;
using MascotaLINQ = hogarAnimalia.Datos.Mascota;

namespace hogarAnimalia.Datos
{
    /// <summary>
    /// Capa de Datos - Acceso a datos de Mascota usando LINQ to SQL
    /// </summary>
    public class MascotaDAO
    {
        /// <summary>
        /// Busca una mascota por su ID
        /// </summary>
        public Negocio.Mascota BuscarPorId(int idMascota)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var mascotaBD = (from m in dc.Mascotas
                                 where m.IdMascota == idMascota
                                 select m).FirstOrDefault();

                return mascotaBD != null ? MapearMascota(mascotaBD) : null;
            }
        }

        /// <summary>
        /// Lista todas las mascotas
        /// </summary>
        public List<Negocio.Mascota> ListarTodos()
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var mascotasBD = (from m in dc.Mascotas
                                  orderby m.Nombre ascending, m.IdMascota ascending
                                  select m).ToList();

                return mascotasBD.Select(MapearMascota).ToList();
            }
        }

        /// <summary>
        /// Lista mascotas por estado
        /// </summary>
        public List<Negocio.Mascota> ListarPorEstado(int idEstado)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var mascotasBD = (from m in dc.Mascotas
                                  where m.IdEstado == idEstado
                                  orderby m.Nombre ascending, m.IdMascota ascending
                                  select m).ToList();

                return mascotasBD.Select(MapearMascota).ToList();
            }
        }

        /// <summary>
        /// Crea una nueva mascota
        /// </summary>
        public int CrearMascota(Negocio.Mascota mascota)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var mascotaBD = new MascotaLINQ
                {
                    Nombre = mascota.Nombre,
                    Especie = mascota.Especie,
                    Raza = mascota.Raza,
                    Sexo = mascota.Sexo,
                    Procedencia = mascota.Procedencia,
                    NombreResponsableEntrega = mascota.NombreResponsableEntrega,
                    SectorHallazgo = mascota.SectorHallazgo,
                    CallePrincipalHallazgo = mascota.CallePrincipalHallazgo,
                    CalleSecundariaHallazgo = mascota.CalleSecundariaHallazgo,
                    ReferenciaHallazgo = mascota.ReferenciaHallazgo,
                    FechaIngreso = mascota.FechaIngreso,
                    EsCasoSensible = mascota.EsCasoSensible,
                    IdEstado = mascota.IdEstado
                };

                dc.Mascotas.InsertOnSubmit(mascotaBD);
                dc.SubmitChanges();

                return mascotaBD.IdMascota;
            }
        }

        /// <summary>
        /// Actualiza una mascota existente
        /// </summary>
        public void ActualizarMascota(Negocio.Mascota mascota)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var mascotaBD = (from m in dc.Mascotas
                                 where m.IdMascota == mascota.IdMascota
                                 select m).FirstOrDefault();

                if (mascotaBD != null)
                {
                    mascotaBD.Nombre = mascota.Nombre;
                    mascotaBD.Especie = mascota.Especie;
                    mascotaBD.Raza = mascota.Raza;
                    mascotaBD.Sexo = mascota.Sexo;
                    mascotaBD.Procedencia = mascota.Procedencia;
                    mascotaBD.NombreResponsableEntrega = mascota.NombreResponsableEntrega;
                    mascotaBD.SectorHallazgo = mascota.SectorHallazgo;
                    mascotaBD.CallePrincipalHallazgo = mascota.CallePrincipalHallazgo;
                    mascotaBD.CalleSecundariaHallazgo = mascota.CalleSecundariaHallazgo;
                    mascotaBD.ReferenciaHallazgo = mascota.ReferenciaHallazgo;
                    mascotaBD.FechaIngreso = mascota.FechaIngreso;
                    mascotaBD.EsCasoSensible = mascota.EsCasoSensible;
                    mascotaBD.IdEstado = mascota.IdEstado;

                    dc.SubmitChanges();
                }
            }
        }

        /// <summary>
        /// Verifica si la mascota tiene registros dependientes
        /// </summary>
        public bool TieneDependencias(int idMascota)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                return (from f in dc.FichaTecnicas where f.IdMascota == idMascota select f).Any()
                    || (from h in dc.HistorialClinicos where h.IdMascota == idMascota select h).Any()
                    || (from a in dc.AgendaSanitarias where a.IdMascota == idMascota select a).Any()
                    || (from mm in dc.MascotaMultimedias where mm.IdMascota == idMascota select mm).Any()
                    || (from r in dc.ReporteMascotaPerdidas where r.IdMascota == idMascota select r).Any()
                    || (from s in dc.SolicitudAdopcions where s.IdMascota == idMascota select s).Any();
            }
        }

        /// <summary>
        /// Elimina una mascota
        /// </summary>
        public void EliminarMascota(int idMascota)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var mascotaBD = (from m in dc.Mascotas
                                 where m.IdMascota == idMascota
                                 select m).FirstOrDefault();

                if (mascotaBD != null)
                {
                    dc.Mascotas.DeleteOnSubmit(mascotaBD);
                    dc.SubmitChanges();
                }
            }
        }

        /// <summary>
        /// Mapea un objeto Mascota de LINQ a un objeto Mascota de Negocio
        /// </summary>
        private Negocio.Mascota MapearMascota(MascotaLINQ mascotaBD)
        {
            return new Negocio.Mascota
            {
                IdMascota = mascotaBD.IdMascota,
                Nombre = mascotaBD.Nombre ?? string.Empty,
                Especie = mascotaBD.Especie ?? string.Empty,
                Raza = mascotaBD.Raza ?? string.Empty,
                Sexo = mascotaBD.Sexo ?? string.Empty,
                Procedencia = mascotaBD.Procedencia ?? string.Empty,
                NombreResponsableEntrega = mascotaBD.NombreResponsableEntrega ?? string.Empty,
                SectorHallazgo = mascotaBD.SectorHallazgo ?? string.Empty,
                CallePrincipalHallazgo = mascotaBD.CallePrincipalHallazgo ?? string.Empty,
                CalleSecundariaHallazgo = mascotaBD.CalleSecundariaHallazgo ?? string.Empty,
                ReferenciaHallazgo = mascotaBD.ReferenciaHallazgo ?? string.Empty,
                FechaIngreso = mascotaBD.FechaIngreso,
                EsCasoSensible = mascotaBD.EsCasoSensible,
                IdEstado = mascotaBD.IdEstado
            };
        }
    }
}
