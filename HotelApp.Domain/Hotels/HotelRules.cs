using HotelApp.Domain.Models.Base;

namespace HotelApp.Domain.Hotels;

public static class HotelRules
{
    private const int MaxDescriptionLength = 1000;
    private const int MaxServicesLength = 500;
    private const int MinStars = 1;
    private const int MaxStars = 5;

    public static string? Validate(HotelBase hotel)
    {
        if (string.IsNullOrWhiteSpace(hotel.Name))
            return "El nombre del hotel es obligatorio.";
        if (string.IsNullOrWhiteSpace(hotel.Address))
            return "La dirección del hotel es obligatoria.";
        if (hotel.Stars < MinStars || hotel.Stars > MaxStars)
            return "La calificación debe estar entre 1 y 5 estrellas.";
        if (hotel.Description is { Length: > MaxDescriptionLength })
            return "La descripción del hotel no puede superar los 1000 caracteres.";
        if (hotel.Services is { Length: > MaxServicesLength })
            return "Los servicios del hotel no pueden superar los 500 caracteres.";

        return null;
    }
}