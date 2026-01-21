using System;
using System.IO;
using System.Web;
using hogarAnimalia.Negocio;
using static hogarAnimalia.Negocio.ValidacionesBO;

namespace hogarAnimalia.Presentacion
{
    public partial class RegistroAdoptante : System.Web.UI.Page
    {
        private UsuarioBO bo = new UsuarioBO();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Si ya está autenticado, redirigir al inicio
            if (Session["Usuario"] != null)
            {
                Response.Redirect("Default.aspx");
            }
        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            // Limpiar mensajes anteriores
            lblMensaje.Text = "";

            try
            {
                // Validar que los campos requeridos no estén vacíos
                if (!Page.IsValid)
                {
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                    string.IsNullOrWhiteSpace(txtApellido.Text) ||
                    string.IsNullOrWhiteSpace(txtCorreo.Text) ||
                    string.IsNullOrWhiteSpace(txtClave.Text) ||
                    string.IsNullOrWhiteSpace(txtConfirmarClave.Text) ||
                    string.IsNullOrWhiteSpace(txtFechaNacimiento.Text) ||
                    string.IsNullOrWhiteSpace(txtTelefonoContacto.Text))
                {
                    lblMensaje.Text = "Por favor, complete todos los campos requeridos.";
                    lblMensaje.CssClass = "text-danger";
                    return;
                }

                // Validar formato de correo usando ValidacionesBO
                if (!ValidarEmail(txtCorreo.Text.Trim()))
                {
                    lblMensaje.Text = MensajeErrorEmail;
                    lblMensaje.CssClass = "text-danger";
                    return;
                }

                // Validar contraseña
                if (!ValidarPassword(txtClave.Text, 6))
                {
                    lblMensaje.Text = MensajeErrorPassword(6);
                    lblMensaje.CssClass = "text-danger";
                    return;
                }

                // Validar que las contraseñas coincidan
                if (!ValidarPasswordsCoinciden(txtClave.Text, txtConfirmarClave.Text))
                {
                    lblMensaje.Text = "Las contraseñas no coinciden.";
                    lblMensaje.CssClass = "text-danger";
                    return;
                }

                // Validar teléfono
                if (!string.IsNullOrWhiteSpace(txtTelefonoContacto.Text))
                {
                    if (!ValidarTelefono(txtTelefonoContacto.Text))
                    {
                        lblMensaje.Text = MensajeErrorTelefono;
                        lblMensaje.CssClass = "text-danger";
                        return;
                    }
                }

                // Validar y parsear fecha de nacimiento
                DateTime fechaNacimiento;
                if (!DateTime.TryParse(txtFechaNacimiento.Text, out fechaNacimiento))
                {
                    lblMensaje.Text = "La fecha de nacimiento no es válida.";
                    lblMensaje.CssClass = "text-danger";
                    return;
                }

                // Validar edad mínima (18 años)
                if (!ValidarFechaNacimiento(fechaNacimiento))
                {
                    lblMensaje.Text = MensajeErrorFechaNacimiento;
                    lblMensaje.CssClass = "text-danger";
                    return;
                }

                // Validar foto de perfil si se subió usando ValidacionesBO
                if (fileFotoPerfil.HasFile)
                {
                    try
                    {
                        if (!ValidarArchivoImagen(fileFotoPerfil.FileName, fileFotoPerfil.PostedFile.ContentLength, 5 * 1024 * 1024))
                        {
                            lblMensaje.Text = MensajeErrorImagen(5);
                            lblMensaje.CssClass = "text-danger";
                            return;
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error al validar foto: {ex.Message}");
                        lblMensaje.Text = "Error al procesar la foto de perfil.";
                        lblMensaje.CssClass = "text-danger";
                        return;
                    }
                }

                // Parsear ingresos mensuales
                decimal? ingresosMensuales = null;
                if (!string.IsNullOrWhiteSpace(txtIngresosMensuales.Text))
                {
                    decimal ingresos;
                    if (decimal.TryParse(txtIngresosMensuales.Text, out ingresos))
                    {
                        ingresosMensuales = ingresos;
                    }
                }

                // Determinar si tiene otras mascotas
                bool tieneOtrasMascotas = rbTieneMascotasSi.Checked;

                // Registrar el usuario como Adoptante
                int idUsuario = bo.RegistrarAdoptante(
                    txtNombre.Text.Trim(),
                    txtApellido.Text.Trim(),
                    txtCorreo.Text.Trim(),
                    txtClave.Text,
                    null, // Foto se manejará después
                    fechaNacimiento,
                    txtSectorDomicilio.Text.Trim(),
                    txtCallePrincipal.Text.Trim(),
                    txtCalleSecundaria.Text.Trim(),
                    txtNumeroCasa.Text.Trim(),
                    txtReferenciaUbicacion.Text.Trim(),
                    txtTelefonoContacto.Text.Trim(),
                    txtOcupacion.Text.Trim(),
                    txtLugarTrabajo.Text.Trim(),
                    ingresosMensuales,
                    txtComposicionFamiliar.Text.Trim(),
                    tieneOtrasMascotas
                );

                // Si hay foto, guardarla ahora que tenemos el ID del usuario
                if (fileFotoPerfil.HasFile)
                {
                    try
                    {
                        string nombreArchivo = $"{idUsuario}_{DateTime.Now.Ticks}{Path.GetExtension(fileFotoPerfil.FileName)}";
                        string rutaVirtual = $"~/Imagenes/Perfiles/{nombreArchivo}";
                        string rutaFisica = Server.MapPath(rutaVirtual);

                        // Crear directorio si no existe
                        string directorio = Path.GetDirectoryName(rutaFisica);
                        if (!Directory.Exists(directorio))
                        {
                            Directory.CreateDirectory(directorio);
                        }

                        // Guardar archivo
                        fileFotoPerfil.SaveAs(rutaFisica);

                        // Actualizar foto en la BD
                        bo.SubirFotoPerfil(idUsuario, fileFotoPerfil.PostedFile);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error al guardar foto: {ex.Message}");
                        // No falla el registro si hay error con la foto
                    }
                }

                // Si llegamos aquí, el registro fue exitoso
                lblMensaje.Text = "";
                lblMensaje.CssClass = "text-success";
                lblMensaje.Text = "¡Registro exitoso! Redirigiendo al login...";

                // Redirigir al login después de 2 segundos
                Response.AddHeader("REFRESH", "2;URL=Login.aspx");
            }
            catch (ArgumentException ex)
            {
                // Errores de validación de argumentos
                lblMensaje.Text = ex.Message;
                lblMensaje.CssClass = "text-danger";
            }
            catch (Exception ex)
            {
                // Otros errores
                System.Diagnostics.Debug.WriteLine($"Error en RegistroAdoptante: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");

                lblMensaje.Text = $"Error al registrar: {ex.Message}";
                if (ex.InnerException != null)
                {
                    lblMensaje.Text += $" | {ex.InnerException.Message}";
                }
                lblMensaje.CssClass = "text-danger";
            }
        }
    }
}
