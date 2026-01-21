using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Collections.Generic;
using hogarAnimalia.Negocio;
using hogarAnimalia.Datos;
using UsuarioNegocio = hogarAnimalia.Negocio.Usuario;
using MenuNegocio = hogarAnimalia.Negocio.Menu;

namespace hogarAnimalia.MasterPages
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Mostrar navbar SOLO en Default.aspx (HOME)
            string pageName = System.IO.Path.GetFileName(Request.Path).ToLower();
            
            if (pageName == "default.aspx")
            {
                // En Default.aspx, mantener el menú estático público
                // No cargar menús dinámicos aquí
                header.Visible = true;
            }
            else
            {
                // En todas las demás páginas, mostrar navbar con menús dinámicos si hay usuario autenticado
                header.Visible = true;
                
                // Si hay usuario autenticado, cargar menús dinámicos
                UsuarioNegocio usuario = Session["Usuario"] as UsuarioNegocio;
                if (usuario != null)
                {
                    CargarMenusDinamicos();
                }
                // Si no hay usuario, mantener menú estático o redirigir según la página
            }
        }

        /// <summary>
        /// Carga los menús dinámicos según los roles del usuario autenticado
        /// </summary>
        private void CargarMenusDinamicos()
        {
            try
            {
                UsuarioNegocio usuario = Session["Usuario"] as UsuarioNegocio;
                
                if (usuario == null)
                {
                    return;
                }

                // Obtener menús del usuario
                MenuBO menuBO = new MenuBO();
                List<MenuNegocio> menus = menuBO.ObtenerMenusPorUsuario(usuario.idUsuario);

                if (menus == null || menus.Count == 0)
                {
                    // Si no hay menús, ocultar el navbar o mostrar menú por defecto
                    System.Diagnostics.Debug.WriteLine("⚠️ No se encontraron menús para el usuario. Las tablas Menu y RolMenu deben estar configuradas.");
                    return;
                }

                // Obtener el contenedor de la lista de menús
                // El control navmenuList está declarado en el designer, no necesitamos buscarlo
                if (navmenuList == null)
                {
                    System.Diagnostics.Debug.WriteLine("⚠️ No se encontró el control navmenuList");
                    return;
                }

                // Limpiar menús estáticos
                navmenuList.InnerHtml = "";

                // Agregar cada menú dinámicamente
                foreach (var menu in menus)
                {
                    HtmlGenericControl li = new HtmlGenericControl("li");
                    
                    HtmlAnchor a = new HtmlAnchor();
                    a.HRef = ResolveUrl(menu.Url);
                    
                    // Construir el contenido del enlace con icono
                    string contenidoLink = menu.Nombre;
                    if (!string.IsNullOrWhiteSpace(menu.Icono))
                    {
                        contenidoLink = $"<i class=\"{menu.Icono}\"></i> {menu.Nombre}";
                    }
                    a.InnerHtml = contenidoLink;
                    
                    // Si la página actual coincide con la URL del menú, marcar como activo
                    string currentUrl = Request.Url.AbsolutePath.ToLower();
                    string menuUrl = ResolveUrl(menu.Url).ToLower();
                    if (currentUrl.Contains(menuUrl.Replace("~/", "").Replace(".aspx", "")) ||
                        (menuUrl.Contains("#") && currentUrl.Contains(menuUrl.Split('#')[0].Replace("~/", "").Replace(".aspx", ""))))
                    {
                        a.Attributes.Add("class", "active");
                    }
                    
                    li.Controls.Add(a);
                    navmenuList.Controls.Add(li);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"⚠️ Error al cargar menús dinámicos: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                // En caso de error, mantener el menú estático o ocultar el navbar
            }
        }
    }
}
