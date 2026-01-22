using System;
using System.Collections.Generic;
using System.Linq;
using hogarAnimalia.Negocio;
using FichaTecnicaLINQ = hogarAnimalia.Datos.FichaTecnica;

namespace hogarAnimalia.Datos
{
    /// <summary>
    /// Capa de Datos - Acceso a datos de FichaTecnica usando LINQ to SQL
    /// </summary>
    public class FichaTecnicaDAO
    {
        /// <summary>
        /// Busca una ficha tecnica por su ID
        /// </summary>
        public Negocio.FichaTecnica BuscarPorId(int idFicha)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var fichaBD = (from f in dc.FichaTecnicas
                               where f.IdFicha == idFicha
                               select f).FirstOrDefault();

                return fichaBD != null ? MapearFichaTecnica(fichaBD) : null;
            }
        }

        /// <summary>
        /// Busca ficha tecnica por mascota
        /// </summary>
        public Negocio.FichaTecnica BuscarPorMascota(int idMascota)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var fichaBD = (from f in dc.FichaTecnicas
                               where f.IdMascota == idMascota
                               select f).FirstOrDefault();

                return fichaBD != null ? MapearFichaTecnica(fichaBD) : null;
            }
        }

        /// <summary>
        /// Lista todas las fichas tecnicas
        /// </summary>
        public List<Negocio.FichaTecnica> ListarTodos()
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var fichasBD = (from f in dc.FichaTecnicas
                                orderby f.IdFicha ascending
                                select f).ToList();

                return fichasBD.Select(MapearFichaTecnica).ToList();
            }
        }

        /// <summary>
        /// Crea una ficha tecnica
        /// </summary>
        public int CrearFichaTecnica(Negocio.FichaTecnica ficha)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var fichaBD = new FichaTecnicaLINQ
                {
                    IdMascota = ficha.IdMascota,
                    EdadAproximada = ficha.EdadAproximada,
                    Color = ficha.Color,
                    Peso = ficha.Peso,
                    EstadoSaludGeneral = ficha.EstadoSaludGeneral,
                    ConstantesFisiologicas = ficha.ConstantesFisiologicas,
                    Esterilizado = ficha.Esterilizado
                };

                dc.FichaTecnicas.InsertOnSubmit(fichaBD);
                dc.SubmitChanges();

                return fichaBD.IdFicha;
            }
        }

        /// <summary>
        /// Actualiza una ficha tecnica
        /// </summary>
        public void ActualizarFichaTecnica(Negocio.FichaTecnica ficha)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var fichaBD = (from f in dc.FichaTecnicas
                               where f.IdFicha == ficha.IdFicha
                               select f).FirstOrDefault();

                if (fichaBD != null)
                {
                    fichaBD.IdMascota = ficha.IdMascota;
                    fichaBD.EdadAproximada = ficha.EdadAproximada;
                    fichaBD.Color = ficha.Color;
                    fichaBD.Peso = ficha.Peso;
                    fichaBD.EstadoSaludGeneral = ficha.EstadoSaludGeneral;
                    fichaBD.ConstantesFisiologicas = ficha.ConstantesFisiologicas;
                    fichaBD.Esterilizado = ficha.Esterilizado;

                    dc.SubmitChanges();
                }
            }
        }

        /// <summary>
        /// Elimina una ficha tecnica
        /// </summary>
        public void EliminarFichaTecnica(int idFicha)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var fichaBD = (from f in dc.FichaTecnicas
                               where f.IdFicha == idFicha
                               select f).FirstOrDefault();

                if (fichaBD != null)
                {
                    dc.FichaTecnicas.DeleteOnSubmit(fichaBD);
                    dc.SubmitChanges();
                }
            }
        }

        /// <summary>
        /// Mapea un objeto FichaTecnica de LINQ a un objeto FichaTecnica de Negocio
        /// </summary>
        private Negocio.FichaTecnica MapearFichaTecnica(FichaTecnicaLINQ fichaBD)
        {
            return new Negocio.FichaTecnica
            {
                IdFicha = fichaBD.IdFicha,
                IdMascota = fichaBD.IdMascota,
                EdadAproximada = fichaBD.EdadAproximada ?? string.Empty,
                Color = fichaBD.Color ?? string.Empty,
                Peso = fichaBD.Peso,
                EstadoSaludGeneral = fichaBD.EstadoSaludGeneral ?? string.Empty,
                ConstantesFisiologicas = fichaBD.ConstantesFisiologicas ?? string.Empty,
                Esterilizado = fichaBD.Esterilizado
            };
        }
    }
}
