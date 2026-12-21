namespace Application.Common;

public static class PhoneHelper
{
    // из телефона оставляем только цифры: +992 90 123-45-67 и 992901234567 это один номер
    public static string OnlyDigits(string? text)
    {
        return new string((text ?? "").Where(char.IsAsciiDigit).ToArray());
    }

    public static bool IsValid(string phone)
    {
        return phone.Length >= 9 && phone.Length <= 15;
    }
}
