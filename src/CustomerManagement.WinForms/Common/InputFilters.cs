using System.Globalization;

namespace CustomerManagement.WinForms.Common;

internal static class InputFilters
{
    public static void AllowIntegerOnly(KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
        {
            e.Handled = true;
        }
    }

    public static void AllowDecimalOnly(TextBox textBox, KeyPressEventArgs e)
    {
        var separator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
        var isSeparator = e.KeyChar.ToString() == separator;

        if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar))
        {
            return;
        }

        e.Handled = !isSeparator || textBox.Text.Contains(separator, StringComparison.Ordinal);
    }
}
