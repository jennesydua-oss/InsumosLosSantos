namespace TiendaMVC.Helpers;

public static class Formato
{
    // Muestra los colones como ₡27 900.
    public static string Colones(decimal monto)
    {
        var texto = monto == Math.Round(monto)
            ? monto.ToString("N0")
            : monto.ToString("N2");

        return "₡" + texto.Replace(",", " ");
    }
}
