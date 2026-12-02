namespace HotelApp.Domain.Ports;

// Error técnico al consultar los datos (base de datos caída, tiempo agotado, etc.).
// Los adaptadores lo lanzan; la política lo convierte en un mensaje para el usuario.
public class DataAccessException : Exception
{
    public DataAccessException(string message, Exception innerException) : base(message, innerException)
    {
    }
}