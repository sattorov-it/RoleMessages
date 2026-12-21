using Application.Common;
using Application.DTOs;

namespace Application.Validators;

public static class AuthValidator
{
    public static List<string> Validate(RegisterDto dto)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(dto.FirstName) || dto.FirstName.Length > 50) errors.Add("FirstName is required (max 50)");
        if (string.IsNullOrWhiteSpace(dto.LastName) || dto.LastName.Length > 50) errors.Add("LastName is required (max 50)");
        if (!PhoneHelper.IsValid(PhoneHelper.OnlyDigits(dto.Phone))) errors.Add("Phone must contain from 9 to 15 digits");
        if (!string.IsNullOrWhiteSpace(dto.Email) && !dto.Email.Contains('@')) errors.Add("Email is invalid");
        if (string.IsNullOrWhiteSpace(dto.Password)) errors.Add("Password is required");
        return errors;
    }
}
