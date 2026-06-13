namespace EMS.Shared.Validators;

public static class InputValidator
{
    public static bool Required(string value, out string error)
    {
        if (!string.IsNullOrWhiteSpace(value)) { error = string.Empty; return true; }
        error = "Value is required.";
        return false;
    }

    public static bool Email(string value, out string error)
    {
        if (value.Contains('@') && value.Contains('.')) { error = string.Empty; return true; }
        error = "Invalid email format. Please enter a valid email address.";
        return false;
    }

    public static bool Mobile(string value, out string error)
    {
        if (value.Length == 10)
        {
            for (int i = 0; i < value.Length; i++) 
            {
                if (!char.IsDigit(value[i])) 
                { 
                    error = "Phone number must contain exactly 10 digits."; 
                    return false; 
                }
            }
            if (value[0] == '6' || value[0] == '7' || value[0] == '8' || value[0] == '9')
            {
                error = string.Empty;
                return true;
            }
            error = "Phone number must start with 6, 7, 8, or 9.";
            return false;
        }
        error = "Phone number must contain exactly 10 digits.";
        return false;
    }

    public static bool PositiveInt(string value, out string error)
    {
        int n;
        if (int.TryParse(value, out n) && n > 0) { error = string.Empty; return true; }
        error = "Enter a positive number.";
        return false;
    }

    public static bool PositiveDecimal(string value, out string error)
    {
        decimal n;
        if (decimal.TryParse(value, out n) && n > 0) { error = string.Empty; return true; }
        error = "Enter a positive amount.";
        return false;
    }

    public static bool FutureDate(string value, out string error)
    {
        DateTime date;
        string[] formats = { "dd-MM-yyyy", "dd/MM/yyyy" };
        if (DateTime.TryParseExact(value, formats, null, System.Globalization.DateTimeStyles.None, out date))
        {
            if (date.Date >= DateTime.Today)
            {
                error = string.Empty;
                return true;
            }
            error = "The selected event date has already passed. Please enter a future date.";
            return false;
        }
        error = "Invalid date format. Please enter a valid date (dd/MM/yyyy).";
        return false;
    }
}
