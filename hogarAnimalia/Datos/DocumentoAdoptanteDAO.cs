using System;
using System.Collections.Generic;
using System.Linq;
using hogarAnimalia.Negocio;
using DocumentoAdoptanteLINQ = hogarAnimalia.Datos.DocumentoAdoptante;

namespace hogarAnimalia.Datos
{
    /// <summary>
    /// Capa de Datos - Acceso a datos de DocumentoAdoptante usando LINQ to SQL
    /// </summary>
    public class DocumentoAdoptanteDAO
    {
        public Negocio.DocumentoAdoptante BuscarPorId(int idDocumento)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var documentoBD = (from d in dc.DocumentoAdoptantes
                                   where d.IdDocumento == idDocumento
                                   select d).FirstOrDefault();

                return documentoBD != null ? MapearDocumento(documentoBD) : null;
            }
        }

        public List<Negocio.DocumentoAdoptante> ListarPorUsuario(int idUsuario)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var documentosBD = (from d in dc.DocumentoAdoptantes
                                    where d.IdUsuario == idUsuario
                                    orderby d.FechaSubida descending, d.IdDocumento descending
                                    select d).ToList();

                return documentosBD.Select(MapearDocumento).ToList();
            }
        }

        public List<Negocio.DocumentoAdoptante> ListarTodos()
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var documentosBD = (from d in dc.DocumentoAdoptantes
                                    orderby d.FechaSubida descending, d.IdDocumento descending
                                    select d).ToList();

                return documentosBD.Select(MapearDocumento).ToList();
            }
        }

        public int CrearDocumento(Negocio.DocumentoAdoptante documento)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var documentoBD = new DocumentoAdoptanteLINQ
                {
                    IdUsuario = documento.IdUsuario,
                    TipoDocumento = documento.TipoDocumento,
                    UrlDocumento = documento.UrlDocumento,
                    EstadoValidacion = documento.EstadoValidacion,
                    ObservacionRechazo = documento.ObservacionRechazo,
                    FechaSubida = documento.FechaSubida
                };

                dc.DocumentoAdoptantes.InsertOnSubmit(documentoBD);
                dc.SubmitChanges();

                return documentoBD.IdDocumento;
            }
        }

        public void ActualizarDocumento(Negocio.DocumentoAdoptante documento)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var documentoBD = (from d in dc.DocumentoAdoptantes
                                   where d.IdDocumento == documento.IdDocumento
                                   select d).FirstOrDefault();

                if (documentoBD != null)
                {
                    documentoBD.IdUsuario = documento.IdUsuario;
                    documentoBD.TipoDocumento = documento.TipoDocumento;
                    documentoBD.UrlDocumento = documento.UrlDocumento;
                    documentoBD.EstadoValidacion = documento.EstadoValidacion;
                    documentoBD.ObservacionRechazo = documento.ObservacionRechazo;
                    documentoBD.FechaSubida = documento.FechaSubida;

                    dc.SubmitChanges();
                }
            }
        }

        public void EliminarDocumento(int idDocumento)
        {
            using (var dc = Conexion.ObtenerDataContext())
            {
                var documentoBD = (from d in dc.DocumentoAdoptantes
                                   where d.IdDocumento == idDocumento
                                   select d).FirstOrDefault();

                if (documentoBD != null)
                {
                    dc.DocumentoAdoptantes.DeleteOnSubmit(documentoBD);
                    dc.SubmitChanges();
                }
            }
        }

        private Negocio.DocumentoAdoptante MapearDocumento(DocumentoAdoptanteLINQ documentoBD)
        {
            return new Negocio.DocumentoAdoptante
            {
                IdDocumento = documentoBD.IdDocumento,
                IdUsuario = documentoBD.IdUsuario,
                TipoDocumento = documentoBD.TipoDocumento ?? string.Empty,
                UrlDocumento = documentoBD.UrlDocumento ?? string.Empty,
                EstadoValidacion = documentoBD.EstadoValidacion ?? string.Empty,
                ObservacionRechazo = documentoBD.ObservacionRechazo ?? string.Empty,
                FechaSubida = documentoBD.FechaSubida
            };
        }
    }
}
