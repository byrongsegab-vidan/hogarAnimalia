using System;
using System.Text;
using hogarAnimalia.Negocio;

namespace hogarAnimalia.Utilidades
{
    public partial class GenerarContrasenaCifrada : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                pnlResultado.Visible = false;
                lblError.Visible = false;
                lblExito.Visible = false;
            }
        }

        protected void btnGenerar_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;
            lblExito.Visible = false;
            pnlResultado.Visible = false;

            try
            {
                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    lblError.Text = "Por favor, ingresa una contraseña.";
                    lblError.Visible = true;
                    return;
                }

                // Cifrar la contraseña usando el mismo método que el sistema
                byte[] passwordCifrada = SeguridadBO.CifrarAES(txtPassword.Text);

                // Convertir a hexadecimal para SQL
                string hexValue = "0x" + BitConverter.ToString(passwordCifrada).Replace("-", "");

                // Generar el script SQL INSERT completo
                string sqlScript = GenerarScriptSQL(hexValue, passwordCifrada.Length);

                // Mostrar el resultado
                litSQL.Text = sqlScript;
                pnlResultado.Visible = true;
                lblExito.Text = $"✅ Contraseña cifrada exitosamente. Longitud: {passwordCifrada.Length} bytes.";
                lblExito.Visible = true;
            }
            catch (Exception ex)
            {
                lblError.Text = $"Error: {ex.Message}";
                lblError.Visible = true;
            }
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtPassword.Text = "";
            pnlResultado.Visible = false;
            lblError.Visible = false;
            lblExito.Visible = false;
        }

        private string GenerarScriptSQL(string hexContrasena, int longitudBytes)
        {
            StringBuilder sql = new StringBuilder();
            
            sql.AppendLine("-- ==================================================================================");
            sql.AppendLine("-- SCRIPT SQL GENERADO AUTOMÁTICAMENTE");
            sql.AppendLine("-- ==================================================================================");
            sql.AppendLine("-- IMPORTANTE: Este script inserta un usuario con la contraseña ya cifrada");
            sql.AppendLine("-- La contraseña en texto plano era: [OCULTA POR SEGURIDAD]");
            sql.AppendLine($"-- Longitud del cifrado: {longitudBytes} bytes");
            sql.AppendLine("-- ==================================================================================");
            sql.AppendLine();
            sql.AppendLine("USE [GestionAdopcionMascotas]");
            sql.AppendLine("GO");
            sql.AppendLine();
            sql.AppendLine("-- Ejemplo 1: Insertar usuario con rol Administrador");
            sql.AppendLine("-- (Modifica los datos según necesites)");
            sql.AppendLine();
            sql.AppendLine("INSERT INTO Usuario (");
            sql.AppendLine("    nombre,");
            sql.AppendLine("    apellido,");
            sql.AppendLine("    correo,");
            sql.AppendLine("    contrasena,");
            sql.AppendLine("    activo,");
            sql.AppendLine("    intentosFallidos,");
            sql.AppendLine("    fechaRegistro");
            sql.AppendLine(")");
            sql.AppendLine("VALUES (");
            sql.AppendLine("    'TuNombre',        -- Cambia por el nombre");
            sql.AppendLine("    'TuApellido',      -- Cambia por el apellido");
            sql.AppendLine("    'tu@email.com',    -- Cambia por el correo");
            sql.AppendLine($"    {hexContrasena},  -- Contraseña cifrada (NO MODIFICAR)");
            sql.AppendLine("    1,                 -- Activo");
            sql.AppendLine("    0,                 -- Sin intentos fallidos");
            sql.AppendLine("    GETDATE()          -- Fecha actual");
            sql.AppendLine(");");
            sql.AppendLine("GO");
            sql.AppendLine();
            sql.AppendLine("-- Asignar rol (ejemplo: Administrador)");
            sql.AppendLine("DECLARE @idUsuario INT = SCOPE_IDENTITY();");
            sql.AppendLine("DECLARE @idRol INT = (SELECT idRol FROM Rol WHERE nombre = 'Administrador');");
            sql.AppendLine();
            sql.AppendLine("INSERT INTO UsuarioRol (idUsuario, idRol)");
            sql.AppendLine("VALUES (@idUsuario, @idRol);");
            sql.AppendLine("GO");
            sql.AppendLine();
            sql.AppendLine("-- Verificar que se creó correctamente");
            sql.AppendLine("SELECT ");
            sql.AppendLine("    u.idUsuario,");
            sql.AppendLine("    u.nombre,");
            sql.AppendLine("    u.apellido,");
            sql.AppendLine("    u.correo,");
            sql.AppendLine("    u.activo,");
            sql.AppendLine("    STRING_AGG(r.nombre, ', ') AS Roles");
            sql.AppendLine("FROM Usuario u");
            sql.AppendLine("LEFT JOIN UsuarioRol ur ON u.idUsuario = ur.idUsuario");
            sql.AppendLine("LEFT JOIN Rol r ON ur.idRol = r.idRol");
            sql.AppendLine("WHERE u.idUsuario = SCOPE_IDENTITY()");
            sql.AppendLine("GROUP BY u.idUsuario, u.nombre, u.apellido, u.correo, u.activo;");
            sql.AppendLine("GO");
            sql.AppendLine();
            sql.AppendLine("-- ==================================================================================");
            sql.AppendLine("-- LISTO! Ahora puedes hacer login con:");
            sql.AppendLine("-- Correo: tu@email.com");
            sql.AppendLine("-- Contraseña: [la que ingresaste en el formulario]");
            sql.AppendLine("-- ==================================================================================");

            return sql.ToString();
        }
    }
}
