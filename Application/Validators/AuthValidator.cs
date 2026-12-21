using Application.DTOs.Auth;

namespace Application.Validators;

public static class AuthValidator
{
    public static List<string> Validate(RegisterDto dto)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(dto.FirstName) || dto.FirstName.Length > 50) errors.Add("FirstName is required (max 50)");
        if (string.IsNullOrWhiteSpace(dto.LastName) || dto.LastName.Length > 50) errors.Add("LastName is required (max 50)");
        if (string.IsNullOrWhiteSpace(dto.Email) || !dto.Email.Contains('@')) errors.Add("Valid Email is required");
        if (string.IsNullOrWhiteSpace(dto.UserName)) errors.Add("UserName is required");
        if (string.IsNullOrWhiteSpace(dto.Password)) errors.Add("Password is required");
        return errors;
    }
}
