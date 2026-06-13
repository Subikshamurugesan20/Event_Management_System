namespace EMS.Shared.Helpers;

public static class FormattingHelper
{
    public static string Money(decimal value)
    {
        return value.ToString("0.00");
    }

    public static string Currency(decimal value)
    {
        return "Rs." + value.ToString("N2");
    }
}
