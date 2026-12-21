using Application.DTOs.Users;

namespace Application.Validators;

public static class UserValidator
{
    public static List<string> Validate(UpdateProfileDto dto)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(dto.FirstName) || dto.FirstName.Length > 50) errors.Add("FirstName is required (max 50)");
        if (string.IsNullOrWhiteSpace(dto.LastName) || dto.LastName.Length > 50) errors.Add("LastName is required (max 50)");
        return errors;
    }
}
