using HotelApp.Domain.Models.Base;

namespace HotelApp.Domain.Guests;

public static class GuestRules
{
    private const char EmailSeparator = '@';

    public static string? Validate(GuestBase guest)
    {
        if (string.IsNullOrWhiteSpace(guest.FirstName))
            return "El nombre del huésped es obligatorio.";
        if (string.IsNullOrWhiteSpace(guest.LastName))
            return "El apellido del huésped es obligatorio.";
        if (string.IsNullOrWhiteSpace(guest.DocumentId))
            return "El documento de identidad es obligatorio.";
        if (!string.IsNullOrWhiteSpace(guest.Email) && !guest.Email.Contains(EmailSeparator))
            return "El correo electrónico no es válido.";

        return null;
    }
}