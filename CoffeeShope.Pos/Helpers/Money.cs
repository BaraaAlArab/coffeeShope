using System.Globalization;

namespace CoffeeShope.Pos.Helpers;

public static class Money
{
    private static readonly CultureInfo Usd = CultureInfo.GetCultureInfo("en-US");

    public static string Format(decimal amount) => amount.ToString("C2", Usd);
}
