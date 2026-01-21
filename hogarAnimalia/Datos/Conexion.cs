using System.Configuration;
using System.Data.SqlClient;

namespace hogarAnimalia.Datos
{
    /// <summary>
    /// Clase para gestionar la conexión a la base de datos usando LINQ to SQL
    /// </summary>
    public class Conexion
    {
        /// <summary>
        /// Obtiene una instancia del DataContext de LINQ to SQL
        /// </summary>
        /// <returns>DataClassesDataContext configurado con la cadena de conexión</returns>
        public static DataClassesDataContext ObtenerDataContext()
        {
            string cadena = ConfigurationManager
                .ConnectionStrings["cnHogarAnimalia"]
                .ConnectionString;
            
            var context = new DataClassesDataContext(cadena);
            
            // Configurar el contexto para asegurar que los cambios se guarden
            context.ObjectTrackingEnabled = true; // Habilitar tracking de cambios
            context.DeferredLoadingEnabled = false; // Deshabilitar carga diferida para mejor rendimiento
            
            return context;
        }

        /// <summary>
        /// Método legacy - Mantener por compatibilidad temporal
        /// Se eliminará después de migrar todos los DAOs
        /// </summary>
        [System.Obsolete("Usar ObtenerDataContext() en su lugar")]
        public static SqlConnection ObtenerConexion()
        {
            string cadena = ConfigurationManager
                .ConnectionStrings["cnHogarAnimalia"]
                .ConnectionString;
            
            return new SqlConnection(cadena);
        }
    }
}
